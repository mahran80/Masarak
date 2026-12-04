using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Masarak.Domain.Enums;

namespace Masarak.Domain.Entities
{
    /// <summary>
    /// ENR-01: Tracks the lifecycle, capacity hold, gateway correlation, and placement record
    /// for per-subject (hybrid) student enrollments.
    /// </summary>
    public class HybridEnrollmentRequest
    {
        public Guid RequestId { get; set; } = Guid.NewGuid();

        public int StudentId { get; set; }             // FK → students.StudentId
        public int RequestedByUserId { get; set; }     // FK → users.UserId (initiating parent or student)
        public int AcademicYear { get; set; }
        public int PlanId { get; set; }                // FK → plans.PlanId
        public int? PreferredClassId { get; set; }      // Nullable FK → classes.ClassId
        public int? ClassId { get; set; }               // Nullable FK → classes.ClassId (assigned class)
        public int? SubscriptionId { get; set; }        // Nullable FK → subscriptions.SubscriptionId
        public int? PaymentId { get; set; }             // Nullable FK → payments.PaymentId
        public int? DecidedByAdminUserId { get; set; }  // Nullable FK → users.UserId

        /// <summary>
        /// Immutable JSON array of positive integer Subject IDs representing the requested package.
        /// </summary>
        public string SubjectIdsJson { get; set; } = "[]";

        public HybridEnrollmentState State { get; set; } = HybridEnrollmentState.CreatingCheckout;
        public bool IsOpen { get; set; } = true;
        public bool ConsumesSeat { get; set; } = true;
        public string? ReasonCode { get; set; }
        public string? DecisionReason { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? HoldUntilUtc { get; set; }

        /// <summary>
        /// Concurrency rowversion managed by SQL Server.
        /// </summary>
        public byte[] Version { get; set; } = new byte[8];

        // Gateway terms & correlation snapshots
        public string? StripeSessionId { get; set; }
        public string? LastStripeEventId { get; set; }
        public string? StripeCheckoutUrl { get; set; }
        public string? SuccessUrl { get; set; }
        public string? CancelUrl { get; set; }
        public long? AgreedAmountMinorUnits { get; set; }
        public string? Currency { get; set; } = "EGP";
        public int? PlanDurationDays { get; set; }

        // Navigation
        public virtual Student Student { get; set; } = null!;
        public virtual User RequestedByUser { get; set; } = null!;
        public virtual Plan Plan { get; set; } = null!;
        public virtual Class? PreferredClass { get; set; }
        public virtual Class? Class { get; set; }
        public virtual Subscription? Subscription { get; set; }
        public virtual Payment? Payment { get; set; }
        public virtual User? DecidedByAdminUser { get; set; }

        // Helper methods for immutable subject list
        public IReadOnlyList<int> GetSubjectIds()
        {
            if (string.IsNullOrWhiteSpace(SubjectIdsJson)) return Array.Empty<int>();
            try
            {
                var list = JsonSerializer.Deserialize<List<int>>(SubjectIdsJson);
                if (list == null || list.Count == 0)
                {
                    throw new InvalidOperationException($"Corrupt or empty subject snapshot for request '{RequestId}'");
                }
                return list;
            }
            catch (Exception ex) when (ex is not InvalidOperationException)
            {
                throw new InvalidOperationException($"Corrupt subject JSON in request '{RequestId}': {ex.Message}", ex);
            }
        }

        public void SetSubjectIds(IEnumerable<int> subjectIds)
        {
            if (subjectIds == null) throw new ArgumentNullException(nameof(subjectIds));
            var sorted = subjectIds.Where(id => id > 0).Distinct().OrderBy(id => id).ToList();
            if (sorted.Count == 0) throw new ArgumentException("Subject package must contain at least one positive subject ID", nameof(subjectIds));
            SubjectIdsJson = JsonSerializer.Serialize(sorted);
        }
    }
}
