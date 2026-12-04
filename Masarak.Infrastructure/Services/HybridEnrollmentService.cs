using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Masarak.Application.DTOs;
using Masarak.Application.Interfaces;
using Masarak.Domain.Entities;
using Masarak.Domain.Enums;
using Masarak.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Masarak.Infrastructure.Services
{
    public class HybridEnrollmentService
    {
        private readonly Context _context;
        private readonly IStripeService _stripeService;
        private readonly ISubscriptionAccessService _accessService;
        private readonly ILogger<HybridEnrollmentService> _logger;
        private static readonly SemaphoreSlim _inMemoryLock = new SemaphoreSlim(1, 1);

        public HybridEnrollmentService(
            Context context,
            IStripeService stripeService,
            ISubscriptionAccessService accessService,
            ILogger<HybridEnrollmentService> logger)
        {
            _context = context;
            _stripeService = stripeService;
            _accessService = accessService;
            _logger = logger;
        }

        public async Task<CheckoutOptionsDto> GetCheckoutOptionsAsync(
            int userId, int? planId, int? childStudentId, List<int>? subjectIds, DateTime? weekStart, CancellationToken ct = default)
        {
            var studentUserId = childStudentId ?? userId;

            // Authorization: if childStudentId is specified and differs from caller, verify parent link
            if (studentUserId != userId)
            {
                var isParentLinked = await _context.ParentStudentLinks
                    .AnyAsync(l => l.ParentUserId == userId && l.StudentUserId == studentUserId, ct);
                if (!isParentLinked)
                {
                    throw new UnauthorizedAccessException("Forbidden: You are not authorized to view checkout options for this student.");
                }
            }

            var student = await _context.Students
                .Include(s => s.Grade)
                .FirstOrDefaultAsync(s => s.UserId == studentUserId, ct);

            if (student == null)
            {
                throw new KeyNotFoundException("Student beneficiary not found.");
            }

            var academicYear = DateTime.UtcNow.Year;
            var subjects = await _context.Subjects
                .Where(s => s.GradeId == student.GradeId && s.IsActive)
                .Select(s => new CheckoutSubjectOptionDto(s.SubjectId, s.Name, s.NameAr))
                .ToListAsync(ct);

            var sections = new List<SectionOptionDto>();
            int? defaultClassId = null;

            if (subjectIds != null && subjectIds.Count > 0)
            {
                var targetSubjects = subjectIds.Distinct().ToList();
                var classes = await _context.Classes
                    .Include(c => c.TeachingAssignments.Where(ta => ta.IsActive))
                        .ThenInclude(ta => ta.Teacher)
                            .ThenInclude(t => t.User)
                    .Include(c => c.TeachingAssignments.Where(ta => ta.IsActive))
                        .ThenInclude(ta => ta.Sessions)
                    .Include(c => c.StudentClasses.Where(sc => sc.IsActive))
                    .Where(c => c.GradeId == student.GradeId && c.IsActive && c.AcademicYear == academicYear)
                    .ToListAsync(ct);

                var now = DateTime.UtcNow;
                var activeHolds = await _context.HybridEnrollmentRequests
                    .Where(r => r.ConsumesSeat && r.IsOpen && r.ClassId.HasValue && (r.HoldUntilUtc == null || r.HoldUntilUtc > now))
                    .GroupBy(r => r.ClassId!.Value)
                    .Select(g => new { ClassId = g.Key, HoldCount = g.Count() })
                    .ToDictionaryAsync(g => g.ClassId, g => g.HoldCount, ct);

                foreach (var cls in classes)
                {
                    var assignedSubjectIds = cls.TeachingAssignments.Select(ta => ta.SubjectId).ToHashSet();
                    if (!targetSubjects.All(id => assignedSubjectIds.Contains(id)))
                    {
                        continue; // Class does not cover all requested subjects
                    }

                    int holds = activeHolds.TryGetValue(cls.ClassId, out var hCount) ? hCount : 0;
                    int remaining = Math.Max(0, cls.MaxCapacity - cls.StudentClasses.Count - holds);

                    var teacherDtos = cls.TeachingAssignments
                        .Where(ta => targetSubjects.Contains(ta.SubjectId))
                        .Select(ta => new SectionTeacherDto(
                            ta.SubjectId,
                            ta.Teacher?.User?.FullName ?? "مدرس المادة"
                        ))
                        .ToList();

                    var sessionDtos = cls.TeachingAssignments
                        .Where(ta => targetSubjects.Contains(ta.SubjectId))
                        .SelectMany(ta => ta.Sessions.Select(sess => new SectionSessionDto(
                            sess.SessionId,
                            ta.SubjectId,
                            sess.ScheduledAt,
                            sess.DurationMinutes,
                            ta.Teacher?.User?.FullName ?? "مدرس المادة"
                        )))
                        .ToList();

                    sections.Add(new SectionOptionDto(
                        cls.ClassId,
                        cls.Name,
                        remaining,
                        teacherDtos,
                        sessionDtos
                    ));
                }

                // Lowest occupied first, then ClassId
                var eligibleWithSeats = sections
                    .Where(s => s.RemainingSeats > 0)
                    .OrderBy(s => (classes.FirstOrDefault(c => c.ClassId == s.ClassId)?.StudentClasses.Count ?? 0)
                                  + (activeHolds.TryGetValue(s.ClassId, out var h) ? h : 0))
                    .ThenBy(s => s.ClassId)
                    .FirstOrDefault();

                defaultClassId = eligibleWithSeats?.ClassId;
            }

            var openRequest = await _context.HybridEnrollmentRequests
                .Include(r => r.Class)
                .Where(r => r.StudentId == student.StudentId && r.IsOpen)
                .OrderByDescending(r => r.CreatedAtUtc)
                .FirstOrDefaultAsync(ct);

            ReviewSummaryDto? reviewDto = null;
            if (openRequest != null)
            {
                reviewDto = new ReviewSummaryDto(
                    openRequest.RequestId,
                    openRequest.State.ToString(),
                    openRequest.ClassId,
                    openRequest.Class?.Name
                );
            }

            return new CheckoutOptionsDto(
                academicYear,
                subjects,
                sections,
                defaultClassId,
                reviewDto
            );
        }

        public async Task<CheckoutResult> InitiateHybridCheckoutAsync(int purchaserUserId, InitiateCheckoutRequest request, CancellationToken ct = default)
        {
            var plan = await _context.Plans.FindAsync(new object[] { request.PlanId }, ct);
            if (plan == null) throw new InvalidOperationException("Plan not found.");

            int studentUserId = purchaserUserId;
            if (request.ChildStudentId.HasValue)
            {
                var isLinked = await _context.ParentStudentLinks
                    .AnyAsync(l => l.ParentUserId == purchaserUserId && l.StudentUserId == request.ChildStudentId.Value, ct);
                if (!isLinked)
                {
                    throw new UnauthorizedAccessException("Parent is not linked to this student.");
                }
                studentUserId = request.ChildStudentId.Value;
            }

            var student = await _context.Students
                .Include(s => s.Grade)
                .FirstOrDefaultAsync(s => s.UserId == studentUserId, ct);
            if (student == null) throw new KeyNotFoundException("Student beneficiary not found.");

            var academicYear = DateTime.UtcNow.Year;
            var requestedSubjects = request.SubjectIds?.Distinct().OrderBy(id => id).ToList() ?? new List<int>();
            if (requestedSubjects.Count == 0)
            {
                throw new InvalidOperationException("At least one subject must be selected for hybrid enrollment.");
            }

            if (requestedSubjects.Count > plan.MaxSubjects)
            {
                throw new InvalidOperationException($"Selected {requestedSubjects.Count} subjects exceeds plan limit of {plan.MaxSubjects}.");
            }

            // Verify all requested subjects belong to the student's grade and are active
            var validSubjectIds = await _context.Subjects
                .Where(s => s.GradeId == student.GradeId && s.IsActive && requestedSubjects.Contains(s.SubjectId))
                .Select(s => s.SubjectId)
                .ToListAsync(ct);
            if (validSubjectIds.Count != requestedSubjects.Count)
            {
                throw new InvalidOperationException("One or more selected subjects are not valid or active for the student's grade.");
            }

            HybridEnrollmentRequest reqEntity;
            Subscription subscription;
            Class? matchedClass = null;
            bool isReviewCase = false;
            DateTime holdUntil = DateTime.UtcNow.AddMinutes(30);

            // ── PHASE 1A: RESERVATION TRANSACTION UNDER PLACEMENT LOCK ──
            if (_context.Database.IsSqlServer())
            {
                var strategy = _context.Database.CreateExecutionStrategy();
                (reqEntity, subscription, matchedClass, isReviewCase) = await strategy.ExecuteAsync(async () =>
                {
                    await using var tx = await _context.Database.BeginTransactionAsync(ct);
                    try
                    {
                        if (_context.Database.IsSqlServer())
                        {
                            await _context.Database.ExecuteSqlRawAsync(@"
                                DECLARE @res int;
                                EXEC @res = sp_getapplock 
                                    @Resource = 'Masarak:AcademicPlacement', 
                                    @LockMode = 'Exclusive', 
                                    @LockOwner = 'Transaction', 
                                    @LockTimeout = 5000;
                                IF @res < 0
                                    THROW 50001, 'Unable to acquire academic placement lock.', 1;", ct);
                        }

                        var res = await ExecuteReservationUnderLockAsync(
                            purchaserUserId, studentUserId, student, academicYear, plan, requestedSubjects, request.PreferredClassId, holdUntil, ct);
                        
                        await _context.SaveChangesAsync(ct);
                        await tx.CommitAsync(ct);
                        return res;
                    }
                    catch
                    {
                        await tx.RollbackAsync(ct);
                        throw;
                    }
                });
            }
            else
            {
                await _inMemoryLock.WaitAsync(5000, ct);
                try
                {
                    (reqEntity, subscription, matchedClass, isReviewCase) = await ExecuteReservationUnderLockAsync(
                        purchaserUserId, studentUserId, student, academicYear, plan, requestedSubjects, request.PreferredClassId, holdUntil, ct);
                    await _context.SaveChangesAsync(ct);
                }
                finally
                {
                    _inMemoryLock.Release();
                }
            }

            if (isReviewCase)
            {
                return new CheckoutResult("", "", reqEntity.RequestId, null, null);
            }

            // ── PHASE 1B: EXTERNAL STRIPE CALL (OUTSIDE DB TRANSACTION) ──
            var metadata = new Dictionary<string, string>
            {
                { "RequestId", reqEntity.RequestId.ToString() },
                { "StudentId", student.StudentId.ToString() },
                { "ClassId", matchedClass!.ClassId.ToString() },
                { "PlanId", plan.PlanId.ToString() }
            };

            string checkoutUrl;
            string sessionId;

            try
            {
                (checkoutUrl, sessionId) = await _stripeService.CreateCheckoutSessionAsync(
                    purchaserUserId, plan.PlanId, plan.Name, plan.PriceMonthly, plan.Currency,
                    request.SuccessUrl, request.CancelUrl,
                    reqEntity.RequestId,
                    reqEntity.RequestId.ToString(),
                    DateTime.UtcNow.AddMinutes(32),
                    metadata,
                    ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Stripe session creation failed for RequestId {RequestId}. Rolling back reservation.", reqEntity.RequestId);
                // Clean up reservation so seat is not held indefinitely
                reqEntity.State = HybridEnrollmentState.Expired;
                reqEntity.IsOpen = false;
                reqEntity.ConsumesSeat = false;
                subscription.Status = SubscriptionStatus.Cancelled;
                await _context.SaveChangesAsync(ct);
                throw new InvalidOperationException("Payment gateway is temporarily unavailable. Seat hold was canceled.", ex);
            }

            // ── PHASE 1C: BIND GATEWAY RESULT TRANSACTION ──
            if (_context.Database.IsSqlServer())
            {
                var strategy = _context.Database.CreateExecutionStrategy();
                await strategy.ExecuteAsync(async () =>
                {
                    await using var tx = await _context.Database.BeginTransactionAsync(ct);
                    try
                    {
                        reqEntity.StripeSessionId = sessionId;
                        reqEntity.StripeCheckoutUrl = checkoutUrl;
                        reqEntity.SubscriptionId = subscription.SubscriptionId;
                        reqEntity.State = HybridEnrollmentState.AwaitingPayment;
                        reqEntity.UpdatedAtUtc = DateTime.UtcNow;

                        subscription.StripeSessionId = sessionId;
                        await _context.SaveChangesAsync(ct);
                        await tx.CommitAsync(ct);
                    }
                    catch
                    {
                        await tx.RollbackAsync(ct);
                        throw;
                    }
                });
            }
            else
            {
                reqEntity.StripeSessionId = sessionId;
                reqEntity.StripeCheckoutUrl = checkoutUrl;
                reqEntity.SubscriptionId = subscription.SubscriptionId;
                reqEntity.State = HybridEnrollmentState.AwaitingPayment;
                reqEntity.UpdatedAtUtc = DateTime.UtcNow;

                subscription.StripeSessionId = sessionId;
                await _context.SaveChangesAsync(ct);
            }

            return new CheckoutResult(checkoutUrl, sessionId, reqEntity.RequestId, matchedClass.ClassId, holdUntil);
        }

        private async Task<(HybridEnrollmentRequest, Subscription, Class?, bool)> ExecuteReservationUnderLockAsync(
            int purchaserUserId, int studentUserId, Student student, int academicYear, Plan plan, List<int> requestedSubjects, int? preferredClassId, DateTime holdUntil, CancellationToken ct)
        {
            // Check for existing open request
            var openRequest = await _context.HybridEnrollmentRequests
                .FirstOrDefaultAsync(r => r.StudentId == student.StudentId && r.AcademicYear == academicYear && r.IsOpen, ct);

            if (openRequest != null)
            {
                var openSubjects = openRequest.GetSubjectIds();
                bool isExactMatch = openRequest.RequestedByUserId == purchaserUserId &&
                                    openRequest.PlanId == plan.PlanId &&
                                    openRequest.PreferredClassId == preferredClassId &&
                                    openSubjects.SequenceEqual(requestedSubjects);

                if (isExactMatch && (openRequest.State == HybridEnrollmentState.CreatingCheckout || openRequest.State == HybridEnrollmentState.AwaitingPayment))
                {
                    if (openRequest.HoldUntilUtc > DateTime.UtcNow && !string.IsNullOrEmpty(openRequest.StripeCheckoutUrl))
                    {
                        var existingSub = await _context.Subscriptions.FindAsync(new object[] { openRequest.SubscriptionId ?? 0 }, ct);
                        return (openRequest, existingSub ?? new Subscription(), openRequest.Class, false);
                    }
                }
                else if (isExactMatch && openRequest.State == HybridEnrollmentState.AdminReview)
                {
                    return (openRequest, new Subscription(), null, true);
                }

                throw new InvalidOperationException("409 CHECKOUT_IN_PROGRESS: Another enrollment request is already active for this student and academic year.");
            }

            // Section matching
            var now = DateTime.UtcNow;
            var classes = await _context.Classes
                .Include(c => c.TeachingAssignments.Where(ta => ta.IsActive))
                .Include(c => c.StudentClasses.Where(sc => sc.IsActive))
                .Where(c => c.GradeId == student.GradeId && c.IsActive && c.AcademicYear == academicYear)
                .ToListAsync(ct);

            var activeHolds = await _context.HybridEnrollmentRequests
                .Where(r => r.ConsumesSeat && r.IsOpen && r.ClassId.HasValue && (r.HoldUntilUtc == null || r.HoldUntilUtc > now))
                .GroupBy(r => r.ClassId!.Value)
                .Select(g => new { ClassId = g.Key, HoldCount = g.Count() })
                .ToDictionaryAsync(g => g.ClassId, g => g.HoldCount, ct);

            var eligibleClasses = new List<(Class Class, int RemainingSeats, int Occupied)>();
            foreach (var cls in classes)
            {
                var assignedSubjectIds = cls.TeachingAssignments.Select(ta => ta.SubjectId).ToHashSet();
                if (requestedSubjects.All(id => assignedSubjectIds.Contains(id)))
                {
                    int holds = activeHolds.TryGetValue(cls.ClassId, out var hCount) ? hCount : 0;
                    int remaining = Math.Max(0, cls.MaxCapacity - cls.StudentClasses.Count - holds);
                    int occupied = cls.StudentClasses.Count + holds;
                    eligibleClasses.Add((cls, remaining, occupied));
                }
            }

            Class? matchedClass = null;

            // If preferred class was explicitly chosen, validate it
            if (preferredClassId.HasValue)
            {
                var pref = eligibleClasses.FirstOrDefault(ec => ec.Class.ClassId == preferredClassId.Value);
                if (pref.Class != null && pref.RemainingSeats > 0)
                {
                    matchedClass = pref.Class;
                }
                else
                {
                    // Preferred section is full or does not cover subjects -> Route to AdminReview
                    var reviewReq = new HybridEnrollmentRequest
                    {
                        RequestId = Guid.NewGuid(),
                        StudentId = student.StudentId,
                        RequestedByUserId = purchaserUserId,
                        AcademicYear = academicYear,
                        PlanId = plan.PlanId,
                        PreferredClassId = preferredClassId,
                        ClassId = null,
                        SubjectIdsJson = JsonSerializer.Serialize(requestedSubjects),
                        State = HybridEnrollmentState.AdminReview,
                        IsOpen = true,
                        ConsumesSeat = false,
                        ReasonCode = pref.Class != null ? "PreferredSectionFull" : "NoMatchingSection",
                        CreatedAtUtc = DateTime.UtcNow,
                        UpdatedAtUtc = DateTime.UtcNow
                    };
                    _context.HybridEnrollmentRequests.Add(reviewReq);
                    await NotifyAdminsAsync(academicYear, reviewReq.RequestId, ct);
                    return (reviewReq, new Subscription(), null, true);
                }
            }

            if (matchedClass == null)
            {
                // Ascending occupied count, then ClassId
                matchedClass = eligibleClasses
                    .Where(ec => ec.RemainingSeats > 0)
                    .OrderBy(ec => ec.Occupied)
                    .ThenBy(ec => ec.Class.ClassId)
                    .Select(ec => ec.Class)
                    .FirstOrDefault();
            }

            if (matchedClass == null)
            {
                // No capacity or no section covering all subjects -> AdminReview
                var reasonCode = eligibleClasses.Any() ? "NoCapacity" : "NoMatchingSection";
                var reviewReq = new HybridEnrollmentRequest
                {
                    RequestId = Guid.NewGuid(),
                    StudentId = student.StudentId,
                    RequestedByUserId = purchaserUserId,
                    AcademicYear = academicYear,
                    PlanId = plan.PlanId,
                    PreferredClassId = preferredClassId,
                    ClassId = null,
                    SubjectIdsJson = JsonSerializer.Serialize(requestedSubjects),
                    State = HybridEnrollmentState.AdminReview,
                    IsOpen = true,
                    ConsumesSeat = false,
                    ReasonCode = reasonCode,
                    CreatedAtUtc = DateTime.UtcNow,
                    UpdatedAtUtc = DateTime.UtcNow
                };

                _context.HybridEnrollmentRequests.Add(reviewReq);
                await NotifyAdminsAsync(academicYear, reviewReq.RequestId, ct);
                return (reviewReq, new Subscription(), null, true);
            }

            // Reserve seat
            var req = new HybridEnrollmentRequest
            {
                RequestId = Guid.NewGuid(),
                StudentId = student.StudentId,
                RequestedByUserId = purchaserUserId,
                AcademicYear = academicYear,
                PlanId = plan.PlanId,
                ClassId = matchedClass.ClassId,
                PreferredClassId = preferredClassId,
                SubjectIdsJson = JsonSerializer.Serialize(requestedSubjects),
                State = HybridEnrollmentState.CreatingCheckout,
                IsOpen = true,
                ConsumesSeat = true,
                HoldUntilUtc = holdUntil,
                AgreedAmountMinorUnits = (long)(plan.PriceMonthly * 100),
                Currency = plan.Currency,
                PlanDurationDays = plan.DurationDays,
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow
            };

            var sub = new Subscription
            {
                UserId = studentUserId,
                PlanId = plan.PlanId,
                Status = SubscriptionStatus.Pending,
                ActivationMethod = ActivationMethod.Stripe,
                CreatedAt = DateTime.UtcNow,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddDays(plan.DurationDays)
            };

            foreach (var sId in requestedSubjects)
            {
                sub.SubscriptionSubjects.Add(new SubscriptionSubject { SubjectId = sId });
            }

            _context.Subscriptions.Add(sub);
            _context.HybridEnrollmentRequests.Add(req);

            return (req, sub, matchedClass, false);
        }

        private async Task NotifyAdminsAsync(int academicYear, Guid requestId, CancellationToken ct)
        {
            var adminUsers = await _context.Users
                .Include(u => u.Role)
                .Where(u => u.Role.Name == "Admin" && u.IsActive)
                .ToListAsync(ct);

            foreach (var admin in adminUsers)
            {
                var notif = Notification.Create(
                    admin.UserId,
                    NotificationType.HybridEnrollmentReview,
                    "طلب تسجيل هجين بانتظار المراجعة",
                    $"طلب تسجيل بحاجة لمراجعة وتنسيق يدوي في العام الدراسي {academicYear}.",
                    $"/admin/hybrid-enrollments?requestId={requestId}");
                _context.Notifications.Add(notif);
            }
        }

        public async Task<HybridVerifyResult> VerifyHybridCheckoutAsync(int callerUserId, string sessionId, CancellationToken ct = default)
        {
            return await SettleHybridEnrollmentAsync(sessionId, callerUserId, isWebhook: false, stripeEventId: null, ct);
        }

        public async Task<HybridVerifyResult> SettleHybridEnrollmentAsync(
            string sessionId, int? callerUserId = null, bool isWebhook = false, CancellationToken ct = default)
        {
            return await SettleHybridEnrollmentAsync(sessionId, callerUserId, isWebhook, stripeEventId: null, ct);
        }

        public async Task<HybridVerifyResult> SettleHybridEnrollmentAsync(
            string sessionId, int? callerUserId, bool isWebhook, string? stripeEventId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(sessionId) || sessionId.StartsWith("mock_session_", StringComparison.OrdinalIgnoreCase))
            {
                return new HybridVerifyResult("Invalid or mock checkout session.", "Failed");
            }

            // Initial read outside lock to check session existence & caller ownership
            var request = await _context.HybridEnrollmentRequests
                .Include(r => r.Student)
                .FirstOrDefaultAsync(r => r.StripeSessionId == sessionId, ct);

            if (request == null)
            {
                return new HybridVerifyResult("No hybrid enrollment request matches session.", "NotFound");
            }

            // Caller ownership verification (when called via browser endpoint)
            if (!isWebhook)
            {
                if (!callerUserId.HasValue || callerUserId.Value <= 0)
                {
                    throw new UnauthorizedAccessException("Authenticated caller identity is required to verify checkout.");
                }

                bool isOwner = request.RequestedByUserId == callerUserId.Value || request.Student.UserId == callerUserId.Value;
                if (!isOwner)
                {
                    bool isLinkedParent = await _context.ParentStudentLinks
                        .AnyAsync(l => l.ParentUserId == callerUserId.Value && l.StudentUserId == request.Student.UserId, ct);
                    if (!isLinkedParent)
                    {
                        throw new UnauthorizedAccessException("You are not authorized to verify this checkout session.");
                    }
                }
            }

            // Idempotency check: Already confirmed or already processed event
            if (request.State == HybridEnrollmentState.Confirmed)
            {
                await _accessService.InvalidateCacheAsync(request.Student.UserId);
                return new HybridVerifyResult(
                    "Enrollment already confirmed.",
                    "Confirmed",
                    request.RequestId,
                    request.ClassId
                );
            }

            if (!string.IsNullOrWhiteSpace(stripeEventId) && request.LastStripeEventId == stripeEventId)
            {
                return new HybridVerifyResult(
                    "Stripe event already processed.",
                    request.State.ToString(),
                    request.RequestId,
                    request.ClassId
                );
            }

            // Authoritative gateway check
            var session = await _stripeService.GetSessionAsync(sessionId, ct);
            if (session == null)
            {
                return new HybridVerifyResult("Stripe session not found.", "Failed", request.RequestId);
            }

            // Strict payment requirement: session must be explicitly paid and complete
            bool isPaid = string.Equals(session.PaymentStatus, "paid", StringComparison.OrdinalIgnoreCase) &&
                          (string.IsNullOrEmpty(session.Status) || string.Equals(session.Status, "complete", StringComparison.OrdinalIgnoreCase));

            if (!isPaid)
            {
                // Expire hold only if gateway confirms session is expired
                if (string.Equals(session.Status, "expired", StringComparison.OrdinalIgnoreCase))
                {
                    return await ExpireFromWebhookAsync(sessionId, stripeEventId, ct);
                }

                return new HybridVerifyResult("Payment not yet received.", "AwaitingPayment", request.RequestId);
            }

            // Currency & Amount validation
            if (!string.IsNullOrEmpty(request.Currency) && !string.IsNullOrEmpty(session.Currency))
            {
                if (!string.Equals(request.Currency, session.Currency, StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogWarning("Currency mismatch for session {SessionId}: expected {Expected}, got {Actual}",
                        sessionId, request.Currency, session.Currency);
                    request.State = HybridEnrollmentState.PaidReview;
                    request.ReasonCode = "CurrencyMismatch";
                    request.IsOpen = true;
                    request.ConsumesSeat = false;
                    request.LastStripeEventId = stripeEventId ?? request.LastStripeEventId;
                    request.UpdatedAtUtc = DateTime.UtcNow;
                    await _context.SaveChangesAsync(ct);
                    return new HybridVerifyResult("Payment currency mismatch. Sent to admin review.", "PaidReview", request.RequestId);
                }
            }

            if (request.AgreedAmountMinorUnits.HasValue && session.AmountTotal.HasValue)
            {
                if (session.AmountTotal.Value != request.AgreedAmountMinorUnits.Value)
                {
                    _logger.LogWarning("Amount mismatch for session {SessionId}: expected {Expected}, got {Actual}",
                        sessionId, request.AgreedAmountMinorUnits.Value, session.AmountTotal.Value);
                    request.State = HybridEnrollmentState.PaidReview;
                    request.ReasonCode = "AmountMismatch";
                    request.IsOpen = true;
                    request.ConsumesSeat = false;
                    request.LastStripeEventId = stripeEventId ?? request.LastStripeEventId;
                    request.UpdatedAtUtc = DateTime.UtcNow;
                    await _context.SaveChangesAsync(ct);
                    return new HybridVerifyResult("Payment amount mismatch. Sent to admin review.", "PaidReview", request.RequestId);
                }
            }

            // ── SETTLEMENT TRANSACTION UNDER PLACEMENT LOCK ──
            var settleResult = await ExecuteUnderPlacementLockAsync(async () =>
            {
                var res = await ExecuteSettlementUnderLockAsync(sessionId, session, stripeEventId, ct);
                await _context.SaveChangesAsync(ct);
                return res;
            }, ct);

            await _accessService.InvalidateCacheAsync(request.Student.UserId);
            return settleResult;
        }

        public async Task<HybridVerifyResult> ExpireFromWebhookAsync(string sessionId, string? stripeEventId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
            {
                return new HybridVerifyResult("Session ID is required.", "NotFound");
            }

            return await ExecuteUnderPlacementLockAsync(async () =>
            {
                var req = await _context.HybridEnrollmentRequests
                    .FirstOrDefaultAsync(r => r.StripeSessionId == sessionId, ct);

                if (req == null)
                {
                    return new HybridVerifyResult("No hybrid enrollment request matches session.", "NotFound");
                }

                if (req.State == HybridEnrollmentState.Confirmed)
                {
                    return new HybridVerifyResult("Enrollment already confirmed.", "Confirmed", req.RequestId, req.ClassId);
                }

                if (req.State == HybridEnrollmentState.Expired)
                {
                    return new HybridVerifyResult("Checkout session expired.", "Expired", req.RequestId);
                }

                if (req.State == HybridEnrollmentState.AwaitingPayment || req.State == HybridEnrollmentState.CreatingCheckout)
                {
                    req.State = HybridEnrollmentState.Expired;
                    req.IsOpen = false;
                    req.ConsumesSeat = false;
                    req.ReasonCode ??= "StripeSessionExpired";
                    req.LastStripeEventId = stripeEventId ?? req.LastStripeEventId;
                    req.UpdatedAtUtc = DateTime.UtcNow;

                    if (req.SubscriptionId.HasValue)
                    {
                        var sub = await _context.Subscriptions.FindAsync(new object[] { req.SubscriptionId.Value }, ct);
                        if (sub != null && sub.Status == SubscriptionStatus.Pending)
                        {
                            sub.Status = SubscriptionStatus.Cancelled;
                        }
                    }

                    await _context.SaveChangesAsync(ct);
                }

                return new HybridVerifyResult("Checkout session expired.", "Expired", req.RequestId);
            }, ct);
        }

        private async Task<T> ExecuteUnderPlacementLockAsync<T>(Func<Task<T>> operation, CancellationToken ct)
        {
            if (_context.Database.IsSqlServer())
            {
                var strategy = _context.Database.CreateExecutionStrategy();
                return await strategy.ExecuteAsync(async () =>
                {
                    await using var tx = await _context.Database.BeginTransactionAsync(ct);
                    try
                    {
                        await _context.Database.ExecuteSqlRawAsync(@"
                            DECLARE @res int;
                            EXEC @res = sp_getapplock 
                                @Resource = 'Masarak:AcademicPlacement', 
                                @LockMode = 'Exclusive', 
                                @LockOwner = 'Transaction', 
                                @LockTimeout = 5000;
                            IF @res < 0
                                THROW 50001, 'Unable to acquire academic placement lock.', 1;", ct);

                        var res = await operation();
                        await tx.CommitAsync(ct);
                        return res;
                    }
                    catch
                    {
                        await tx.RollbackAsync(ct);
                        throw;
                    }
                });
            }
            else
            {
                await _inMemoryLock.WaitAsync(5000, ct);
                try
                {
                    return await operation();
                }
                finally
                {
                    _inMemoryLock.Release();
                }
            }
        }

        private async Task<HybridVerifyResult> ExecuteSettlementUnderLockAsync(
            string sessionId, Stripe.Checkout.Session session, string? stripeEventId, CancellationToken ct)
        {
            var request = await _context.HybridEnrollmentRequests
                .Include(r => r.Student)
                .FirstOrDefaultAsync(r => r.StripeSessionId == sessionId, ct);

            if (request == null)
            {
                return new HybridVerifyResult("Request not found during settlement.", "NotFound");
            }

            if (_context.Database.IsRelational())
            {
                await _context.Entry(request).ReloadAsync(ct);
            }

            // Idempotency: re-check state inside the lock
            if (request.State == HybridEnrollmentState.Confirmed)
            {
                return new HybridVerifyResult("Enrollment already confirmed.", "Confirmed", request.RequestId, request.ClassId);
            }

            var subscription = await _context.Subscriptions
                .Include(s => s.SubscriptionSubjects)
                .FirstOrDefaultAsync(s => s.SubscriptionId == request.SubscriptionId, ct);

            if (subscription == null)
            {
                subscription = new Subscription
                {
                    UserId = request.Student.UserId,
                    PlanId = request.PlanId,
                    Status = SubscriptionStatus.Active,
                    ActivationMethod = ActivationMethod.Stripe,
                    StripeSessionId = sessionId,
                    CreatedAt = DateTime.UtcNow,
                    StartDate = DateTime.UtcNow,
                    EndDate = DateTime.UtcNow.AddDays(request.PlanDurationDays ?? 30)
                };
                _context.Subscriptions.Add(subscription);
                await _context.SaveChangesAsync(ct);
                request.SubscriptionId = subscription.SubscriptionId;
            }
            else
            {
                subscription.Status = SubscriptionStatus.Active;
                subscription.StartDate = DateTime.UtcNow;
                subscription.EndDate = DateTime.UtcNow.AddDays(request.PlanDurationDays ?? 30);
                subscription.StripeSubscriptionId = session.SubscriptionId ?? $"sub_{sessionId}";
            }

            // Create or reuse completed payment record
            Payment payment;
            if (request.PaymentId.HasValue)
            {
                payment = await _context.Payments.FindAsync(new object[] { request.PaymentId.Value }, ct)
                    ?? new Payment
                    {
                        SubscriptionId = subscription.SubscriptionId,
                        Amount = (decimal)(request.AgreedAmountMinorUnits ?? 0) / 100m,
                        Currency = request.Currency ?? "EGP",
                        Status = PaymentStatus.Completed,
                        Provider = PaymentProvider.Stripe,
                        Gateway = "Stripe",
                        StripePaymentIntentId = session.PaymentIntentId ?? $"pi_{sessionId}",
                        CreatedAt = DateTime.UtcNow,
                        PaidAt = DateTime.UtcNow
                    };
            }
            else
            {
                payment = new Payment
                {
                    SubscriptionId = subscription.SubscriptionId,
                    Amount = (decimal)(request.AgreedAmountMinorUnits ?? 0) / 100m,
                    Currency = request.Currency ?? "EGP",
                    Status = PaymentStatus.Completed,
                    Provider = PaymentProvider.Stripe,
                    Gateway = "Stripe",
                    StripePaymentIntentId = session.PaymentIntentId ?? $"pi_{sessionId}",
                    CreatedAt = DateTime.UtcNow,
                    PaidAt = DateTime.UtcNow
                };
                _context.Payments.Add(payment);
                await _context.SaveChangesAsync(ct);
                request.PaymentId = payment.PaymentId;
            }

            // Handle delayed payment when hold has expired
            if (request.HoldUntilUtc.HasValue && request.HoldUntilUtc.Value < DateTime.UtcNow && request.ClassId.HasValue)
            {
                var targetClass = await _context.Classes
                    .Include(c => c.StudentClasses.Where(sc => sc.IsActive))
                    .FirstOrDefaultAsync(c => c.ClassId == request.ClassId.Value, ct);

                var nowUtc = DateTime.UtcNow;
                var otherActiveHolds = await _context.HybridEnrollmentRequests
                    .CountAsync(r => r.ConsumesSeat && r.IsOpen && r.ClassId == request.ClassId.Value &&
                                     r.RequestId != request.RequestId && (r.HoldUntilUtc == null || r.HoldUntilUtc > nowUtc), ct);

                if (targetClass != null && targetClass.StudentClasses.Count + otherActiveHolds >= targetClass.MaxCapacity)
                {
                    // Class became full while hold expired -> Enter PaidReview, keep subscription pending
                    request.PaymentId = payment.PaymentId;
                    request.LastStripeEventId = stripeEventId ?? request.LastStripeEventId;
                    request.State = HybridEnrollmentState.PaidReview;
                    request.ReasonCode = "DelayedPayment_NoCapacity";
                    request.IsOpen = true;
                    request.ConsumesSeat = false;
                    request.UpdatedAtUtc = DateTime.UtcNow;
                    subscription.Status = SubscriptionStatus.Pending;
                    await _context.SaveChangesAsync(ct);
                    await NotifyAdminsAsync(request.AcademicYear, request.RequestId, ct);
                    return new HybridVerifyResult("Payment completed, but class is at capacity. Routed to administrator for section placement.", "PaidReview", request.RequestId, request.ClassId);
                }
            }

            // Academic placement (guard against UX_student_classes_Student_Year conflict)
            if (request.ClassId.HasValue)
            {
                var studentClass = await _context.StudentClasses
                    .Include(sc => sc.StudentClassSubjects)
                    .FirstOrDefaultAsync(sc => sc.StudentId == request.StudentId && sc.AcademicYear == request.AcademicYear, ct);

                if (studentClass == null)
                {
                    studentClass = StudentClass.Enroll(request.StudentId, request.ClassId.Value, request.AcademicYear, EnrollmentType.PerSubject);
                    _context.StudentClasses.Add(studentClass);
                    await _context.SaveChangesAsync(ct);
                }
                else if (studentClass.IsActive && studentClass.ClassId != request.ClassId.Value)
                {
                    // Student already occupies an active placement in another class for this year -> route to PaidReview
                    request.PaymentId = payment.PaymentId;
                    request.LastStripeEventId = stripeEventId ?? request.LastStripeEventId;
                    request.State = HybridEnrollmentState.PaidReview;
                    request.ReasonCode = "ConflictingActivePlacement";
                    request.IsOpen = true;
                    request.ConsumesSeat = false;
                    request.UpdatedAtUtc = DateTime.UtcNow;
                    subscription.Status = SubscriptionStatus.Pending;
                    await _context.SaveChangesAsync(ct);
                    await NotifyAdminsAsync(request.AcademicYear, request.RequestId, ct);
                    return new HybridVerifyResult("Payment completed, but student already has an active placement in another section. Routed to administrator.", "PaidReview", request.RequestId, request.ClassId);
                }
                else if (!studentClass.IsActive)
                {
                    studentClass.IsActive = true;
                    studentClass.ClassId = request.ClassId.Value;
                    studentClass.EnrolledAt = DateTime.UtcNow;
                }

                foreach (var sId in request.GetSubjectIds())
                {
                    var exists = await _context.StudentClassSubjects
                        .AnyAsync(scs => scs.StudentClassId == studentClass.StudentClassId && scs.SubjectId == sId, ct);
                    if (!exists)
                    {
                        _context.StudentClassSubjects.Add(new StudentClassSubject
                        {
                            StudentClassId = studentClass.StudentClassId,
                            SubjectId = sId
                        });
                    }
                }
            }

            request.PaymentId = payment.PaymentId;
            request.LastStripeEventId = stripeEventId ?? request.LastStripeEventId;
            request.State = HybridEnrollmentState.Confirmed;
            request.IsOpen = false;
            request.ConsumesSeat = false;
            request.UpdatedAtUtc = DateTime.UtcNow;

            return new HybridVerifyResult(
                "Subscription verified and student enrolled successfully.",
                "Confirmed",
                request.RequestId,
                request.ClassId
            );
        }

        public async Task<PagedResult<HybridEnrollmentAdminDto>> GetHybridEnrollmentsAsync(
            int? gradeId, int? academicYear, HybridEnrollmentState? status, int page, int pageSize, CancellationToken ct = default)
        {
            var query = _context.HybridEnrollmentRequests
                .Include(r => r.Student)
                    .ThenInclude(s => s.User)
                .AsQueryable();

            if (gradeId.HasValue)
            {
                query = query.Where(r => r.Student.GradeId == gradeId.Value);
            }
            if (academicYear.HasValue)
            {
                query = query.Where(r => r.AcademicYear == academicYear.Value);
            }
            if (status.HasValue)
            {
                query = query.Where(r => r.State == status.Value);
            }

            int total = await query.CountAsync(ct);
            var rawList = await query
                .OrderByDescending(r => r.UpdatedAtUtc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var items = rawList.Select(r => new HybridEnrollmentAdminDto(
                r.RequestId,
                r.Version != null ? Convert.ToBase64String(r.Version) : null,
                r.SubscriptionId,
                r.Student.UserId,
                r.Student.User?.FullName ?? "طالب",
                r.Student.GradeId,
                r.AcademicYear,
                r.PlanId,
                r.GetSubjectIds().ToList(),
                r.State.ToString(),
                r.ReasonCode,
                r.ClassId,
                r.PreferredClassId,
                r.UpdatedAtUtc
            )).ToList();

            return new PagedResult<HybridEnrollmentAdminDto>(items, total, page, pageSize);
        }

        public async Task<HybridEnrollmentAdminDto> ResolveAdminReviewAsync(
            int adminUserId, ResolveHybridEnrollmentRequest request, CancellationToken ct = default)
        {
            if (request.Action != "SelectSection" && request.Action != "ConfirmRefund")
            {
                throw new ArgumentException("Action must be 'SelectSection' or 'ConfirmRefund'.");
            }

            if (request.Action == "SelectSection" && !request.ClassId.HasValue)
            {
                throw new ArgumentException("ClassId is required to select a section.");
            }

            // Pre-fetch Stripe verification outside DB lock if needed for PaidReview or ConfirmRefund
            Stripe.Checkout.Session? preloadedSession = null;
            bool refundVerified = false;

            var initialReq = request.RequestId.HasValue
                ? await _context.HybridEnrollmentRequests.AsNoTracking().FirstOrDefaultAsync(r => r.RequestId == request.RequestId.Value, ct)
                : request.SubscriptionId.HasValue
                    ? await _context.HybridEnrollmentRequests.AsNoTracking().FirstOrDefaultAsync(r => r.SubscriptionId == request.SubscriptionId.Value, ct)
                    : null;

            if (initialReq == null)
            {
                throw new KeyNotFoundException("Enrollment review request not found.");
            }

            if (request.Action == "SelectSection" && initialReq.State == HybridEnrollmentState.PaidReview && !string.IsNullOrWhiteSpace(initialReq.StripeSessionId))
            {
                preloadedSession = await _stripeService.GetSessionAsync(initialReq.StripeSessionId, ct);
            }
            else if (request.Action == "ConfirmRefund")
            {
                var sub = initialReq.SubscriptionId.HasValue
                    ? await _context.Subscriptions.AsNoTracking().FirstOrDefaultAsync(s => s.SubscriptionId == initialReq.SubscriptionId.Value, ct)
                    : null;
                var payment = initialReq.PaymentId.HasValue
                    ? await _context.Payments.AsNoTracking().FirstOrDefaultAsync(p => p.PaymentId == initialReq.PaymentId.Value, ct)
                    : null;

                refundVerified = await _stripeService.VerifyRefundAndCancellationAsync(
                    initialReq.StripeSessionId,
                    sub?.StripeSubscriptionId,
                    payment?.StripePaymentIntentId,
                    ct);
            }

            int? studentUserIdToInvalidate = null;

            var dto = await ExecuteUnderPlacementLockAsync(async () =>
            {
                HybridEnrollmentRequest? reqEntity = null;
                if (request.RequestId.HasValue)
                {
                    reqEntity = await _context.HybridEnrollmentRequests
                        .Include(r => r.Student).ThenInclude(s => s.User)
                        .FirstOrDefaultAsync(r => r.RequestId == request.RequestId.Value, ct);
                }
                else if (request.SubscriptionId.HasValue)
                {
                    reqEntity = await _context.HybridEnrollmentRequests
                        .Include(r => r.Student).ThenInclude(s => s.User)
                        .FirstOrDefaultAsync(r => r.SubscriptionId == request.SubscriptionId.Value, ct);
                }

                if (reqEntity == null)
                {
                    throw new KeyNotFoundException("Enrollment review request not found.");
                }

                if (_context.Database.IsRelational())
                {
                    await _context.Entry(reqEntity).ReloadAsync(ct);
                }

                // Enforce RowVersion concurrency check
                var currentVersionStr = reqEntity.Version != null ? Convert.ToBase64String(reqEntity.Version) : null;
                bool hasDbRowVersion = _context.Database.IsSqlServer() || (reqEntity.Version != null && reqEntity.Version.Any(b => b != 0));
                if (hasDbRowVersion)
                {
                    if (string.IsNullOrWhiteSpace(request.Version) || !string.Equals(request.Version, currentVersionStr, StringComparison.Ordinal))
                    {
                        throw new InvalidOperationException("409 VERSION_CONFLICT: Enrollment request was modified concurrently or version token is missing.");
                    }
                }
                else if (!string.IsNullOrWhiteSpace(request.Version) && !string.Equals(request.Version, currentVersionStr, StringComparison.Ordinal))
                {
                    throw new InvalidOperationException("409 VERSION_CONFLICT: Enrollment request version mismatch.");
                }

                studentUserIdToInvalidate = reqEntity.Student.UserId;

                if (request.Action == "SelectSection")
                {
                    if (reqEntity.State != HybridEnrollmentState.AdminReview &&
                        reqEntity.State != HybridEnrollmentState.PaidReview &&
                        reqEntity.State != HybridEnrollmentState.ReadyForCheckout &&
                        reqEntity.State != HybridEnrollmentState.Confirmed)
                    {
                        throw new InvalidOperationException($"409 INVALID_STATE: Cannot assign section in state '{reqEntity.State}'.");
                    }

                    var cls = await _context.Classes
                        .Include(c => c.StudentClasses.Where(sc => sc.IsActive))
                        .Include(c => c.TeachingAssignments.Where(ta => ta.IsActive))
                        .FirstOrDefaultAsync(c => c.ClassId == request.ClassId!.Value, ct);
                    if (cls == null || !cls.IsActive)
                    {
                        throw new InvalidOperationException("Selected class is not active or does not exist.");
                    }

                    if (cls.GradeId != reqEntity.Student.GradeId || cls.AcademicYear != reqEntity.AcademicYear)
                    {
                        throw new InvalidOperationException("409 SECTION_INCOMPATIBLE: Selected class does not match student's grade or academic year.");
                    }

                    var reqSubjects = reqEntity.GetSubjectIds();
                    var assignedSubjects = cls.TeachingAssignments.Select(ta => ta.SubjectId).ToHashSet();
                    if (!reqSubjects.All(id => assignedSubjects.Contains(id)))
                    {
                        throw new InvalidOperationException("Selected class does not cover all requested subjects.");
                    }

                    var now = DateTime.UtcNow;
                    var activeHoldsOnClass = await _context.HybridEnrollmentRequests
                        .CountAsync(r => r.ConsumesSeat && r.IsOpen && r.ClassId == request.ClassId.Value &&
                                         r.RequestId != reqEntity.RequestId && (r.HoldUntilUtc == null || r.HoldUntilUtc > now), ct);

                    var alreadyOccupiesTarget = cls.StudentClasses.Any(sc => sc.StudentId == reqEntity.StudentId && sc.IsActive);
                    if (!alreadyOccupiesTarget && cls.StudentClasses.Count + activeHoldsOnClass >= cls.MaxCapacity)
                    {
                        throw new InvalidOperationException("409 CAPACITY_EXCEEDED: Selected class has reached maximum capacity including pending seat holds.");
                    }

                    if (reqEntity.State == HybridEnrollmentState.PaidReview)
                    {
                        if (string.Equals(reqEntity.ReasonCode, "CurrencyMismatch", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(reqEntity.ReasonCode, "AmountMismatch", StringComparison.OrdinalIgnoreCase))
                        {
                            throw new InvalidOperationException("409 PAYMENT_MISMATCH: Requests flagged for payment amount or currency mismatch cannot be confirmed via section selection.");
                        }

                        if (!reqEntity.PaymentId.HasValue)
                        {
                            throw new InvalidOperationException("409 PAYMENT_UNVERIFIED: PaidReview request lacks a verified completed payment record.");
                        }

                        var payment = await _context.Payments.FindAsync(new object[] { reqEntity.PaymentId.Value }, ct);
                        if (payment == null || payment.Status != PaymentStatus.Completed)
                        {
                            throw new InvalidOperationException("409 PAYMENT_UNVERIFIED: Associated payment is not marked Completed.");
                        }

                        if (!string.IsNullOrWhiteSpace(reqEntity.StripeSessionId))
                        {
                            if (preloadedSession == null || !string.Equals(preloadedSession.PaymentStatus, "paid", StringComparison.OrdinalIgnoreCase))
                            {
                                throw new InvalidOperationException("409 PAYMENT_UNVERIFIED: Gateway does not confirm paid status for this session.");
                            }
                        }
                    }

                    reqEntity.ClassId = request.ClassId.Value;
                    reqEntity.DecidedByAdminUserId = adminUserId;
                    reqEntity.DecisionReason = request.Reason;

                    if (reqEntity.State == HybridEnrollmentState.PaidReview || reqEntity.State == HybridEnrollmentState.Confirmed)
                    {
                        var existingYearPlacement = await _context.StudentClasses
                            .Include(sc => sc.StudentClassSubjects)
                            .FirstOrDefaultAsync(sc => sc.StudentId == reqEntity.StudentId && sc.AcademicYear == reqEntity.AcademicYear, ct);

                        if (existingYearPlacement == null)
                        {
                            existingYearPlacement = StudentClass.Enroll(reqEntity.StudentId, reqEntity.ClassId.Value, reqEntity.AcademicYear, EnrollmentType.PerSubject);
                            _context.StudentClasses.Add(existingYearPlacement);
                            await _context.SaveChangesAsync(ct);
                        }
                        else if (existingYearPlacement.IsActive && existingYearPlacement.ClassId != reqEntity.ClassId.Value)
                        {
                            if (reqEntity.State != HybridEnrollmentState.Confirmed)
                            {
                                throw new InvalidOperationException("409 DUPLICATE_PLACEMENT: Student already has an active placement in another class for this academic year.");
                            }

                            var hasLiveSession = await _context.Sessions.AnyAsync(
                                s => s.ClassId == existingYearPlacement.ClassId && s.Status == SessionStatus.Live, ct);
                            if (hasLiveSession)
                            {
                                throw new InvalidOperationException("409 LIVE_SESSION_ACTIVE: Cannot move student while source class has a live session.");
                            }

                            existingYearPlacement.ClassId = reqEntity.ClassId.Value;
                        }
                        else if (!existingYearPlacement.IsActive)
                        {
                            existingYearPlacement.IsActive = true;
                            existingYearPlacement.ClassId = reqEntity.ClassId.Value;
                            existingYearPlacement.EnrolledAt = DateTime.UtcNow;
                        }

                        foreach (var sId in reqSubjects)
                        {
                            if (!await _context.StudentClassSubjects.AnyAsync(scs => scs.StudentClassId == existingYearPlacement.StudentClassId && scs.SubjectId == sId, ct))
                            {
                                _context.StudentClassSubjects.Add(new StudentClassSubject { StudentClassId = existingYearPlacement.StudentClassId, SubjectId = sId });
                            }
                        }

                        reqEntity.State = HybridEnrollmentState.Confirmed;
                        reqEntity.IsOpen = false;
                        reqEntity.ConsumesSeat = false;

                        if (reqEntity.SubscriptionId.HasValue)
                        {
                            var sub = await _context.Subscriptions.FindAsync(new object[] { reqEntity.SubscriptionId.Value }, ct);
                            if (sub != null)
                            {
                                sub.Status = SubscriptionStatus.Active;
                                sub.StartDate = DateTime.UtcNow;
                                sub.EndDate = DateTime.UtcNow.AddDays(reqEntity.PlanDurationDays ?? 30);
                            }
                        }
                    }
                    else
                    {
                        reqEntity.State = HybridEnrollmentState.ReadyForCheckout;
                    }

                    reqEntity.UpdatedAtUtc = DateTime.UtcNow;
                    await _context.SaveChangesAsync(ct);
                }
                else if (request.Action == "ConfirmRefund")
                {
                    if (reqEntity.State != HybridEnrollmentState.PaidReview || !reqEntity.PaymentId.HasValue)
                    {
                        throw new InvalidOperationException($"409 INVALID_STATE: Only PaidReview requests with an actual payment can be refunded (current state: '{reqEntity.State}').");
                    }

                    if (!refundVerified)
                    {
                        throw new InvalidOperationException("409 REFUND_NOT_CONFIRMED: Stripe has not confirmed full refund and recurring subscription cancellation.");
                    }

                    reqEntity.DecidedByAdminUserId = adminUserId;
                    reqEntity.DecisionReason = request.Reason;
                    reqEntity.State = HybridEnrollmentState.Refunded;
                    reqEntity.IsOpen = false;
                    reqEntity.ConsumesSeat = false;
                    reqEntity.UpdatedAtUtc = DateTime.UtcNow;

                    var payment = await _context.Payments.FindAsync(new object[] { reqEntity.PaymentId.Value }, ct);
                    if (payment != null)
                    {
                        payment.Status = PaymentStatus.Refunded;
                    }

                    if (reqEntity.SubscriptionId.HasValue)
                    {
                        var sub = await _context.Subscriptions.FindAsync(new object[] { reqEntity.SubscriptionId.Value }, ct);
                        if (sub != null)
                        {
                            sub.Status = SubscriptionStatus.Cancelled;
                        }
                    }

                    await _context.SaveChangesAsync(ct);
                }

                return new HybridEnrollmentAdminDto(
                    reqEntity.RequestId,
                    reqEntity.Version != null ? Convert.ToBase64String(reqEntity.Version) : null,
                    reqEntity.SubscriptionId,
                    reqEntity.Student.UserId,
                    reqEntity.Student.User?.FullName ?? "طالب",
                    reqEntity.Student.GradeId,
                    reqEntity.AcademicYear,
                    reqEntity.PlanId,
                    reqEntity.GetSubjectIds().ToList(),
                    reqEntity.State.ToString(),
                    reqEntity.ReasonCode,
                    reqEntity.ClassId,
                    reqEntity.PreferredClassId,
                    reqEntity.UpdatedAtUtc
                );
            }, ct);

            if (studentUserIdToInvalidate.HasValue)
            {
                await _accessService.InvalidateCacheAsync(studentUserIdToInvalidate.Value);
            }

            return dto;
        }

        public async Task<Subscription> AdminManualActivateHybridAsync(
            int adminId, AdminActivateRequest request, Plan plan, CancellationToken ct = default)
        {
            var requestedSubjects = request.SubjectIds?.Distinct().OrderBy(id => id).ToList() ?? new List<int>();
            if (requestedSubjects.Count == 0)
            {
                throw new InvalidOperationException("At least one subject must be selected for PerSubject activation.");
            }

            if (requestedSubjects.Count > plan.MaxSubjects)
            {
                throw new InvalidOperationException($"Selected {requestedSubjects.Count} subjects exceeds plan limit of {plan.MaxSubjects}.");
            }

            var subscription = await ExecuteUnderPlacementLockAsync(async () =>
            {
                var student = await _context.Students
                    .FirstOrDefaultAsync(s => s.UserId == request.StudentUserId, ct)
                    ?? throw new KeyNotFoundException("Student profile not found.");

                var academicYear = DateTime.UtcNow.Year;
                var validSubjects = await _context.Subjects
                    .Where(s => s.GradeId == student.GradeId && s.IsActive && requestedSubjects.Contains(s.SubjectId))
                    .Select(s => s.SubjectId)
                    .ToListAsync(ct);

                if (validSubjects.Count != requestedSubjects.Count)
                {
                    throw new InvalidOperationException("One or more selected subjects are invalid or inactive for student's grade.");
                }

                var existingActiveSub = await _context.Subscriptions
                    .AnyAsync(s => s.UserId == request.StudentUserId && s.Status == SubscriptionStatus.Active, ct);
                if (existingActiveSub)
                {
                    throw new InvalidOperationException("Student already has an active subscription.");
                }

                var now = DateTime.UtcNow;
                var classes = await _context.Classes
                    .Include(c => c.StudentClasses.Where(sc => sc.IsActive))
                    .Include(c => c.TeachingAssignments.Where(ta => ta.IsActive))
                    .Where(c => c.GradeId == student.GradeId && c.IsActive && c.AcademicYear == academicYear)
                    .ToListAsync(ct);

                var activeHolds = await _context.HybridEnrollmentRequests
                    .Where(r => r.ConsumesSeat && r.IsOpen && r.ClassId.HasValue && (r.HoldUntilUtc == null || r.HoldUntilUtc > now))
                    .GroupBy(r => r.ClassId!.Value)
                    .Select(g => new { ClassId = g.Key, HoldCount = g.Count() })
                    .ToDictionaryAsync(g => g.ClassId, g => g.HoldCount, ct);

                var existingPlacement = await _context.StudentClasses
                    .Include(sc => sc.StudentClassSubjects)
                    .FirstOrDefaultAsync(sc => sc.StudentId == student.StudentId && sc.AcademicYear == academicYear, ct);

                Class? targetClass = null;
                if (request.PreferredClassId.HasValue)
                {
                    var pref = classes.FirstOrDefault(c => c.ClassId == request.PreferredClassId.Value);
                    if (pref == null)
                        throw new InvalidOperationException("Preferred class is invalid or inactive.");
                    var assigned = pref.TeachingAssignments.Select(ta => ta.SubjectId).ToHashSet();
                    if (!requestedSubjects.All(id => assigned.Contains(id)))
                        throw new InvalidOperationException("Preferred class does not cover all requested subjects.");
                    int holds = activeHolds.TryGetValue(pref.ClassId, out var hc) ? hc : 0;
                    bool alreadyInClass = existingPlacement != null && existingPlacement.IsActive && existingPlacement.ClassId == pref.ClassId;
                    if (!alreadyInClass && pref.StudentClasses.Count + holds >= pref.MaxCapacity)
                        throw new InvalidOperationException("409 CAPACITY_EXCEEDED: Preferred class is at capacity including active seat holds.");
                    targetClass = pref;
                }
                else
                {
                    targetClass = classes
                        .Where(c => requestedSubjects.All(id => c.TeachingAssignments.Any(ta => ta.SubjectId == id)))
                        .Select(c => new
                        {
                            Class = c,
                            Occupied = c.StudentClasses.Count + (activeHolds.TryGetValue(c.ClassId, out var hc) ? hc : 0)
                        })
                        .Where(x => x.Occupied < x.Class.MaxCapacity)
                        .OrderBy(x => x.Occupied)
                        .ThenBy(x => x.Class.ClassId)
                        .Select(x => x.Class)
                        .FirstOrDefault();

                    if (targetClass == null)
                    {
                        throw new InvalidOperationException("409 CAPACITY_EXCEEDED: No eligible class has remaining capacity for manual activation.");
                    }
                }

                if (existingPlacement != null && existingPlacement.IsActive && existingPlacement.ClassId != targetClass.ClassId)
                {
                    throw new InvalidOperationException("409 DUPLICATE_PLACEMENT: Student is already actively placed in another section for this academic year.");
                }

                if (existingPlacement == null)
                {
                    existingPlacement = StudentClass.Enroll(student.StudentId, targetClass.ClassId, academicYear, EnrollmentType.PerSubject);
                    _context.StudentClasses.Add(existingPlacement);
                    await _context.SaveChangesAsync(ct);
                }
                else if (!existingPlacement.IsActive)
                {
                    existingPlacement.IsActive = true;
                    existingPlacement.ClassId = targetClass.ClassId;
                    existingPlacement.EnrolledAt = DateTime.UtcNow;
                }

                foreach (var sId in requestedSubjects)
                {
                    if (!await _context.StudentClassSubjects.AnyAsync(scs => scs.StudentClassId == existingPlacement.StudentClassId && scs.SubjectId == sId, ct))
                    {
                        _context.StudentClassSubjects.Add(new StudentClassSubject { StudentClassId = existingPlacement.StudentClassId, SubjectId = sId });
                    }
                }

                var sub = new Subscription
                {
                    UserId = request.StudentUserId,
                    PlanId = plan.PlanId,
                    Status = SubscriptionStatus.Active,
                    ActivationMethod = ActivationMethod.AdminManual,
                    ActivatedByAdminId = adminId,
                    AdminNote = request.Note,
                    CreatedAt = DateTime.UtcNow,
                    StartDate = DateTime.UtcNow,
                    EndDate = DateTime.UtcNow.AddDays(plan.DurationDays)
                };
                foreach (var sId in requestedSubjects)
                {
                    sub.SubscriptionSubjects.Add(new SubscriptionSubject { SubjectId = sId });
                }

                _context.Subscriptions.Add(sub);
                await _context.SaveChangesAsync(ct);

                var paymentAmount = plan.PriceMonthly * requestedSubjects.Count;
                var payment = new Payment
                {
                    SubscriptionId = sub.SubscriptionId,
                    Amount = paymentAmount,
                    Currency = plan.Currency,
                    Status = PaymentStatus.Completed,
                    Provider = PaymentProvider.Manual,
                    Gateway = "Manual",
                    CreatedAt = DateTime.UtcNow,
                    PaidAt = DateTime.UtcNow
                };
                _context.Payments.Add(payment);
                await _context.SaveChangesAsync(ct);

                if (request.ReviewId.HasValue)
                {
                    var review = await _context.HybridEnrollmentRequests.FindAsync(new object[] { request.ReviewId.Value }, ct);
                    if (review != null && review.IsOpen)
                    {
                        review.State = HybridEnrollmentState.Confirmed;
                        review.ClassId = targetClass.ClassId;
                        review.SubscriptionId = sub.SubscriptionId;
                        review.PaymentId = payment.PaymentId;
                        review.DecidedByAdminUserId = adminId;
                        review.DecisionReason = request.Note ?? "Manual admin activation";
                        review.IsOpen = false;
                        review.ConsumesSeat = false;
                        review.UpdatedAtUtc = DateTime.UtcNow;
                        await _context.SaveChangesAsync(ct);
                    }
                }

                return sub;
            }, ct);

            await _accessService.InvalidateCacheAsync(request.StudentUserId);
            return subscription;
        }
    }
}
