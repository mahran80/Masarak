# ENR-01R Implementation Plan v1.0

## ANTIGRAVITY BRIEF

Implement ENR-01R only on the accepted PLAT-01 and ENR schema base supplied by Plan C. Developer A is the writer. Seal the pre-edit hashes for the paths below and attach the matching grants.

1. Implement transaction-owned `Masarak:AcademicPlacement` in `AcademicPlacementLock`. Clear tracking inside each execution-strategy attempt, open a new transaction, acquire a bounded lock and reload. For a non-SQL fixture verify `SemaphoreSlim` acquisition and release only an acquired permit. Map timed contention to `503 PLACEMENT_BUSY`. Use SQL counts and projected `AsNoTracking()` reads for selection and occupancy, with no per-subject `AnyAsync` loop or tracked read graph under the lock.
2. Reserve with frozen correlated checkout fields and a stable idempotency key, create at Stripe outside the lock, then bind under a fresh lock. The Phase 1B create-failure cleanup in `HybridEnrollmentService` also uses `AcademicPlacementLock` and reloads current state. Keep ambiguous, payable holds. Release only on affirmative terminal unpaid evidence. Use one fresh DI scope and lock transaction per due item in `HybridEnrollmentReconciliationWorker`, scan at most 50 due IDs per batch, and keep provider calls outside the lock. Recheck binding and status before writing. Add `TryAddSingleton(TimeProvider.System)` once.
3. Validate signed events and matching session, request, class, student, plan, payer, recurring subscription/customer and invoice/payment evidence as applicable. Reject missing proof, route a correlated paid amount/currency mismatch to review, preserve `Refunded`, and reconcile full refund and recurring cancellation with the exact payment. Keep legacy verification compatibility only where a true hybrid miss and durable legacy proof permit it.
4. Preserve exact verification aliases and middleware exemptions. Require caller identity on every reachable verification overload and enforce beneficiary or original purchaser plus current link on replays. Preserve safe `SecuredControllers.cs:171` handling. Maintain ENR-02's typed queue, pagination and `LegacyUnassigned` contract. Revalidate any admin action under the common lock and reject stale row versions.
5. Keep ENR-R4 explicitly blocked for ENR-02. Record one handoff SHA, current migration, passing case IDs and outstanding provider/connected work. Use the sibling test plan, collect actual native exits and stop after two bounded repair attempts.

### Allowed Files:

- `Masarak.API/Controllers/AcademicAdminController.cs`
- `Masarak.API/Controllers/AdminUsersController.cs`
- `Masarak.API/Controllers/SecuredControllers.cs`
- `Masarak.API/Controllers/SubscriptionController.cs`
- `Masarak.API/Extensions/ServiceCollectionExtensions.cs`
- `Masarak.API/Extensions/SubscriptionAccessMiddleware.cs`
- `Masarak.API/Program.cs`
- `Masarak.Application/Interfaces/IStripeService.cs`
- `Masarak.Infrastructure/Services/AcademicService.cs`
- `Masarak.Infrastructure/Services/AcademicPlacementLock.cs`
- `Masarak.Infrastructure/Services/HybridEnrollmentReconciliationWorker.cs`
- `Masarak.Infrastructure/Services/HybridEnrollmentService.cs`
- `Masarak.Infrastructure/Services/StripeService.cs`
- `Masarak.Infrastructure/Services/SubscriptionService.cs`
- `Masarak.Tests.HybridEnrollment/HybridEnrollmentFixture.cs`
- `Masarak.Tests.HybridEnrollment/HybridEnrollmentTests.cs`

Run from the candidate root after SQL attestation. Require each exit 0 and catalog case reconciliation.

### Gate Commands:

- `git diff --check`
- `dotnet build Masarak.slnx --configuration Release`
- `dotnet test Masarak.Tests.HybridEnrollment/Masarak.Tests.HybridEnrollment.csproj --configuration Release --no-build --logger trx`
- `dotnet test Masarak.Tests/Masarak.Tests.csproj --configuration Release --no-build --logger trx`
- `dotnet ef migrations has-pending-model-changes --project Masarak.Infrastructure/Masarak.Infrastructure.csproj --startup-project Masarak.API/Masarak.API.csproj --context Context --configuration Release --no-build`
