using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Masarak.Application.DTOs;
using Masarak.Application.Interfaces;
using Masarak.Domain.Constants;
using Masarak.Domain.Entities;
using Masarak.Domain.Enums;
using Masarak.Infrastructure.Persistence;
using Masarak.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using StripeSession = Stripe.Checkout.Session;
using Xunit;

namespace Masarak.Tests.HybridEnrollment
{
    public class HybridEnrollmentTests : IClassFixture<HybridEnrollmentFixture>
    {
        private readonly HybridEnrollmentFixture _fixture;

        public HybridEnrollmentTests(HybridEnrollmentFixture fixture)
        {
            _fixture = fixture;
        }

        // ── T_ENR_01: Successful reservation commits hold for 30 minutes ──────────
        [Fact]
        public async Task T_ENR_01_Reservation_CommitsHold_For30Minutes()
        {
            using var fixture = new HybridEnrollmentFixture();
            var sessionId = "cs_test_01";
            var checkoutUrl = "https://checkout.stripe.com/c/pay/cs_test_01";

            fixture.MockStripeService
                .Setup(s => s.CreateCheckoutSessionAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<string?>(),
                    It.IsAny<DateTime?>(), It.IsAny<Dictionary<string, string>?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((checkoutUrl, sessionId));

            var request = new InitiateCheckoutRequest
            {
                PlanId = 1,
                SuccessUrl = "https://masarak.com/success",
                CancelUrl = "https://masarak.com/cancel",
                SubjectIds = new List<int> { 1, 2 }, // Math & Physics
                ChildStudentId = null,
                PreferredClassId = 1
            };

            var startTime = DateTime.UtcNow;
            var result = await fixture.HybridService.InitiateHybridCheckoutAsync(100, request);

            Assert.NotNull(result);
            Assert.Equal(checkoutUrl, result.CheckoutUrl);
            Assert.Equal(sessionId, result.SessionId);
            Assert.NotNull(result.ExpiresAtUtc);
            Assert.True(result.ExpiresAtUtc.Value >= startTime.AddMinutes(28));
            Assert.True(result.ExpiresAtUtc.Value <= startTime.AddMinutes(31));

            var record = await fixture.Db.HybridEnrollmentRequests.FirstOrDefaultAsync(r => r.RequestId == result.RequestId);
            Assert.NotNull(record);
            Assert.Equal(HybridEnrollmentState.AwaitingPayment, record.State);
            Assert.True(record.IsOpen);
            Assert.True(record.ConsumesSeat);
            Assert.Equal(1, record.ClassId);
            Assert.Equal(sessionId, record.StripeSessionId);
        }

        // ── T_ENR_02: Rollback on failure preserves DB state ──────────────────────
        [Fact]
        public async Task T_ENR_02_Rollback_OnFailure_PreservesDatabaseState()
        {
            using var fixture = new HybridEnrollmentFixture();

            // Simulate Stripe throwing an unhandled network error
            fixture.MockStripeService
                .Setup(s => s.CreateCheckoutSessionAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<string?>(),
                    It.IsAny<DateTime?>(), It.IsAny<Dictionary<string, string>?>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new System.Net.Http.HttpRequestException("Stripe gateway unreachable"));

            var request = new InitiateCheckoutRequest
            {
                PlanId = 1,
                SuccessUrl = "https://masarak.com/success",
                CancelUrl = "https://masarak.com/cancel",
                SubjectIds = new List<int> { 1, 2 },
                ChildStudentId = null,
                PreferredClassId = 1
            };

            // Attempt checkout - should throw
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                fixture.HybridService.InitiateHybridCheckoutAsync(100, request));

            // Verify that reservation was canceled/rolled back so seat is not held
            var record = await fixture.Db.HybridEnrollmentRequests.FirstOrDefaultAsync(r => r.StudentId == 1 && r.IsOpen);
            Assert.Null(record); // No open request consumes a seat
        }

