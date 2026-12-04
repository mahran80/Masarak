using Masarak.Application.DTOs;
using Masarak.Domain.Enums;

namespace Masarak.Application.Interfaces
{
    /// <summary>
    /// Application service handling all subscription-related operations.
    /// Follows the same service pattern as IAuthService.
    /// </summary>
    public interface ISubscriptionService
    {
        // ── Checkout ─────────────────────────────────────────────────────────
        Task<CheckoutResult> InitiateCheckoutAsync(int userId, InitiateCheckoutRequest request, CancellationToken ct = default);
        Task<bool> VerifyCheckoutSessionAsync(string sessionId, CancellationToken ct = default);
        Task<bool> VerifyCheckoutSessionAsync(int callerUserId, string sessionId, CancellationToken ct = default);
        Task HandleStripeWebhookAsync(string payload, string signature, CancellationToken ct = default);

        // ── ENR-01 Hybrid Enrollment ──────────────────────────────────────────
        Task<CheckoutOptionsDto> GetCheckoutOptionsAsync(int userId, int? planId, int? childStudentId, List<int>? subjectIds, DateTime? weekStart, CancellationToken ct = default);
        Task<HybridVerifyResult> VerifyHybridCheckoutAsync(int userId, string sessionId, CancellationToken ct = default);
        Task<PagedResult<HybridEnrollmentAdminDto>> GetHybridEnrollmentsAsync(int? gradeId, int? academicYear, HybridEnrollmentState? status, int page, int pageSize, CancellationToken ct = default);
        Task<HybridEnrollmentAdminDto> ResolveAdminReviewAsync(int adminUserId, ResolveHybridEnrollmentRequest request, CancellationToken ct = default);

        // ── Admin ────────────────────────────────────────────────────────────
        Task<SubscriptionDto> AdminActivateAsync(int adminId, AdminActivateRequest request, CancellationToken ct = default);
        Task AdminCancelAsync(int adminId, int subscriptionId, string reason, CancellationToken ct = default);
        Task<PagedResult<SubscriptionDto>> GetAllSubscriptionsAsync(int pageNumber, int pageSize, SubscriptionStatus? status, CancellationToken ct = default);

        // ── User ─────────────────────────────────────────────────────────────
        Task<SubscriptionDto?> GetActiveSubscriptionAsync(int userId, CancellationToken ct = default);
        Task<IEnumerable<SubscriptionDto>> GetSubscriptionHistoryAsync(int userId, CancellationToken ct = default);
        Task<string?> ChangeSubscriptionAsync(int parentId, int childId, int newPlanId, CancellationToken ct = default);

        // ── Plans ────────────────────────────────────────────────────────────
        Task<IEnumerable<PlanDto>> GetAllPlansAsync(CancellationToken ct = default);
        Task<PlanDto> CreatePlanAsync(CreatePlanRequest request, CancellationToken ct = default);
        Task<PlanDto> UpdatePlanAsync(int planId, UpdatePlanRequest request, CancellationToken ct = default);
        Task DeletePlanAsync(int planId, CancellationToken ct = default);

        // ── Parent-Student Linking ───────────────────────────────────────────
        Task<ParentStudentLinkDto> LinkParentToStudentAsync(int parentUserId, string studentLinkageCode, CancellationToken ct = default);
        Task<IEnumerable<LinkedStudentDto>> GetLinkedStudentsAsync(int parentUserId, CancellationToken ct = default);

        // ── Student Linkage Code ─────────────────────────────────────────────
        Task<string?> GetStudentLinkageCodeAsync(int userId, CancellationToken ct = default);
    }
}
