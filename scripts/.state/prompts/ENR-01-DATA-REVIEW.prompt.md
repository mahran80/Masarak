# PROMPT: Consolidated Independent Review of ENR-01 Data & Contracts Slice and Runner Specialist Invocations

You are the Lead Code Reviewer (`masarak-code-reviewer` / Role #8) for Masarak.
Perform an authoritative, independent static review of the approved ENR-01 Data & Contracts slice and runner fix.

## Scope of Review
1. Runner Scripts:
   - `scripts/ai-workflow/run-readonly.ps1`
   - `scripts/ai-workflow/run-implementation.ps1`
   Verify that role resolution, skill path confinement to `.agents/skills`, SHA-256 hash calculation, fail-closed validation, and specialist brief injection work safely without executing arbitrary shell commands or weakening security.

2. Data & Contract Files:
   - `Masarak.Domain/Entities/HybridEnrollmentRequest.cs` (CREATE)
   - `Masarak.Domain/Enums/Phase6Enums.cs` (MODIFY: `NotificationType.HybridEnrollmentReview`, `HybridEnrollmentState`)
   - `Masarak.Infrastructure/Persistence/Context.cs` (MODIFY: `DbSet<HybridEnrollmentRequest>`, table mapping, filtered unique indexes, restrictive delete behaviors)
   - `Masarak.Application/DTOs/SubscriptionDTOs.cs` (MODIFY: `InitiateCheckoutRequest`, `CheckoutResult`, `AdminReviewResult`, `CheckoutOptionsDto`, `HybridEnrollmentAdminDto`, `ResolveHybridEnrollmentRequest`)
   - `Masarak.Application/DTOs/AcademicDTOs.cs` (MODIFY: `ClassDto`, `WeeklyScheduleDto`, `StudentEnrollmentDto`)
   - `MasarkFront/MasarkFront-main/src/app/core/models/subscription.model.ts` (MODIFY: TypeScript mirrors of contracts)

## Acceptance Criteria
- Full compliance with ADR-ENR-01 and ENR-01 Implementation Plan v1.0.
- Strict adherence to 6-file application allowlist + 2 runner script allowlist.
- Zero database data mutations or destructive migration executions.
- Zero security regressions or secret exposures.
- Strict preservation of existing SEC-01 LiveSessionHub changes and pre-existing working-tree edits.
- Return an authoritative verdict: `READY` or `CHANGES_REQUESTED`.