        // ── T_ENR_03: Capacity competition for final seat (first wins, second gets AdminReview)
        [Fact]
        public async Task T_ENR_03_CapacityCompetition_FinalSeat_SecondGetsAdminReview()
        {
            using var fixture = new HybridEnrollmentFixture();
            // Class B (ClassId 2) has MaxCapacity = 1, covers Math (1) and Chemistry (3)
            var sessionId1 = "cs_test_comp_1";
            fixture.MockStripeService
                .Setup(s => s.CreateCheckoutSessionAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<string?>(),
                    It.IsAny<DateTime?>(), It.IsAny<Dictionary<string, string>?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(("https://checkout.stripe.com/c/pay/1", sessionId1));

            var reqUser1 = new InitiateCheckoutRequest
            {
                PlanId = 1,
                SuccessUrl = "https://masarak.com/success",
                CancelUrl = "https://masarak.com/cancel",
                SubjectIds = new List<int> { 1, 3 }, // Math & Chemistry -> Class B
                PreferredClassId = 2
            };

            // First student checks out and gets the single seat
            var res1 = await fixture.HybridService.InitiateHybridCheckoutAsync(100, reqUser1);
            Assert.NotNull(res1.CheckoutUrl);
            Assert.Equal(2, res1.ClassId);

            // Second student checks out for the same subjects / class
            var reqUser2 = new InitiateCheckoutRequest
            {
                PlanId = 1,
                SuccessUrl = "https://masarak.com/success",
                CancelUrl = "https://masarak.com/cancel",
                SubjectIds = new List<int> { 1, 3 },
                PreferredClassId = 2
            };

            var res2 = await fixture.HybridService.InitiateHybridCheckoutAsync(101, reqUser2);
            // Second user should not get a checkout URL, but an AdminReview requestId
            Assert.True(string.IsNullOrEmpty(res2.CheckoutUrl));
            Assert.NotNull(res2.RequestId);

            var record2 = await fixture.Db.HybridEnrollmentRequests.FirstOrDefaultAsync(r => r.RequestId == res2.RequestId);
            Assert.NotNull(record2);
            Assert.Equal(HybridEnrollmentState.AdminReview, record2.State);
            Assert.False(record2.ConsumesSeat);
            Assert.Contains("PreferredSectionFull", record2.ReasonCode);
        }

        // ── T_ENR_04: No matching section covers all subjects -> AdminReview ───────
        [Fact]
        public async Task T_ENR_04_NoMatchingSection_RoutesToAdminReview()
        {
            using var fixture = new HybridEnrollmentFixture();
            // In our fixture, Class A covers {1, 2} and Class B covers {1, 3}.
            // No class covers Physics (2) and Chemistry (3) together!
            var request = new InitiateCheckoutRequest
            {
                PlanId = 1,
                SuccessUrl = "https://masarak.com/success",
                CancelUrl = "https://masarak.com/cancel",
                SubjectIds = new List<int> { 2, 3 }, // Physics & Chemistry
                PreferredClassId = null
            };

            var result = await fixture.HybridService.InitiateHybridCheckoutAsync(100, request);

            Assert.True(string.IsNullOrEmpty(result.CheckoutUrl));
            Assert.NotNull(result.RequestId);

            var record = await fixture.Db.HybridEnrollmentRequests.FirstOrDefaultAsync(r => r.RequestId == result.RequestId);
            Assert.NotNull(record);
            Assert.Equal(HybridEnrollmentState.AdminReview, record.State);
            Assert.Equal("NoMatchingSection", record.ReasonCode);
            Assert.False(record.ConsumesSeat);
        }

        // ── T_ENR_05: Settlement creates StudentClass and StudentClassSubject ─────
        [Fact]
        public async Task T_ENR_05_Settlement_CreatesStudentClass_AndStudentClassSubject()
        {
            using var fixture = new HybridEnrollmentFixture();
            var sessionId = "cs_test_settle_05";
            fixture.MockStripeService
                .Setup(s => s.CreateCheckoutSessionAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<string?>(),
                    It.IsAny<DateTime?>(), It.IsAny<Dictionary<string, string>?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(("https://checkout.stripe.com/pay", sessionId));

            var request = new InitiateCheckoutRequest
            {
                PlanId = 1,
                SuccessUrl = "https://masarak.com/success",
                CancelUrl = "https://masarak.com/cancel",
                SubjectIds = new List<int> { 1, 2 },
                PreferredClassId = 1
            };

            var checkoutResult = await fixture.HybridService.InitiateHybridCheckoutAsync(100, request);

            var stripeSession = new StripeSession
            {
                Id = sessionId,
                PaymentStatus = "paid",
                Status = "complete",
                AmountTotal = 20000, // 200.00 EGP in minor units
                Currency = "egp",
                Metadata = new Dictionary<string, string>
                {
                    ["requestId"] = checkoutResult.RequestId.ToString()!,
                    ["userId"] = "100",
                    ["planId"] = "1"
                }
            };

            fixture.MockStripeService
                .Setup(s => s.GetSessionAsync(sessionId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(stripeSession);

            // Execute settlement
            var settled = await fixture.HybridService.SettleHybridEnrollmentAsync(sessionId, isWebhook: true);
            Assert.NotNull(settled);
            Assert.Equal("Confirmed", settled.Status);

            // Verify DB records
            var reqEntity = await fixture.Db.HybridEnrollmentRequests.FirstOrDefaultAsync(r => r.RequestId == checkoutResult.RequestId);
            Assert.NotNull(reqEntity);
            Assert.Equal(HybridEnrollmentState.Confirmed, reqEntity.State);
            Assert.False(reqEntity.IsOpen);

            var studentClass = await fixture.Db.StudentClasses
                .Include(sc => sc.StudentClassSubjects)
                .FirstOrDefaultAsync(sc => sc.StudentId == 1 && sc.ClassId == 1 && sc.IsActive);
            Assert.NotNull(studentClass);
            Assert.Equal(EnrollmentType.PerSubject, studentClass.EnrollmentType);
            Assert.Equal(2, studentClass.StudentClassSubjects.Count);
            Assert.Contains(studentClass.StudentClassSubjects, scs => scs.SubjectId == 1);
            Assert.Contains(studentClass.StudentClassSubjects, scs => scs.SubjectId == 2);

            var subscription = await fixture.Db.Subscriptions.FirstOrDefaultAsync(s => s.UserId == 100 && s.Status == SubscriptionStatus.Active);
            Assert.NotNull(subscription);
            Assert.Equal(1, subscription.PlanId);
        }

        // ── T_ENR_06: Duplicate webhook is idempotent ─────────────────────────────
        [Fact]
        public async Task T_ENR_06_DuplicateWebhook_IsIdempotent()
        {
            using var fixture = new HybridEnrollmentFixture();
            var sessionId = "cs_test_idempotent_06";
            fixture.MockStripeService
                .Setup(s => s.CreateCheckoutSessionAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<string?>(),
                    It.IsAny<DateTime?>(), It.IsAny<Dictionary<string, string>?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(("https://checkout.stripe.com/pay", sessionId));

            var request = new InitiateCheckoutRequest
            {
                PlanId = 1,
                SuccessUrl = "https://masarak.com/success",
                CancelUrl = "https://masarak.com/cancel",
                SubjectIds = new List<int> { 1, 2 },
                PreferredClassId = 1
            };

            var checkoutResult = await fixture.HybridService.InitiateHybridCheckoutAsync(100, request);

            var stripeSession = new StripeSession
            {
                Id = sessionId,
                PaymentStatus = "paid",
                Status = "complete",
                AmountTotal = 20000,
                Currency = "egp",
                Metadata = new Dictionary<string, string>
                {
                    ["requestId"] = checkoutResult.RequestId.ToString()!,
                    ["userId"] = "100"
                }
            };

            fixture.MockStripeService
                .Setup(s => s.GetSessionAsync(sessionId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(stripeSession);

            // First webhook delivery
            var settled1 = await fixture.HybridService.SettleHybridEnrollmentAsync(sessionId, isWebhook: true);
            Assert.NotNull(settled1);
            Assert.Equal("Confirmed", settled1.Status);

            // Second (duplicate) webhook delivery
            var settled2 = await fixture.HybridService.SettleHybridEnrollmentAsync(sessionId, isWebhook: true);
            Assert.NotNull(settled2);
            Assert.Equal("Confirmed", settled2.Status);

            // Verify only ONE StudentClass and ONE Subscription exist
            var studentClasses = await fixture.Db.StudentClasses.Where(sc => sc.StudentId == 1 && sc.ClassId == 1).ToListAsync();
            Assert.Single(studentClasses);

            var subscriptions = await fixture.Db.Subscriptions.Where(s => s.UserId == 100 && s.Status == SubscriptionStatus.Active).ToListAsync();
            Assert.Single(subscriptions);
        }

        // ── T_ENR_07: Expired hold reconciliation ─────────────────────────────────
        [Fact]
        public async Task T_ENR_07_ExpiredHoldReconciliation()
        {
            using var fixture = new HybridEnrollmentFixture();
            var sessionId = "cs_test_expired_07";

            // Create an open request with expired hold on Class B (MaxCapacity = 1)
            var expiredReq = new HybridEnrollmentRequest
            {
                RequestId = Guid.NewGuid(),
                StudentId = 1,
                RequestedByUserId = 100,
                AcademicYear = fixture.CurrentYear,
                PlanId = 1,
                ClassId = 2, // Class B
                PreferredClassId = 2,
                SubjectIdsJson = "[1, 3]",
                State = HybridEnrollmentState.AwaitingPayment,
                IsOpen = true,
                ConsumesSeat = true,
                HoldUntilUtc = DateTime.UtcNow.AddMinutes(-10), // expired 10 minutes ago
                StripeSessionId = sessionId,
                AgreedAmountMinorUnits = 20000,
                Currency = "EGP",
                PlanDurationDays = 30
            };
            fixture.Db.HybridEnrollmentRequests.Add(expiredReq);

            // While hold was expired, another student (Student 2) enrolled in Class B, taking its only seat!
            var competingEnrollment = StudentClass.Enroll(2, 2, fixture.CurrentYear, EnrollmentType.FullClass);
            fixture.Db.StudentClasses.Add(competingEnrollment);
            await fixture.Db.SaveChangesAsync();

            // Late payment arrives for expired hold
            var stripeSession = new StripeSession
            {
                Id = sessionId,
                PaymentStatus = "paid",
                Status = "complete",
                AmountTotal = 20000,
                Currency = "egp",
                Metadata = new Dictionary<string, string> { ["requestId"] = expiredReq.RequestId.ToString() }
            };

            fixture.MockStripeService
                .Setup(s => s.GetSessionAsync(sessionId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(stripeSession);

            var settled = await fixture.HybridService.SettleHybridEnrollmentAsync(sessionId, isWebhook: true);
            Assert.NotNull(settled);
            Assert.Equal("PaidReview", settled.Status);

            // Since Class B was full, request should transition to PaidReview
            var updatedReq = await fixture.Db.HybridEnrollmentRequests.FindAsync(expiredReq.RequestId);
            Assert.NotNull(updatedReq);
            Assert.Equal(HybridEnrollmentState.PaidReview, updatedReq.State);
            Assert.Equal("DelayedPayment_NoCapacity", updatedReq.ReasonCode);
        }

        // ── T_ENR_08: Unlinked parent cannot checkout for child ───────────────────
        [Fact]
        public async Task T_ENR_08_UnlinkedParent_CannotCheckoutForChild()
        {
            using var fixture = new HybridEnrollmentFixture();
            // Parent 2 (UserId 201) is NOT linked to Student 1 (UserId 100)
            var request = new InitiateCheckoutRequest
            {
                PlanId = 1,
                SuccessUrl = "https://masarak.com/success",
                CancelUrl = "https://masarak.com/cancel",
                SubjectIds = new List<int> { 1, 2 },
                ChildStudentId = 100
            };

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                fixture.HybridService.InitiateHybridCheckoutAsync(201, request));
        }

        // ── T_ENR_09: Concurrent open checkout returns 409 conflict ───────────────
        [Fact]
        public async Task T_ENR_09_ConcurrentOpenCheckout_ReturnsConflict()
        {
            using var fixture = new HybridEnrollmentFixture();
            var sessionId = "cs_test_conflict_09";
            fixture.MockStripeService
                .Setup(s => s.CreateCheckoutSessionAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<string?>(),
                    It.IsAny<DateTime?>(), It.IsAny<Dictionary<string, string>?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(("https://checkout.stripe.com/pay", sessionId));

            var req1 = new InitiateCheckoutRequest
            {
                PlanId = 1,
                SuccessUrl = "https://masarak.com/success",
                CancelUrl = "https://masarak.com/cancel",
                SubjectIds = new List<int> { 1, 2 },
                PreferredClassId = 1
            };

            // First checkout creates an open seat hold
            await fixture.HybridService.InitiateHybridCheckoutAsync(100, req1);

            // Second checkout for a DIFFERENT subject package for the same student while hold is open
            var req2 = new InitiateCheckoutRequest
            {
                PlanId = 1,
                SuccessUrl = "https://masarak.com/success",
                CancelUrl = "https://masarak.com/cancel",
                SubjectIds = new List<int> { 1, 3 }, // different subjects
                PreferredClassId = 2
            };

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                fixture.HybridService.InitiateHybridCheckoutAsync(100, req2));

            Assert.Contains("409 CHECKOUT_IN_PROGRESS", ex.Message);
        }

        // ── T_ENR_10: Admin review resolution transitions state and assigns class ─
        [Fact]
        public async Task T_ENR_10_AdminReviewResolution_TransitionsStateAndAssignsClass()
        {
            using var fixture = new HybridEnrollmentFixture();
            var reviewReq = new HybridEnrollmentRequest
            {
                RequestId = Guid.NewGuid(),
                StudentId = 1,
                RequestedByUserId = 100,
                AcademicYear = fixture.CurrentYear,
                PlanId = 1,
                SubjectIdsJson = "[1, 2]",
                State = HybridEnrollmentState.AdminReview,
                IsOpen = true,
                ConsumesSeat = false,
                ReasonCode = "PreferredSectionFull"
            };
            fixture.Db.HybridEnrollmentRequests.Add(reviewReq);
            await fixture.Db.SaveChangesAsync();

            // Admin resolves by selecting Section 1 (10-A)
            var resolveReq = new ResolveHybridEnrollmentRequest
            {
                RequestId = reviewReq.RequestId,
                Action = "SelectSection",
                ClassId = 1,
                Reason = "Manually allocated by admin"
            };

            var resolved = await fixture.HybridService.ResolveAdminReviewAsync(300, resolveReq);
            Assert.NotNull(resolved);
            Assert.Equal("ReadyForCheckout", resolved.Status);
            Assert.Equal(1, resolved.ClassId);

            var inDb = await fixture.Db.HybridEnrollmentRequests.FindAsync(reviewReq.RequestId);
            Assert.NotNull(inDb);
            Assert.Equal(HybridEnrollmentState.ReadyForCheckout, inDb.State);
            Assert.Equal(1, inDb.ClassId);
            Assert.Equal(300, inDb.DecidedByAdminUserId);
            Assert.Equal("Manually allocated by admin", inDb.DecisionReason);
        }

        // ── T_ENR_11: Dynamic capacity computation deducting holds ────────────────
        [Fact]
        public async Task T_ENR_11_DynamicCapacityComputation_DeductingHolds()
        {
            using var fixture = new HybridEnrollmentFixture();
            // Class A (Id 1) has MaxCapacity = 2.
            // Check initial options:
            var optionsBefore = await fixture.HybridService.GetCheckoutOptionsAsync(
                userId: 100, planId: 1, childStudentId: null, subjectIds: new List<int> { 1, 2 }, weekStart: null);

            var sectionBefore = optionsBefore.Sections.FirstOrDefault(s => s.ClassId == 1);
            Assert.NotNull(sectionBefore);
            Assert.Equal(2, sectionBefore.RemainingSeats);

            // User 1 initiates checkout (creating an active 30-min hold on Class A)
            fixture.MockStripeService
                .Setup(s => s.CreateCheckoutSessionAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<string?>(),
                    It.IsAny<DateTime?>(), It.IsAny<Dictionary<string, string>?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(("https://checkout.stripe.com/pay", "cs_hold_11"));

            var checkoutReq = new InitiateCheckoutRequest
            {
                PlanId = 1,
                SuccessUrl = "https://masarak.com/success",
                CancelUrl = "https://masarak.com/cancel",
                SubjectIds = new List<int> { 1, 2 },
                PreferredClassId = 1
            };
            await fixture.HybridService.InitiateHybridCheckoutAsync(100, checkoutReq);

            // Now check options for Student 2: remaining seats in Class A should be 1 (2 cap - 1 hold)
            var optionsAfter = await fixture.HybridService.GetCheckoutOptionsAsync(
                userId: 101, planId: 1, childStudentId: null, subjectIds: new List<int> { 1, 2 }, weekStart: null);

            var sectionAfter = optionsAfter.Sections.FirstOrDefault(s => s.ClassId == 1);
            Assert.NotNull(sectionAfter);
            Assert.Equal(1, sectionAfter.RemainingSeats);
        }

        // ── T_ENR_12: Webhook and browser verification convergence ────────────────
        [Fact]
        public async Task T_ENR_12_WebhookAndBrowserVerification_Convergence()
        {
            using var fixture = new HybridEnrollmentFixture();
            var sessionId = "cs_test_converge_12";
            fixture.MockStripeService
                .Setup(s => s.CreateCheckoutSessionAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<string?>(),
                    It.IsAny<DateTime?>(), It.IsAny<Dictionary<string, string>?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(("https://checkout.stripe.com/pay", sessionId));

            var checkoutReq = new InitiateCheckoutRequest
            {
                PlanId = 1,
                SuccessUrl = "https://masarak.com/success",
                CancelUrl = "https://masarak.com/cancel",
                SubjectIds = new List<int> { 1, 2 },
                PreferredClassId = 1
            };
            var initResult = await fixture.HybridService.InitiateHybridCheckoutAsync(100, checkoutReq);

            var stripeSession = new StripeSession
            {
                Id = sessionId,
                PaymentStatus = "paid",
                Status = "complete",
                AmountTotal = 20000,
                Currency = "egp",
                Metadata = new Dictionary<string, string>
                {
                    ["requestId"] = initResult.RequestId.ToString()!,
                    ["userId"] = "100"
                }
            };
            fixture.MockStripeService
                .Setup(s => s.GetSessionAsync(sessionId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(stripeSession);

            // Case A: Browser verify runs first
            var verifyResult = await fixture.HybridService.VerifyHybridCheckoutAsync(100, sessionId);
            Assert.NotNull(verifyResult);
            Assert.Equal("Confirmed", verifyResult.Status);
            Assert.Equal(1, verifyResult.ClassId);

            // Case B: Webhook arrives subsequently
            var webhookResult = await fixture.HybridService.SettleHybridEnrollmentAsync(sessionId, isWebhook: true);
            Assert.NotNull(webhookResult);
            Assert.Equal("Confirmed", webhookResult.Status);

            // Both converged to Confirmed state
            var finalEntity = await fixture.Db.HybridEnrollmentRequests.FirstOrDefaultAsync(r => r.RequestId == initResult.RequestId);
            Assert.NotNull(finalEntity);
            Assert.Equal(HybridEnrollmentState.Confirmed, finalEntity.State);
            Assert.False(finalEntity.IsOpen);
        }

        // ── T_ENR_13: Hybrid Student Subject Entitlement Security Invariant ──────
        [Fact]
        public async Task T_ENR_13_HybridStudent_AccessingUnenrolledSubject_ThrowsUnauthorized()
        {
            using var fixture = new HybridEnrollmentFixture();
            var sessionService = fixture.CreateSessionService();

            // 1. Create a live session for Physics (Subject 2) in Class 1 (10-A)
            var session = Session.Schedule(
                assignmentId: 2, // TA 2 is Physics in 10-A
                classId: 1,
                title: "Physics Live Lab",
                description: "Lab session",
                scheduledAt: DateTime.UtcNow,
                durationMinutes: 45,
                embedUrl: null);
            session.SessionId = 501;
            session.MarkLive();
            fixture.Db.Sessions.Add(session);

            // 2. Student 1 is enrolled in Class 1 as PerSubject, but ONLY has Math (Subject 1)
            var enrollment = StudentClass.Enroll(1, 1, fixture.CurrentYear, EnrollmentType.PerSubject);
            enrollment.StudentClassSubjects.Add(new StudentClassSubject { SubjectId = 1 }); // Math ONLY
            fixture.Db.StudentClasses.Add(enrollment);

            // 3. Give Student 1 an active subscription
            var sub = new Subscription
            {
                UserId = 100,
                PlanId = 1,
                Status = SubscriptionStatus.Active,
                StartDate = DateTime.UtcNow.AddDays(-1),
                EndDate = DateTime.UtcNow.AddDays(29)
            };
            sub.SubscriptionSubjects.Add(new SubscriptionSubject { SubjectId = 1 });
            sub.SubscriptionSubjects.Add(new SubscriptionSubject { SubjectId = 2 });
            fixture.Db.Subscriptions.Add(sub);
            await fixture.Db.SaveChangesAsync();

            // 4. Student 1 attempts to access Physics session (Subject 2) -> must throw UnauthorizedAccessException
            var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                sessionService.GetStudentSessionByIdAsync(100, 501));

            Assert.Contains("Forbidden: Student is not eligible for this session.", ex.Message);

            // 5. Now grant Student 1 entitlement to Physics (Subject 2) as well
            enrollment.StudentClassSubjects.Add(new StudentClassSubject { StudentClassId = enrollment.StudentClassId, SubjectId = 2 });
            await fixture.Db.SaveChangesAsync();

            // 6. Accessing Physics session should now succeed
            var sessionDto = await sessionService.GetStudentSessionByIdAsync(100, 501);
            Assert.NotNull(sessionDto);
            Assert.Equal("Physics Live Lab", sessionDto.Title);
        }

        // ══════════════════════════════════════════════════════════════════════
        // REAL SQL SERVER INTEGRATION TESTS (PHASE 4 GATE)
        // ══════════════════════════════════════════════════════════════════════

        // ── T_ENR_SQL_01: Real SQL Server Schema and Migration Index Verification ──
        [Fact]
        public async Task T_ENR_SQL_01_SchemaAndMigration_ValidatesIndexes()
        {
            var (ctx, dbName, cleanup) = await HybridEnrollmentFixture.CreateIsolatedSqlServerDatabaseAsync();
            try
            {
                // Verify table creation
                var tableCount = await ctx.Database
                    .SqlQueryRaw<int>("SELECT COUNT(*) as Value FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'hybrid_enrollment_requests'")
                    .FirstOrDefaultAsync();
                Assert.Equal(1, tableCount);

                // Verify indexes exist on the table
                var indexCount = await ctx.Database
                    .SqlQueryRaw<int>("SELECT COUNT(*) as Value FROM sys.indexes WHERE object_id = OBJECT_ID('hybrid_enrollment_requests') AND name IS NOT NULL")
                    .FirstOrDefaultAsync();
                Assert.True(indexCount > 0);
            }
            finally
            {
                await cleanup();
            }
        }

        // ── T_ENR_SQL_02: Seat hold persistence after transaction commit on SQL Server ──
        [Fact]
        public async Task T_ENR_SQL_02_SeatHold_PersistsAfterCommit()
        {
            var (ctx, dbName, cleanup) = await HybridEnrollmentFixture.CreateIsolatedSqlServerDatabaseAsync();
            try
            {
                await HybridEnrollmentFixture.SeedSqlServerFixturesAsync(ctx, DateTime.UtcNow.Year);

                var mockStripe = new Mock<IStripeService>();
                mockStripe.Setup(s => s.CreateCheckoutSessionAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<string?>(),
                    It.IsAny<DateTime?>(), It.IsAny<Dictionary<string, string>?>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(("https://checkout.stripe.com/pay/sql_02", "cs_sql_02"));

                var service = new HybridEnrollmentService(ctx, mockStripe.Object, new Mock<ISubscriptionAccessService>().Object, new Mock<ILogger<HybridEnrollmentService>>().Object);

                var req = new InitiateCheckoutRequest
                {
                    PlanId = 1,
                    SuccessUrl = "https://masarak.com/success",
                    CancelUrl = "https://masarak.com/cancel",
                    SubjectIds = new List<int> { 1, 2 },
                    PreferredClassId = 1,
                    ChildStudentId = 100
                };

                var res = await service.InitiateHybridCheckoutAsync(200, req);
                Assert.Equal("cs_sql_02", res.SessionId);

                // Re-read with a fresh DbContext instance from SQL Server
                var options = new DbContextOptionsBuilder<Context>()
                    .UseSqlServer(HybridEnrollmentFixture.TestSqlServerConnectionString(dbName))
                    .Options;
                await using var freshCtx = new Context(options);

                var hold = await freshCtx.HybridEnrollmentRequests.FirstOrDefaultAsync(r => r.RequestId == res.RequestId);
                Assert.NotNull(hold);
                Assert.True(hold.IsOpen);
                Assert.True(hold.ConsumesSeat);
                Assert.Equal(HybridEnrollmentState.AwaitingPayment, hold.State);
                Assert.NotNull(hold.HoldUntilUtc);
                Assert.True(hold.HoldUntilUtc > DateTime.UtcNow.AddMinutes(25));
            }
            finally
            {
                await cleanup();
            }
        }

        // ── T_ENR_SQL_03: Two concurrent buyers against ONE remaining seat on SQL Server ──
        [Fact]
        public async Task T_ENR_SQL_03_TwoConcurrentBuyers_OneRemainingSeat_ExactlyOneWins_NoOversell()
        {
            var (ctx, dbName, cleanup) = await HybridEnrollmentFixture.CreateIsolatedSqlServerDatabaseAsync();
            try
            {
                await HybridEnrollmentFixture.SeedSqlServerFixturesAsync(ctx, DateTime.UtcNow.Year);

                var mockStripe = new Mock<IStripeService>();
                mockStripe.Setup(s => s.CreateCheckoutSessionAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<string?>(),
                    It.IsAny<DateTime?>(), It.IsAny<Dictionary<string, string>?>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(("https://checkout.stripe.com/pay/sql_concurrency", "cs_sql_concurrency"));

                var connStr = HybridEnrollmentFixture.TestSqlServerConnectionString(dbName);

                // Independent connections & DbContexts for Buyer 1 (Parent 200 / Student 100) and Buyer 2 (Parent 201 / Student 101)
                var opt1 = new DbContextOptionsBuilder<Context>().UseSqlServer(connStr).Options;
                var opt2 = new DbContextOptionsBuilder<Context>().UseSqlServer(connStr).Options;

                await using var ctx1 = new Context(opt1);
                await using var ctx2 = new Context(opt2);

                var service1 = new HybridEnrollmentService(ctx1, mockStripe.Object, new Mock<ISubscriptionAccessService>().Object, new Mock<ILogger<HybridEnrollmentService>>().Object);
                var service2 = new HybridEnrollmentService(ctx2, mockStripe.Object, new Mock<ISubscriptionAccessService>().Object, new Mock<ILogger<HybridEnrollmentService>>().Object);

                var req1 = new InitiateCheckoutRequest { PlanId = 1, SuccessUrl = "http://s", CancelUrl = "http://c", SubjectIds = new List<int> { 1, 2 }, PreferredClassId = 1, ChildStudentId = 100 };
                var req2 = new InitiateCheckoutRequest { PlanId = 1, SuccessUrl = "http://s", CancelUrl = "http://c", SubjectIds = new List<int> { 1, 2 }, PreferredClassId = 1, ChildStudentId = 101 };

                CheckoutResult? r1 = null;
                CheckoutResult? r2 = null;

                var task1 = Task.Run(async () => {
                    try { r1 = await service1.InitiateHybridCheckoutAsync(200, req1); } catch { }
                });
                var task2 = Task.Run(async () => {
                    try { r2 = await service2.InitiateHybridCheckoutAsync(201, req2); } catch { }
                });

                await Task.WhenAll(task1, task2);

                // Re-read SQL Server to verify total seats held for Class 1 (Capacity = 1)
                await using var verifyCtx = new Context(new DbContextOptionsBuilder<Context>().UseSqlServer(connStr).Options);
                var activeHolds = await verifyCtx.HybridEnrollmentRequests
                    .Where(r => r.ClassId == 1 && r.ConsumesSeat && r.IsOpen)
                    .ToListAsync();

                // Exactly ONE seat hold must be committed. ZERO overselling!
                Assert.Single(activeHolds);

                bool buyer1GotSeat = r1 != null && !string.IsNullOrEmpty(r1.SessionId);
                bool buyer2GotSeat = r2 != null && !string.IsNullOrEmpty(r2.SessionId);

                Assert.True(buyer1GotSeat ^ buyer2GotSeat, "Exactly one buyer must receive a checkout session!");
            }
            finally
            {
                await cleanup();
            }
        }

        // ── T_ENR_SQL_04: Rollback on Failure leaves no dangling hold ──
        [Fact]
        public async Task T_ENR_SQL_04_RollbackOnFailure_LeavesNoDanglingHold()
        {
            var (ctx, dbName, cleanup) = await HybridEnrollmentFixture.CreateIsolatedSqlServerDatabaseAsync();
            try
            {
                await HybridEnrollmentFixture.SeedSqlServerFixturesAsync(ctx, DateTime.UtcNow.Year);

                var mockStripe = new Mock<IStripeService>();
                mockStripe.Setup(s => s.CreateCheckoutSessionAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<string?>(),
                    It.IsAny<DateTime?>(), It.IsAny<Dictionary<string, string>?>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new InvalidOperationException("Simulated Stripe gateway failure"));

                var service = new HybridEnrollmentService(ctx, mockStripe.Object, new Mock<ISubscriptionAccessService>().Object, new Mock<ILogger<HybridEnrollmentService>>().Object);

                var req = new InitiateCheckoutRequest { PlanId = 1, SuccessUrl = "http://s", CancelUrl = "http://c", SubjectIds = new List<int> { 1, 2 }, PreferredClassId = 1, ChildStudentId = 100 };

                await Assert.ThrowsAsync<InvalidOperationException>(() => service.InitiateHybridCheckoutAsync(200, req));

                // Assert SQL database has 0 active holds
                var connStr = HybridEnrollmentFixture.TestSqlServerConnectionString(dbName);
                await using var freshCtx = new Context(new DbContextOptionsBuilder<Context>().UseSqlServer(connStr).Options);

                var activeHoldCount = await freshCtx.HybridEnrollmentRequests
                    .CountAsync(r => r.ConsumesSeat && r.IsOpen);
                Assert.Equal(0, activeHoldCount);
            }
            finally
            {
                await cleanup();
            }
        }

        // ── T_ENR_SQL_05: Expired hold does not block new reservations on SQL Server ──
        [Fact]
        public async Task T_ENR_SQL_05_ExpiredHold_DoesNotBlockNewReservation()
        {
            var (ctx, dbName, cleanup) = await HybridEnrollmentFixture.CreateIsolatedSqlServerDatabaseAsync();
            try
            {
                await HybridEnrollmentFixture.SeedSqlServerFixturesAsync(ctx, DateTime.UtcNow.Year);

                // Insert an expired hold on Class 1 (Capacity = 1) for Student 2
                var expiredHold = new HybridEnrollmentRequest
                {
                    RequestId = Guid.NewGuid(),
                    StudentId = 2,
                    ClassId = 1,
                    PlanId = 1,
                    AcademicYear = DateTime.UtcNow.Year,
                    RequestedByUserId = 201,
                    State = HybridEnrollmentState.AwaitingPayment,
                    IsOpen = true,
                    ConsumesSeat = true,
                    HoldUntilUtc = DateTime.UtcNow.AddMinutes(-10), // Expired 10 mins ago
                    SubjectIdsJson = "[1,2]",
                    CreatedAtUtc = DateTime.UtcNow.AddMinutes(-40),
                    UpdatedAtUtc = DateTime.UtcNow.AddMinutes(-10)
                };
                ctx.HybridEnrollmentRequests.Add(expiredHold);
                await ctx.SaveChangesAsync();

                var mockStripe = new Mock<IStripeService>();
                mockStripe.Setup(s => s.CreateCheckoutSessionAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<string?>(),
                    It.IsAny<DateTime?>(), It.IsAny<Dictionary<string, string>?>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(("http://checkout", "cs_sql_05"));

                var service = new HybridEnrollmentService(ctx, mockStripe.Object, new Mock<ISubscriptionAccessService>().Object, new Mock<ILogger<HybridEnrollmentService>>().Object);

                var req = new InitiateCheckoutRequest { PlanId = 1, SuccessUrl = "http://s", CancelUrl = "http://c", SubjectIds = new List<int> { 1, 2 }, PreferredClassId = 1, ChildStudentId = 100 };

                // Buyer 1 (Parent 200 / Student 1) attempts to reserve -> must succeed because previous hold is expired
                var res = await service.InitiateHybridCheckoutAsync(200, req);
                Assert.Equal("cs_sql_05", res.SessionId);
                Assert.Equal(1, res.ClassId);
            }
            finally
            {
                await cleanup();
            }
        }

        // ── T_ENR_SQL_06: Duplicate signed webhook is idempotent on SQL Server ──
        [Fact]
        public async Task T_ENR_SQL_06_DuplicateWebhook_IsIdempotent()
        {
            var (ctx, dbName, cleanup) = await HybridEnrollmentFixture.CreateIsolatedSqlServerDatabaseAsync();
            try
            {
                await HybridEnrollmentFixture.SeedSqlServerFixturesAsync(ctx, DateTime.UtcNow.Year);

                var mockStripe = new Mock<IStripeService>();
                mockStripe.Setup(s => s.CreateCheckoutSessionAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<string?>(),
                    It.IsAny<DateTime?>(), It.IsAny<Dictionary<string, string>?>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(("http://checkout", "cs_sql_06"));

                var mockSession = new StripeSession
                {
                    Id = "cs_sql_06",
                    PaymentStatus = "paid",
                    Status = "complete",
                    Currency = "egp",
                    AmountTotal = 20000,
                    PaymentIntentId = "pi_sql_06"
                };
                mockStripe.Setup(s => s.GetSessionAsync("cs_sql_06", It.IsAny<CancellationToken>()))
                    .ReturnsAsync(mockSession);

                var service = new HybridEnrollmentService(ctx, mockStripe.Object, new Mock<ISubscriptionAccessService>().Object, new Mock<ILogger<HybridEnrollmentService>>().Object);

                var req = new InitiateCheckoutRequest { PlanId = 1, SuccessUrl = "http://s", CancelUrl = "http://c", SubjectIds = new List<int> { 1, 2 }, PreferredClassId = 1, ChildStudentId = 100 };
                var initRes = await service.InitiateHybridCheckoutAsync(200, req);

                // First webhook execution
                var res1 = await service.SettleHybridEnrollmentAsync("cs_sql_06", null, isWebhook: true);
                Assert.Equal("Confirmed", res1.Status);

                // Second duplicate webhook execution
                var res2 = await service.SettleHybridEnrollmentAsync("cs_sql_06", null, isWebhook: true);
                Assert.Equal("Confirmed", res2.Status);

                // Assert exactly ONE subscription and ONE payment in SQL Server
                var connStr = HybridEnrollmentFixture.TestSqlServerConnectionString(dbName);
                await using var freshCtx = new Context(new DbContextOptionsBuilder<Context>().UseSqlServer(connStr).Options);

                var subCount = await freshCtx.Subscriptions.CountAsync(s => s.UserId == 100);
                var paymentCount = await freshCtx.Payments.CountAsync();
                Assert.Equal(1, subCount);
                Assert.Equal(1, paymentCount);
            }
            finally
            {
                await cleanup();
            }
        }

        // ── T_ENR_SQL_07: Delayed payment when seat is taken enters PaidReview on SQL Server ──
        [Fact]
        public async Task T_ENR_SQL_07_DelayedPayment_WhenSeatTaken_EntersPaidReview()
        {
            var (ctx, dbName, cleanup) = await HybridEnrollmentFixture.CreateIsolatedSqlServerDatabaseAsync();
            try
            {
                await HybridEnrollmentFixture.SeedSqlServerFixturesAsync(ctx, DateTime.UtcNow.Year);

                var mockStripe = new Mock<IStripeService>();
                mockStripe.Setup(s => s.CreateCheckoutSessionAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<string?>(),
                    It.IsAny<DateTime?>(), It.IsAny<Dictionary<string, string>?>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(("http://checkout", "cs_sql_07"));

                var mockSession = new StripeSession
                {
                    Id = "cs_sql_07",
                    PaymentStatus = "paid",
                    Status = "complete",
                    Currency = "egp",
                    AmountTotal = 20000,
                    PaymentIntentId = "pi_sql_07"
                };
                mockStripe.Setup(s => s.GetSessionAsync("cs_sql_07", It.IsAny<CancellationToken>()))
                    .ReturnsAsync(mockSession);

                var service = new HybridEnrollmentService(ctx, mockStripe.Object, new Mock<ISubscriptionAccessService>().Object, new Mock<ILogger<HybridEnrollmentService>>().Object);

                var req = new InitiateCheckoutRequest { PlanId = 1, SuccessUrl = "http://s", CancelUrl = "http://c", SubjectIds = new List<int> { 1, 2 }, PreferredClassId = 1, ChildStudentId = 100 };
                var initRes = await service.InitiateHybridCheckoutAsync(200, req);

                // Expire the hold so the seat reservation lapses
                var holdEntity = await ctx.HybridEnrollmentRequests.FirstAsync(r => r.RequestId == initRes.RequestId);
                holdEntity.HoldUntilUtc = DateTime.UtcNow.AddMinutes(-10);
                await ctx.SaveChangesAsync();

                // Now fill Class 1 to max capacity by enrolling another student
                var competingEnrollment = StudentClass.Enroll(2, 1, DateTime.UtcNow.Year, EnrollmentType.FullClass);
                ctx.StudentClasses.Add(competingEnrollment);
                await ctx.SaveChangesAsync();

                // Webhook arrives for the first student
                var res = await service.SettleHybridEnrollmentAsync("cs_sql_07", null, isWebhook: true);

                // Since Class 1 is now full, request enters PaidReview!
                Assert.Equal("PaidReview", res.Status);

                var connStr = HybridEnrollmentFixture.TestSqlServerConnectionString(dbName);
                await using var freshCtx = new Context(new DbContextOptionsBuilder<Context>().UseSqlServer(connStr).Options);

                var updatedReq = await freshCtx.HybridEnrollmentRequests.FirstOrDefaultAsync(r => r.RequestId == initRes.RequestId);
                Assert.NotNull(updatedReq);
                Assert.Equal(HybridEnrollmentState.PaidReview, updatedReq.State);
                Assert.False(updatedReq.ConsumesSeat);

                var sub = await freshCtx.Subscriptions.FirstOrDefaultAsync(s => s.SubscriptionId == updatedReq.SubscriptionId);
                Assert.NotNull(sub);
                Assert.Equal(SubscriptionStatus.Pending, sub.Status);
            }
            finally
            {
                await cleanup();
            }
        }

        // ── T_ENR_SQL_08: Final consistency across StudentClass, StudentClassSubject, Payment, and Subscription ──
        [Fact]
        public async Task T_ENR_SQL_08_FinalConsistency_StudentClass_Payment_Subscription()
        {
            var (ctx, dbName, cleanup) = await HybridEnrollmentFixture.CreateIsolatedSqlServerDatabaseAsync();
            try
            {
                await HybridEnrollmentFixture.SeedSqlServerFixturesAsync(ctx, DateTime.UtcNow.Year);

                var mockStripe = new Mock<IStripeService>();
                mockStripe.Setup(s => s.CreateCheckoutSessionAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<string?>(),
                    It.IsAny<DateTime?>(), It.IsAny<Dictionary<string, string>?>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(("http://checkout", "cs_sql_08"));

                var mockSession = new StripeSession
                {
                    Id = "cs_sql_08",
                    PaymentStatus = "paid",
                    Status = "complete",
                    Currency = "egp",
                    AmountTotal = 20000,
                    PaymentIntentId = "pi_sql_08"
                };
                mockStripe.Setup(s => s.GetSessionAsync("cs_sql_08", It.IsAny<CancellationToken>()))
                    .ReturnsAsync(mockSession);

                var service = new HybridEnrollmentService(ctx, mockStripe.Object, new Mock<ISubscriptionAccessService>().Object, new Mock<ILogger<HybridEnrollmentService>>().Object);

                var req = new InitiateCheckoutRequest { PlanId = 1, SuccessUrl = "http://s", CancelUrl = "http://c", SubjectIds = new List<int> { 1, 2 }, PreferredClassId = 1, ChildStudentId = 100 };
                var initRes = await service.InitiateHybridCheckoutAsync(200, req);
                var verifyRes = await service.SettleHybridEnrollmentAsync("cs_sql_08", null, isWebhook: true);

                Assert.Equal("Confirmed", verifyRes.Status);

                // Assert final consistency in SQL Server
                var connStr = HybridEnrollmentFixture.TestSqlServerConnectionString(dbName);
                await using var freshCtx = new Context(new DbContextOptionsBuilder<Context>().UseSqlServer(connStr).Options);

                // 1. StudentClass
                var sc = await freshCtx.StudentClasses.Include(c => c.StudentClassSubjects)
                    .FirstOrDefaultAsync(c => c.StudentId == 1 && c.ClassId == 1);
                Assert.NotNull(sc);
                Assert.True(sc.IsActive);
                Assert.Equal(EnrollmentType.PerSubject, sc.EnrollmentType);

                // 2. StudentClassSubject: both Math (1) and Physics (2)
                var subjects = sc.StudentClassSubjects.Select(s => s.SubjectId).OrderBy(id => id).ToList();
                Assert.Equal(new[] { 1, 2 }, subjects);

                // 3. Subscription
                var sub = await freshCtx.Subscriptions.FirstOrDefaultAsync(s => s.UserId == 100);
                Assert.NotNull(sub);
                Assert.Equal(SubscriptionStatus.Active, sub.Status);
                Assert.True(sub.StartDate <= DateTime.UtcNow);
                Assert.True(sub.EndDate > DateTime.UtcNow);

                // 4. Payment
                var p = await freshCtx.Payments.FirstOrDefaultAsync(pay => pay.SubscriptionId == sub.SubscriptionId);
                Assert.NotNull(p);
                Assert.Equal(PaymentStatus.Completed, p.Status);
                Assert.Equal(200m, p.Amount);
                Assert.Equal("EGP", p.Currency);
            }
            finally
            {
                await cleanup();
            }
        }

        // ── T_ENR_SQL_09: Admin manual placement vs Parent checkout last-seat race on SQL Server ──
        [Fact]
        public async Task T_ENR_SQL_09_AdminVsParent_LastSeatConcurrency_ExactlyOneWins_NoOversell()
        {
            var (ctx, dbName, cleanup) = await HybridEnrollmentFixture.CreateIsolatedSqlServerDatabaseAsync();
            try
            {
                await HybridEnrollmentFixture.SeedSqlServerFixturesAsync(ctx, DateTime.UtcNow.Year);

                // Give Student 2 (UserId 101) an active FullCurriculum-like subscription so Admin EnrollStudentAsync can attempt placement
                var plan2 = new Plan
                {
                    Name = "Monthly Full",
                    Type = PlanType.Monthly,
                    PriceMonthly = 500m,
                    Currency = "EGP",
                    DurationDays = 30,
                    MaxSubjects = 8,
                    IsActive = true,
                    HasLiveClass = true
                };
                ctx.Plans.Add(plan2);
                await ctx.SaveChangesAsync();

                ctx.Subscriptions.Add(new Subscription
                {
                    UserId = 101,
                    PlanId = plan2.PlanId,
                    Status = SubscriptionStatus.Active,
                    ActivationMethod = ActivationMethod.AdminManual,
                    CreatedAt = DateTime.UtcNow,
                    StartDate = DateTime.UtcNow.AddDays(-1),
                    EndDate = DateTime.UtcNow.AddDays(29)
                });
                await ctx.SaveChangesAsync();

                var mockStripe = new Mock<IStripeService>();
                mockStripe.Setup(s => s.CreateCheckoutSessionAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<string?>(),
                    It.IsAny<DateTime?>(), It.IsAny<Dictionary<string, string>?>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(("https://checkout.stripe.com/pay/sql_admin_race", "cs_sql_admin_race"));

                var connStr = HybridEnrollmentFixture.TestSqlServerConnectionString(dbName);
                var optParent = new DbContextOptionsBuilder<Context>().UseSqlServer(connStr).Options;
                var optAdmin = new DbContextOptionsBuilder<Context>().UseSqlServer(connStr).Options;

                await using var ctxParent = new Context(optParent);
                await using var ctxAdmin = new Context(optAdmin);

                var parentHybridSvc = new HybridEnrollmentService(
                    ctxParent, mockStripe.Object, new Mock<ISubscriptionAccessService>().Object, new Mock<ILogger<HybridEnrollmentService>>().Object);

                var distCache = new Microsoft.Extensions.Caching.Distributed.MemoryDistributedCache(
                    Microsoft.Extensions.Options.Options.Create(new Microsoft.Extensions.Caching.Memory.MemoryDistributedCacheOptions()));
                var academicSvc = new AcademicService(
                    new Masarak.Infrastructure.Persistence.Repositories.GradeRepository(ctxAdmin),
                    new Masarak.Infrastructure.Persistence.Repositories.ClassRepository(ctxAdmin),
                    new Masarak.Infrastructure.Persistence.Repositories.SubjectRepository(ctxAdmin),
                    new Masarak.Infrastructure.Persistence.Repositories.TeachingAssignmentRepository(ctxAdmin),
                    new Masarak.Infrastructure.Persistence.Repositories.StudentClassRepository(ctxAdmin),
                    new Masarak.Infrastructure.Persistence.Repositories.UserRepository(ctxAdmin),
                    distCache,
                    ctxAdmin);

                var parentReq = new InitiateCheckoutRequest
                {
                    PlanId = 1,
                    SuccessUrl = "http://s",
                    CancelUrl = "http://c",
                    SubjectIds = new List<int> { 1, 2 },
                    PreferredClassId = 1,
                    ChildStudentId = 100
                };
                var adminReq = new EnrollStudentRequest { StudentId = 101, ClassId = 1, AcademicYear = DateTime.UtcNow.Year };

                CheckoutResult? parentRes = null;
                StudentClassDto? adminRes = null;

                var t1 = Task.Run(async () => { try { parentRes = await parentHybridSvc.InitiateHybridCheckoutAsync(200, parentReq); } catch { } });
                var t2 = Task.Run(async () => { try { adminRes = await academicSvc.EnrollStudentAsync(adminReq); } catch { } });
                await Task.WhenAll(t1, t2);

                await using var verifyCtx = new Context(new DbContextOptionsBuilder<Context>().UseSqlServer(connStr).Options);
                var activePlacements = await verifyCtx.StudentClasses.CountAsync(sc => sc.ClassId == 1 && sc.IsActive);
                var activeHolds = await verifyCtx.HybridEnrollmentRequests.CountAsync(r => r.ClassId == 1 && r.ConsumesSeat && r.IsOpen);

                // Total committed seats (enrolled + held) for Class 1 (MaxCapacity = 1) MUST NOT EXCEED 1!
                Assert.Equal(1, activePlacements + activeHolds);
                bool parentGotSeat = parentRes != null && !string.IsNullOrEmpty(parentRes.SessionId);
                bool adminPlaced = adminRes != null && adminRes.ClassId == 1;
                Assert.True(parentGotSeat ^ adminPlaced, "Exactly one of Parent Checkout or Admin Manual Enrollment must win the final seat.");
            }
            finally
            {
                await cleanup();
            }
        }

        // ── T_ENR_SQL_10: Admin resolve RowVersion, PaidReview verification, and Stripe refund confirmation ──
        [Fact]
        public async Task T_ENR_SQL_10_AdminResolve_RowVersion_PaidReviewVerification_And_StripeRefundConfirmation()
        {
            var (ctx, dbName, cleanup) = await HybridEnrollmentFixture.CreateIsolatedSqlServerDatabaseAsync();
            try
            {
                await HybridEnrollmentFixture.SeedSqlServerFixturesAsync(ctx, DateTime.UtcNow.Year);

                var mockStripe = new Mock<IStripeService>();
                var service = new HybridEnrollmentService(ctx, mockStripe.Object, new Mock<ISubscriptionAccessService>().Object, new Mock<ILogger<HybridEnrollmentService>>().Object);

                // Seed an unverified PaidReview request (PaymentId == null)
                var unverifiedPaidReview = new HybridEnrollmentRequest
                {
                    RequestId = Guid.NewGuid(),
                    StudentId = 1,
                    RequestedByUserId = 200,
                    AcademicYear = DateTime.UtcNow.Year,
                    PlanId = 1,
                    SubjectIdsJson = "[1,2]",
                    State = HybridEnrollmentState.PaidReview,
                    IsOpen = true,
                    ConsumesSeat = false,
                    ReasonCode = "DelayedPayment_NoCapacity",
                    PaymentId = null,
                    StripeSessionId = "cs_unverified_paidreview",
                    CreatedAtUtc = DateTime.UtcNow,
                    UpdatedAtUtc = DateTime.UtcNow
                };
                ctx.HybridEnrollmentRequests.Add(unverifiedPaidReview);
                await ctx.SaveChangesAsync();

                var realVersion = Convert.ToBase64String(unverifiedPaidReview.Version);

                // 1. Missing or stale RowVersion must fail with 409 VERSION_CONFLICT
                var exMissingVer = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                    service.ResolveAdminReviewAsync(300, new ResolveHybridEnrollmentRequest
                    {
                        RequestId = unverifiedPaidReview.RequestId,
                        Action = "SelectSection",
                        ClassId = 1,
                        Reason = "No version",
                        Version = null
                    }));
                Assert.Contains("409 VERSION_CONFLICT", exMissingVer.Message);

                var exStaleVer = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                    service.ResolveAdminReviewAsync(300, new ResolveHybridEnrollmentRequest
                    {
                        RequestId = unverifiedPaidReview.RequestId,
                        Action = "SelectSection",
                        ClassId = 1,
                        Reason = "Stale version",
                        Version = Convert.ToBase64String(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 })
                    }));
                Assert.Contains("409 VERSION_CONFLICT", exStaleVer.Message);

                // 2. Unverified PaidReview (no completed PaymentId) cannot be marked Confirmed
                var exUnverified = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                    service.ResolveAdminReviewAsync(300, new ResolveHybridEnrollmentRequest
                    {
                        RequestId = unverifiedPaidReview.RequestId,
                        Action = "SelectSection",
                        ClassId = 1,
                        Reason = "Attempt confirm unverified",
                        Version = realVersion
                    }));
                Assert.Contains("409 PAYMENT_UNVERIFIED", exUnverified.Message);

                // Attach verified Subscription + Completed Payment, and test ConfirmRefund without Stripe confirmation
                var sub = new Subscription
                {
                    UserId = 100,
                    PlanId = 1,
                    Status = SubscriptionStatus.Pending,
                    ActivationMethod = ActivationMethod.Stripe,
                    StripeSessionId = "cs_unverified_paidreview",
                    StripeSubscriptionId = "sub_real_123",
                    CreatedAt = DateTime.UtcNow,
                    StartDate = DateTime.UtcNow,
                    EndDate = DateTime.UtcNow.AddDays(30)
                };
                ctx.Subscriptions.Add(sub);
                await ctx.SaveChangesAsync();

                var pay = new Payment
                {
                    SubscriptionId = sub.SubscriptionId,
                    Amount = 200m,
                    Currency = "EGP",
                    Status = PaymentStatus.Completed,
                    Provider = PaymentProvider.Stripe,
                    Gateway = "Stripe",
                    StripePaymentIntentId = "pi_real_123",
                    CreatedAt = DateTime.UtcNow,
                    PaidAt = DateTime.UtcNow
                };
                ctx.Payments.Add(pay);
                await ctx.SaveChangesAsync();

                unverifiedPaidReview.SubscriptionId = sub.SubscriptionId;
                unverifiedPaidReview.PaymentId = pay.PaymentId;
                await ctx.SaveChangesAsync();
                var updatedVersion = Convert.ToBase64String(unverifiedPaidReview.Version);

                // 3. ConfirmRefund MUST fail closed when Stripe does not confirm refund/cancellation
                mockStripe.Setup(s => s.VerifyRefundAndCancellationAsync("cs_unverified_paidreview", "sub_real_123", "pi_real_123", It.IsAny<CancellationToken>()))
                    .ReturnsAsync(false);

                var exRefundUnconfirmed = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                    service.ResolveAdminReviewAsync(300, new ResolveHybridEnrollmentRequest
                    {
                        RequestId = unverifiedPaidReview.RequestId,
                        Action = "ConfirmRefund",
                        Reason = "Attempt refund without Stripe verification",
                        Version = updatedVersion
                    }));
                Assert.Contains("409 REFUND_NOT_CONFIRMED", exRefundUnconfirmed.Message);

                // 4. ConfirmRefund succeeds ONLY after Stripe confirms full refund and subscription cancellation
                mockStripe.Setup(s => s.VerifyRefundAndCancellationAsync("cs_unverified_paidreview", "sub_real_123", "pi_real_123", It.IsAny<CancellationToken>()))
                    .ReturnsAsync(true);

                var refundedDto = await service.ResolveAdminReviewAsync(300, new ResolveHybridEnrollmentRequest
                {
                    RequestId = unverifiedPaidReview.RequestId,
                    Action = "ConfirmRefund",
                    Reason = "Verified Stripe refund",
                    Version = updatedVersion
                });
                Assert.Equal("Refunded", refundedDto.Status);
            }
            finally
            {
                await cleanup();
            }
        }

        // ── T_ENR_SEC_01: Real Stripe HMAC webhook signature verification, expiry, and browser-return safety ──
        [Fact]
        public async Task T_ENR_SEC_01_StripeWebhook_SignatureValidation_Expiry_And_BrowserReturnSafety()
        {
            using var fixture = new HybridEnrollmentFixture();
            const string webhookSecret = "whsec_test_masarak_enr01_secret";

            var envMock = new Mock<Microsoft.AspNetCore.Hosting.IWebHostEnvironment>();
            envMock.SetupGet(e => e.EnvironmentName).Returns("Development");

            var realStripeService = new StripeService(
                Microsoft.Extensions.Options.Options.Create(new Masarak.Infrastructure.Configurations.StripeSettings
                {
                    SecretKey = "sk_test_masarak_non_live",
                    WebhookSecret = webhookSecret
                }),
                new Mock<ILogger<StripeService>>().Object,
                envMock.Object);

            // Helper to sign Stripe webhook payloads using official Stripe v1 HMAC-SHA256 format
            static string SignPayload(string payload, string secret, long timestamp)
            {
                var signedPayload = $"{timestamp}.{payload}";
                using var hmac = new System.Security.Cryptography.HMACSHA256(System.Text.Encoding.UTF8.GetBytes(secret));
                var hash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(signedPayload));
                var hex = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                return $"t={timestamp},v1={hex}";
            }

            var reqId = Guid.NewGuid();
            var sessionId = "cs_real_sig_test_01";
            var sub = new Subscription
            {
                UserId = 100,
                PlanId = 1,
                Status = SubscriptionStatus.Pending,
                ActivationMethod = ActivationMethod.Stripe,
                StripeSessionId = sessionId,
                CreatedAt = DateTime.UtcNow,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddDays(30)
            };
            fixture.Db.Subscriptions.Add(sub);
            await fixture.Db.SaveChangesAsync();

            var hybridReq = new HybridEnrollmentRequest
            {
                RequestId = reqId,
                StudentId = 1,
                RequestedByUserId = 200,
                AcademicYear = fixture.CurrentYear,
                PlanId = 1,
                ClassId = 1,
                SubscriptionId = sub.SubscriptionId,
                SubjectIdsJson = "[1,2]",
                State = HybridEnrollmentState.AwaitingPayment,
                IsOpen = true,
                ConsumesSeat = true,
                HoldUntilUtc = DateTime.UtcNow.AddMinutes(30),
                AgreedAmountMinorUnits = 20000,
                Currency = "EGP",
                PlanDurationDays = 30,
                StripeSessionId = sessionId,
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow
            };
            fixture.Db.HybridEnrollmentRequests.Add(hybridReq);
            await fixture.Db.SaveChangesAsync();

            var subService = new SubscriptionService(
                new Masarak.Infrastructure.Persistence.Repositories.SubscriptionRepository(fixture.Db),
                new Masarak.Infrastructure.Persistence.Repositories.PlanRepository(fixture.Db),
                new Masarak.Infrastructure.Persistence.Repositories.PaymentRepository(fixture.Db),
                new Masarak.Infrastructure.Persistence.Repositories.ParentStudentLinkRepository(fixture.Db),
                new Masarak.Infrastructure.Persistence.Repositories.UserRepository(fixture.Db),
                realStripeService,
                fixture.MockAccessService.Object,
                serviceProvider: null);

            // 1. Browser return with mock_session_ MUST NEVER confirm enrollment
            var mockVerifyRes = await fixture.HybridService.VerifyHybridCheckoutAsync(200, "mock_session_fake123");
            Assert.Equal("Failed", mockVerifyRes.Status);
            Assert.False(await subService.VerifyCheckoutSessionAsync(200, "mock_session_fake123"));

            // 2. Missing or tampered webhook signature MUST fail closed
            var expiredEventPayload = $@"{{
              ""id"": ""evt_expired_01"",
              ""object"": ""event"",
              ""api_version"": ""2024-06-20"",
              ""type"": ""checkout.session.expired"",
              ""data"": {{
                ""object"": {{
                  ""id"": ""{sessionId}"",
                  ""object"": ""checkout.session"",
                  ""status"": ""expired"",
                  ""payment_status"": ""unpaid""
                }}
              }}
            }}";

            Assert.False(realStripeService.ValidateWebhookSignature(expiredEventPayload, ""));
            Assert.False(realStripeService.ValidateWebhookSignature(expiredEventPayload, "t=12345,v1=deadbeef"));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                subService.HandleStripeWebhookAsync(expiredEventPayload, "t=12345,v1=invalidsig"));

            // 3. Stale timestamp (> 5 mins tolerance) MUST be rejected as replay
            var staleTs = DateTimeOffset.UtcNow.AddMinutes(-20).ToUnixTimeSeconds();
            var staleSig = SignPayload(expiredEventPayload, webhookSecret, staleTs);
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                subService.HandleStripeWebhookAsync(expiredEventPayload, staleSig));

            // 4. Valid signed checkout.session.completed with payment_status = "unpaid" MUST NOT confirm
            var nowTs = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var unpaidCompletedPayload = $@"{{
              ""id"": ""evt_unpaid_01"",
              ""object"": ""event"",
              ""api_version"": ""2024-06-20"",
              ""type"": ""checkout.session.completed"",
              ""data"": {{
                ""object"": {{
                  ""id"": ""{sessionId}"",
                  ""object"": ""checkout.session"",
                  ""status"": ""complete"",
                  ""payment_status"": ""unpaid""
                }}
              }}
            }}";
            var unpaidSig = SignPayload(unpaidCompletedPayload, webhookSecret, nowTs);
            await subService.HandleStripeWebhookAsync(unpaidCompletedPayload, unpaidSig);
            var afterUnpaidSub = await fixture.Db.Subscriptions.FindAsync(sub.SubscriptionId);
            Assert.Equal(SubscriptionStatus.Pending, afterUnpaidSub!.Status);

            // 5. Valid signed checkout.session.expired cancels pending subscription via SubscriptionService/Hybrid
            var validExpiredSig = SignPayload(expiredEventPayload, webhookSecret, nowTs);
            await subService.HandleStripeWebhookAsync(expiredEventPayload, validExpiredSig);
            var afterExpiredSub = await fixture.Db.Subscriptions.FindAsync(sub.SubscriptionId);
            Assert.Equal(SubscriptionStatus.Cancelled, afterExpiredSub!.Status);
        }

        // ── T_ENR_SEC_02: LiveSessionHub DrawWhiteboard authorization & grant/revoke rules ──
        [Fact]
        public async Task T_ENR_SEC_02_LiveSessionHub_DrawWhiteboard_Authorization()
        {
            using var fixture = new HybridEnrollmentFixture();

            // Schedule Session 601 for TA 1 (Teacher 1 / UserId 10, Math Subject 1, Class 1)
            var session = Session.Schedule(1, 1, "Math Live", "Algebra", DateTime.UtcNow, 45, null);
            session.SessionId = 601;
            session.MarkLive();
            fixture.Db.Sessions.Add(session);

            // Enroll Student 1 (UserId 100) in Class 1 PerSubject Math ONLY (Subject 1)
            var sc1 = StudentClass.Enroll(1, 1, fixture.CurrentYear, EnrollmentType.PerSubject);
            sc1.StudentClassSubjects.Add(new StudentClassSubject { SubjectId = 1 });
            fixture.Db.StudentClasses.Add(sc1);

            var sub1 = new Subscription
            {
                UserId = 100,
                PlanId = 1,
                Status = SubscriptionStatus.Active,
                StartDate = DateTime.UtcNow.AddDays(-1),
                EndDate = DateTime.UtcNow.AddDays(29)
            };
            sub1.SubscriptionSubjects.Add(new SubscriptionSubject { SubjectId = 1 });
            fixture.Db.Subscriptions.Add(sub1);

            // Student 2 (UserId 101) is PerSubject Physics ONLY (Subject 2), NOT Math (Subject 1)
            var sc2 = StudentClass.Enroll(2, 1, fixture.CurrentYear, EnrollmentType.PerSubject);
            sc2.StudentClassSubjects.Add(new StudentClassSubject { SubjectId = 2 });
            fixture.Db.StudentClasses.Add(sc2);

            var sub2 = new Subscription
            {
                UserId = 101,
                PlanId = 1,
                Status = SubscriptionStatus.Active,
                StartDate = DateTime.UtcNow.AddDays(-1),
                EndDate = DateTime.UtcNow.AddDays(29)
            };
            sub2.SubscriptionSubjects.Add(new SubscriptionSubject { SubjectId = 2 });
            fixture.Db.Subscriptions.Add(sub2);
            await fixture.Db.SaveChangesAsync();

            static Masarak.API.Hubs.LiveSessionHub CreateHub(Context db, int userId, string role, Mock<Microsoft.AspNetCore.SignalR.ISingleClientProxy> proxyMock)
            {
                var claims = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity(new[]
                {
                    new System.Security.Claims.Claim("userid", userId.ToString()),
                    new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, role),
                    new System.Security.Claims.Claim("name", $"User {userId}")
                }, "TestAuth"));

                var ctxMock = new Mock<Microsoft.AspNetCore.SignalR.HubCallerContext>();
                ctxMock.SetupGet(c => c.User).Returns(claims);
                ctxMock.SetupGet(c => c.ConnectionId).Returns($"conn-{userId}");

                var clientsMock = new Mock<Microsoft.AspNetCore.SignalR.IHubCallerClients>();
                clientsMock.Setup(c => c.Group(It.IsAny<string>())).Returns(proxyMock.Object);
                clientsMock.Setup(c => c.GroupExcept(It.IsAny<string>(), It.IsAny<IReadOnlyList<string>>())).Returns(proxyMock.Object);
                clientsMock.Setup(c => c.OthersInGroup(It.IsAny<string>())).Returns(proxyMock.Object);
                clientsMock.SetupGet(c => c.Caller).Returns(proxyMock.Object);

                var groupsMock = new Mock<Microsoft.AspNetCore.SignalR.IGroupManager>();

                return new Masarak.API.Hubs.LiveSessionHub(db)
                {
                    Context = ctxMock.Object,
                    Clients = clientsMock.Object,
                    Groups = groupsMock.Object
                };
            }

            var proxy = new Mock<Microsoft.AspNetCore.SignalR.ISingleClientProxy>();
            var teacherHub = CreateHub(fixture.Db, 10, AppRoles.Teacher, proxy);
            var otherTeacherHub = CreateHub(fixture.Db, 11, AppRoles.Teacher, proxy);
            var entitledStudentHub = CreateHub(fixture.Db, 100, AppRoles.Student, proxy);
            var unentitledStudentHub = CreateHub(fixture.Db, 101, AppRoles.Student, proxy);

            await teacherHub.JoinSession(601);
            await entitledStudentHub.JoinSession(601);
            try
            {
                // 1. Assigned Teacher can draw
                await teacherHub.DrawWhiteboard(601, new { x = 1, y = 2 });

                // 2. Unassigned Teacher is denied
                await Assert.ThrowsAsync<Microsoft.AspNetCore.SignalR.HubException>(() =>
                    otherTeacherHub.DrawWhiteboard(601, new { x = 1, y = 2 }));

                // 3. Entitled Student WITHOUT permission is denied
                await Assert.ThrowsAsync<Microsoft.AspNetCore.SignalR.HubException>(() =>
                    entitledStudentHub.DrawWhiteboard(601, new { x = 1, y = 2 }));

                // 4. Teacher grants permission -> Entitled student CAN draw
                await teacherHub.GrantWhiteboardAccess(601, "100");
                await entitledStudentHub.DrawWhiteboard(601, new { x = 5, y = 6 });

                // 5. Teacher revokes permission -> Entitled student is denied again
                await teacherHub.RevokeWhiteboardAccess(601, "100");
                await Assert.ThrowsAsync<Microsoft.AspNetCore.SignalR.HubException>(() =>
                    entitledStudentHub.DrawWhiteboard(601, new { x = 5, y = 6 }));

                // 6. Unentitled Student (Subject 2 only) is denied JoinSession AND DrawWhiteboard (even if granted)
                await Assert.ThrowsAsync<Microsoft.AspNetCore.SignalR.HubException>(() =>
                    unentitledStudentHub.JoinSession(601));
                await teacherHub.GrantWhiteboardAccess(601, "101");
                await Assert.ThrowsAsync<Microsoft.AspNetCore.SignalR.HubException>(() =>
                    unentitledStudentHub.DrawWhiteboard(601, new { x = 1, y = 1 }));
            }
            finally
            {
                await teacherHub.LeaveSession(601);
                await entitledStudentHub.LeaveSession(601);
            }
        }

        // ── T_ENR_SEC_03: Student Dashboard PerSubject filtering & FullCurriculum compatibility ──
        [Fact]
        public async Task T_ENR_SEC_03_StudentDashboard_PerSubjectFiltering_And_FullCurriculumCompatibility()
        {
            using var fixture = new HybridEnrollmentFixture();
            var sessionService = fixture.CreateSessionService();

            // Seed Math session (TA 1, Subject 1) & Physics session (TA 2, Subject 2) in Class 1
            var now = DateTime.UtcNow;
            var sMath = Session.Schedule(1, 1, "Math Session", "Desc", now.AddHours(1), 60, null);
            sMath.SessionId = 701;
            var sPhys = Session.Schedule(2, 1, "Physics Session", "Desc", now.AddHours(2), 60, null);
            sPhys.SessionId = 702;
            fixture.Db.Sessions.AddRange(sMath, sPhys);

            // Student 1 (UserId 100): PerSubject Math ONLY (Subject 1)
            var sc1 = StudentClass.Enroll(1, 1, fixture.CurrentYear, EnrollmentType.PerSubject);
            sc1.StudentClassSubjects.Add(new StudentClassSubject { SubjectId = 1 });
            fixture.Db.StudentClasses.Add(sc1);

            var sub1 = new Subscription
            {
                UserId = 100,
                PlanId = 1,
                Status = SubscriptionStatus.Active,
                StartDate = now.AddDays(-1),
                EndDate = now.AddDays(29)
            };
            sub1.SubscriptionSubjects.Add(new SubscriptionSubject { SubjectId = 1 });
            fixture.Db.Subscriptions.Add(sub1);

            // Student 2 (UserId 101): FullCurriculum plan in Class 1
            var fullPlan = new Plan
            {
                PlanId = 2,
                Name = "Full Curriculum",
                Type = PlanType.FullCurriculum,
                PriceMonthly = 600m,
                Currency = "EGP",
                DurationDays = 30,
                MaxSubjects = 10,
                IsActive = true,
                HasLiveClass = true
            };
            fixture.Db.Plans.Add(fullPlan);
            var sc2 = StudentClass.Enroll(2, 1, fixture.CurrentYear, EnrollmentType.FullClass);
            fixture.Db.StudentClasses.Add(sc2);
            fixture.Db.Subscriptions.Add(new Subscription
            {
                UserId = 101,
                PlanId = 2,
                Status = SubscriptionStatus.Active,
                StartDate = now.AddDays(-1),
                EndDate = now.AddDays(29)
            });
            await fixture.Db.SaveChangesAsync();

            // 1. Weekly Schedule filtering
            var sched1 = await sessionService.GetStudentScheduleAsync(100, fixture.CurrentYear, now.AddDays(-1));
            Assert.Single(sched1.Sessions);
            Assert.Equal("Math Session", sched1.Sessions.First().Title);

            var sched2 = await sessionService.GetStudentScheduleAsync(101, fixture.CurrentYear, now.AddDays(-1));
            Assert.Equal(2, sched2.Sessions.Count());

            // 2. Courses controller endpoint filtering
            var controller = new Masarak.API.Controllers.StudentAcademicController(
                sessionService, fixture.Db, new Mock<IAgoraTokenService>().Object);

            void SetCaller(int uid)
            {
                controller.ControllerContext = new Microsoft.AspNetCore.Mvc.ControllerContext
                {
                    HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext
                    {
                        User = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity(new[]
                        {
                            new System.Security.Claims.Claim("userid", uid.ToString()),
                            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, AppRoles.Student)
                        }, "Test"))
                    }
                };
            }

            SetCaller(100);
            var coursesRes1 = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(await controller.GetCourses(fixture.CurrentYear, CancellationToken.None));
            var list1 = ((IEnumerable<object>)coursesRes1.Value!).ToList();
            Assert.Single(list1);

            SetCaller(101);
            var coursesRes2 = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(await controller.GetCourses(fixture.CurrentYear, CancellationToken.None));
            var list2 = ((IEnumerable<object>)coursesRes2.Value!).ToList();
            Assert.Equal(2, list2.Count);

            // 3. Attendance summary filtering
            var attendanceSvc = new AttendanceService(
                new Masarak.Infrastructure.Persistence.Repositories.AttendanceRepository(fixture.Db),
                new Masarak.Infrastructure.Persistence.Repositories.SessionRepository(fixture.Db),
                new Masarak.Infrastructure.Persistence.Repositories.StudentClassRepository(fixture.Db),
                new Masarak.Infrastructure.Persistence.Repositories.TeachingAssignmentRepository(fixture.Db),
                new Masarak.Infrastructure.Persistence.Repositories.ParentStudentLinkRepository(fixture.Db),
                fixture.MockAccessService.Object,
                new Masarak.Domain.Services.AttendanceWindowChecker(),
                fixture.Db);

            var att1 = (await attendanceSvc.GetStudentAttendanceAsync(100, fixture.CurrentYear)).ToList();
            Assert.Single(att1);
            Assert.Equal(1, att1[0].SubjectId);

            var att2 = (await attendanceSvc.GetStudentAttendanceAsync(101, fixture.CurrentYear)).ToList();
            Assert.Equal(2, att2.Count);
        }
    }
}
