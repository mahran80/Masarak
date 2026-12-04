# Developer A — School operations and commercial systems

Developer A owns the commercial and academic delivery in ENR-01R and ENR-02. Plan C owns the shared contracts and database custody. Eng. Ahmed Mehran owns the exam packages and STU-01.

## Sequence and handoffs

`PLAT-01 → ENR-01R → ENR-02 → EXM-01A → EXM-01B → STU-01`

1. Reconcile PLAT-01 on the sealed publication base. Review the SEC overlay hunk by hunk in `StudentAcademicController.cs`, `SessionService.cs` and `LiveSessionHub.cs`. Preserve every approved ENR-01 PerSubject branch and existing entitlement check alongside the SEC room and authorization safeguards. Carry unresolved ENR-R4 coverage as a release block until ENR-02 passes it.
2. Preserve safe Stripe error handling at `SecuredControllers.cs:171` and related parent actions. In ENR-01R, keep beneficiary identity, original purchaser, current link and provider-proof checks on every verification route and replay. Renew the API lease from the full PLAT handoff.
3. ENR-01R delivers the placement lock, payable-hold semantics, verification, settlement, refund and queue contracts. Hand off the accepted ENR migration SHA, snapshot hash and fixture evidence.
4. ENR-02 delivers the shared eligibility query, room barriers and operations UI. Hand `AcademicSubjectEligibility` to Ahmed with passing empty-set and non-live exam cases. Preserve parent and student schedule contracts separately. Close ENR-02's interceptor and QA leases before STU-01.
5. Developer A reviews the exam consumer's entitlement behavior and the student dashboard's subject contract. Parent grade release remains under EXM-01B and the shared contract.

### Allowed Files:

The package tables linked here are the exact write tables. The scope summaries identify the relevant entries; the runner seals the full paths from the selected package before dispatch.

| Package | Exact write table | Shared paths that drive handoff |
|---|---|---|
| ENR-01R | [Implementation allowlist](developer-a/ENR-01R-PAYMENT-SEATS/IMPLEMENTATION-PLAN-v1.0.md#allowed-files), [ownership CSV](developer-a/ENR-01R-PAYMENT-SEATS/FILE-OWNERSHIP.csv) | `AcademicAdminController.cs`, `AdminUsersController.cs`, `SecuredControllers.cs`, `SubscriptionAccessMiddleware.cs`, `Program.cs`, `AcademicPlacementLock.cs`, `HybridEnrollmentReconciliationWorker.cs`, plus the package's commercial service and test rows. |
| ENR-02 | [Implementation allowlist](developer-a/ENR-02-LIVE-PERSUBJECT/IMPLEMENTATION-PLAN-v1.0.md#allowed-files), [ownership CSV](developer-a/ENR-02-LIVE-PERSUBJECT/FILE-OWNERSHIP.csv) | `ParentReportsController.cs`, `Phase6NotificationConsumers.cs`, `SubscriptionRepository.cs`, `SubscriptionAccessService.cs`, `AcademicSubjectEligibility.cs`, the room/attendance paths, parent schedule transport, three checkout-success files, `enr-01.spec.ts` and `mock-api.ts`. |
| Schema | [C-001 migration custody](integration/MIGRATION-SEQUENCING-PLAN.md) | A separate Plan C grant covers model and schema integration. |
| Parent grades and shell | [Shared leases](integration/shared-file-leases.csv) | EXM-01B and the bounded Plan C shell task own the applicable changes. |

### Gate Commands:

Run from the candidate root with the verified SQL fixture. Require exit code `0` per command. Run the package's additional focused browser, provider and migration gates before its stated promotion.

```powershell
git diff --check
dotnet build Masarak.slnx --configuration Release
dotnet test Masarak.Tests.HybridEnrollment/Masarak.Tests.HybridEnrollment.csproj --configuration Release --no-build --logger trx
dotnet test Masarak.Tests/Masarak.Tests.csproj --configuration Release --no-build --logger trx
```

## TEST PLAN

Seed linked and formerly linked parents with distinct user and domain identifiers, a buyer and a second linked non-buyer, one last seat, an unpaid payable hold and full, selective and empty subject sets. Freeze UTC and force SQL ordering with independent connections and barriers. ENR-01R must show one seat winner, one payment and placement, terminal refund and zero unauthorized verification. ENR-02 must show zero unauthorized token, group, attendance and roster effects and preserve the four-role UI journeys defined in the connected plan. Keep failed fixtures isolated, capture redacted evidence and rerun on a fresh scoped fixture after a bounded repair. [ENR-01R tests](developer-a/ENR-01R-PAYMENT-SEATS/TEST-PLAN-v1.0.md) · [ENR-02 tests](developer-a/ENR-02-LIVE-PERSUBJECT/TEST-PLAN-v1.0.md)

## ANTIGRAVITY BRIEF

Dispatch one approved Plan A package at a time. Feed agy the exact approved package implementation brief, its test plan, its bounded path manifest, the accepted predecessor SHA and the active task-specific lease rows. ENR-01R owns payment and placement remediation. ENR-02 owns the follow-up entitlement and UI package. Verify SEC preservation, the parent identity seam and protected file boundaries at each handoff. Compare the pre- and post-run SHA-256 manifests and report every executed test ID, native exit code and outstanding release dependency. Stop on an unsealed input or an out-of-scope requirement. Keep the original worktrees intact.
