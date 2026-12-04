**Task ENR-01-SYS. Perform a read-only verification of the Codex-authored ADR-ENR-01.** Use the local runner's read-only QA lane in `scripts/ai-workflow/run-readonly.ps1`. The `system-design-architect` role is routed to Codex. The write allowlist for this task is empty. Return findings in the runner response. Feature implementation requires its own human-approved task, brief, and file allowlist.  Read `docs/improvement/ENR-01-IMPLEMENTATION-PLAN-v1.0.md`, `docs/improvement/ENR-01-IMPLEMENTATION-TEST-PLAN-v1.0.md`, and `docs/improvement/PERMANENT_AGENT_RULES-v1.0.md`. Verify the decisions against `Masarak.Domain/Entities/Class.cs`, `StudentClass.cs`, `StudentClassSubject.cs`, `Subscription.cs`, and `Payment.cs` in the same entities directory, `Masarak.Infrastructure/Persistence/Context.cs`, `Masarak.Infrastructure/Persistence/Repositories/ClassRepository.cs`, `Masarak.Infrastructure/Services/AcademicService.cs`, `SubscriptionService.cs` and `StripeService.cs` in the same services directory, and `Masarak.API/Controllers/AcademicAdminController.cs`.  Check these acceptance conditions:  1. The chosen mechanism is an exclusive, transaction-owned, database-scoped `sp_getapplock` on `Masarak:AcademicPlacement`, with a five-second acquisition timeout. Compare it with EF Core `rowversion` and an atomic occupancy-counter update. Every participating writer must preserve the invariant that active placements plus capacity-consuming holds never exceed `Class.MaxCapacity`. 2. One `StudentClass` row owns the student-year placement. The composite key on `StudentClassSubject` permits separate Math and Science links to that row in one eligible section. Active compatible reuse consumes no extra seat. Inactive placement is reactivated by reusing the row. 3. Reserve and commit the pending subscription and 30-minute hold before Stripe creation. Create Checkout outside SQL using the request ID as the idempotency key. Persist the session binding before returning the URL. The proposed 32-minute Stripe expiry and two-minute creation window require test-mode validation. Terminal unpaid proof releases the seat. An uncertain result retains it. Signed paid evidence and authorized verification converge on one atomic settlement of `Payment`, `Subscription`, and academic placement. Route verified paid exceptions to `PaidReview`. 4. The Mermaid diagram represents the Angular frontend, API, Stripe, and SQL Server, with `SubscriptionService`, proposed `HybridEnrollmentService`, and `AcademicService` inside the API boundary. Report rendered validation only if it was performed. 5. Run the read-only Git status, diff, and source-probe gates from the ADR. Compare workspace status with the pre-review baseline. Report any failed or unavailable gate and the evidence needed to close it. Record findings by severity with file paths and line numbers. Return the review with zero repository writes, schema changes, or Git mutations. # ADR-ENR-01 â€” Hybrid Student Enrollment Concurrency and Placement

| Field | Value |
| --- | --- |
| Task | ENR-01-SYS |
| Status | Proposed, pending human approval |
| Date | 2026-11-21 |
| Owner | Masarak System Design Architect (`system-design-architect`) |
| Scope | Seat allocation, student-year placement, and initial Stripe settlement for per-subject enrollment |

## Context

`Class` represents a section within a grade and academic year and carries `MaxCapacity`. `ClassRepository.GetEnrollmentCountAsync` counts active `StudentClass` rows. `AcademicService.EnrollStudentAsync` currently checks that count before saving an enrollment. Concurrent requests for different students can both observe the last available seat. The student-year unique index guards each student's placement identity and leaves aggregate class capacity to the enrollment workflow. [Class](../../Masarak.Domain/Entities/Class.cs) Â· [ClassRepository](../../Masarak.Infrastructure/Persistence/Repositories/ClassRepository.cs#L37) Â· [AcademicService](../../Masarak.Infrastructure/Services/AcademicService.cs#L361)

`SubscriptionService.InitiateCheckoutAsync` currently creates Stripe Checkout before persisting the pending subscription. The webhook and browser verification paths handle activation separately, and the subscription and payment repositories issue separate saves. The hybrid workflow needs a durable reservation before Stripe session creation and one atomic local settlement transaction across billing and placement. SQL Server is already the EF Core provider, with transient retries enabled in API startup. [SubscriptionService](../../Masarak.Infrastructure/Services/SubscriptionService.cs#L36) Â· [SubscriptionRepository](../../Masarak.Infrastructure/Persistence/Repositories/SubscriptionRepository.cs#L94) Â· [PaymentRepository](../../Masarak.Infrastructure/Persistence/Repositories/PaymentRepository.cs#L19) Â· [API startup](../../Masarak.API/Program.cs#L15)

This decision follows the existing ENR-01 implementation plan and its tests. Discovery and the master plan provide the platform and workflow baseline. The current EF mappings and migration snapshot establish the schema evidence for this ADR. [ENR-01 implementation plan](ENR-01-IMPLEMENTATION-PLAN-v1.0.md) Â· [ENR-01 test plan](ENR-01-IMPLEMENTATION-TEST-PLAN-v1.0.md) Â· [MAS-00 discovery](MAS-00-Discovery-v1.0.md) Â· [Master plan](MASTER_PLAN-v1.0.md) Â· [EF migration snapshot](../../Masarak.Infrastructure/Persistence/Migrations/ContextModelSnapshot.cs#L1276)

## Decision

### Serialize placement decisions in SQL Server

Use an exclusive, transaction-owned `sp_getapplock` on the database-scoped resource `Masarak:AcademicPlacement`, with a five-second acquisition timeout. Acquire it inside a short SQL transaction, before authoritative reads. Use the same SQL database, principal scope, connection, and transaction for lock acquisition and the protected writes. Commit or roll back to release the lock. Treat any negative acquisition result as a failed attempt and roll back. Return a retryable failure when the request can be retried. Keep Stripe calls and notification delivery outside the transaction.

| Mechanism | How it protects the last seat | Trade-off |
| --- | --- | --- |
| **SQL Server `sp_getapplock` â€” selected** | Serializes the capacity read and write together with the student-year lookup, eligibility checks, and hold state transitions across API instances. | One database-wide placement lock also serializes unrelated sections. Every participating writer must follow the same protocol. It uses the existing SQL deployment and adds no occupancy counter. |
| **EF Core `rowversion`** | Can detect a conflict if every seat-changing transaction deliberately updates the same versioned `Class` row and retries the complete decision. | The current workflow inserts or updates child rows. A `rowversion` on `Class` alone would miss those races. Touching the class row for every change adds writes, and a hot section produces retries. Use reservation `rowversion` for stale admin edits. |
| **Atomic conditional SQL update** | A guarded update of a materialized occupancy counter can admit the last seat in one statement. The caller checks the affected-row count. | The current occupancy comes from enrollment and hold rows. A counter would require a migration, backfill, consistency checks, and updates on every hold, release, placement, and move. Eligibility and student-year identity still require a coordinated transaction. |

The invariant for each `ClassId` is **active `StudentClass` rows + outstanding holds that consume a new seat â‰¤ `Class.MaxCapacity`**. Evaluate it under the lock. A compatible existing active placement already contributes one seat, so its hold adds zero. Settlement credits its own hold as it converts the reservation into an active placement. Derive hold occupancy from committed request state. A deadline passing does not remove the hold from the count.

All writers that can change capacity or invalidate a hold must participate. This includes checkout, settlement, release, manual activation, enroll and unenroll, admin moves, capacity and active-state changes, and changes to student grade or the subject and teaching coverage backing a hold. Reject a reduction below committed occupancy or a change that invalidates an outstanding hold. Route the direct admin unenroll write through the shared boundary. Run seeders and direct SQL maintenance that bypass it outside live placement traffic. [AcademicService class and assignment writes](../../Masarak.Infrastructure/Services/AcademicService.cs#L209) Â· [Direct admin unenroll](../../Masarak.API/Controllers/AcademicAdminController.cs#L224) Â· [Admin student grade write](../../Masarak.API/Controllers/AdminUsersController.cs#L181)

Run each transaction through the configured EF execution strategy with clean tracking on retry. Use stable operation IDs and check committed state after an ambiguous commit. The initial global lock favors correctness across several write paths. Track lock wait, transaction duration, timeouts, overdue holds, and paid reviews before considering a narrower lock strategy. [API startup](../../Masarak.API/Program.cs#L15)

### One placement per student and year, with multiple subjects

`UX_student_classes_Student_Year` is unique on `(StudentId, AcademicYear)` and applies to active and inactive rows. `StudentClassSubject` has a separate composite primary key on `(StudentClassId, SubjectId)`. **Yes, `StudentClassSubject` supports Math and Science without violating the student-year constraint.** A student in Grade G, Year Y and section G-A has one `StudentClass` row and two links, `(StudentClassId, MathId)` and `(StudentClassId, ScienceId)`. The two subjects must be supported by the same section. Assigning Math in G-A and Science in G-B would require a different placement model. [StudentClass](../../Masarak.Domain/Entities/StudentClass.cs) Â· [StudentClassSubject](../../Masarak.Domain/Entities/StudentClassSubject.cs) Â· [Student-year index](../../Masarak.Infrastructure/Persistence/Context.cs#L268) Â· [Subject-link key](../../Masarak.Infrastructure/Persistence/Context.cs#L1020)

- Resolve the beneficiary user to `Student.StudentId` for academic records. `Subscription.UserId` remains the beneficiary's user ID. Store the initiating purchaser separately. Freeze the year at reservation using the current behavior of `AcademicYear.Current()`, which returns the UTC calendar year. [Subscription](../../Masarak.Domain/Entities/Subscription.cs) Â· [AcademicService](../../Masarak.Infrastructure/Services/AcademicService.cs#L375) Â· [AcademicYear](../../Masarak.Domain/ValueObjects/AcademicYear.cs)
- Require an active section in that grade and year with active, same-year teaching coverage for every selected subject. Prefer a compatible active placement even at capacity. Otherwise, rank eligible sections with space by occupancy and then `ClassId`, or revalidate an explicit section choice. Send an incompatible active placement or unavailable selection to review without starting Stripe Checkout. [ENR-01 implementation plan](ENR-01-IMPLEMENTATION-PLAN-v1.0.md)
- Reuse an inactive year row after validating its target and resulting subject set. Append missing subject links idempotently. Preserve an existing `FullClass` placement type. `SubscriptionSubject` records the purchased package, and `StudentClassSubject` records subject membership on the placement. An explicit admin move uses the shared transaction and keeps `StudentClassId`. [AcademicService enrollment](../../Masarak.Infrastructure/Services/AcademicService.cs#L386) Â· [Subscription](../../Masarak.Domain/Entities/Subscription.cs) Â· [ENR-01 implementation plan](ENR-01-IMPLEMENTATION-PLAN-v1.0.md)

### Stripe checkout and settlement lifecycle

`SubscriptionService` remains the billing entry point. The proposed `HybridEnrollmentService` coordinates the durable request and transaction boundaries. It uses a transaction-aware placement operation from `AcademicService`. `StripeService` handles provider calls. The proposed `HybridEnrollmentRequest` records the request ID, student, purchaser, year, class, immutable subject set and gateway terms, hold state, and gateway and settlement references. Enforce one open request per student-year and a unique bound Stripe Session ID on the new request table. The existing `Subscription.StripeSessionId` index is nonunique, so ambiguous legacy matches require reconciliation. [Service registration](../../Masarak.API/Extensions/ServiceCollectionExtensions.cs#L192) Â· [Subscription session index](../../Masarak.Infrastructure/Persistence/Context.cs#L777) Â· [ENR-01 implementation plan](ENR-01-IMPLEMENTATION-PLAN-v1.0.md)

| Phase | Transaction and external work | Committed outcome |
| --- | --- | --- |
| **1. Reserve** | Acquire the SQL lock. Resolve eligibility, the existing year row, and capacity. Persist `CreatingCheckout`, the pending `Subscription` and its `SubscriptionSubject` rows, immutable Checkout inputs, and `HoldUntilUtc = reservedAtUtc + 30 minutes`. Commit before contacting Stripe. | A durable hold and stable request ID exist. An identical initiation reuses the open request. An unfunded review has no payable session or `Payment`. |
| **2. Create and bind** | Outside SQL, create the Stripe session with the request ID as the idempotency key and metadata correlation. Follow the implementation plan's bounded two-minute creation window and proposed Stripe `ExpiresAt = reservedAtUtc + 32 minutes`. Reacquire the lock in a fresh transaction to bind the session and transition to `AwaitingPayment`. Return the checkout URL only after commit. | At most one payable session for the request. A lost response is retried with the same key and inputs inside the creation window. After the window, reconcile the original attempt. Keep the hold while session creation remains uncertain. |
| **3. Verify payment** | Validate the webhook signature on the raw request. Webhook and authorized browser verification converge on the same settlement operation. Establish the bound session identity, completed and paid status, expected amount and currency, and recurring subscription correlation. Resolve Stripe evidence outside the SQL transaction. | An unpaid or inconclusive result grants no placement or active subscription. Browser verification enforces purchaser or beneficiary ownership and the current parent-child link where applicable. |
| **4. Confirm placement** | With the lock in a fresh transaction, reload the request and apply the transition once. Revalidate placement, create or reuse `StudentClass`, add missing `StudentClassSubject` links, record the initial `Payment`, activate `Subscription`, and mark the request `Confirmed`. | Acknowledge successful settlement after commit. Duplicate events, different event IDs for the same session, and browser verification return the original result without a second payment or placement. Transient SQL failure is retryable. Invalidate access caches after commit. |
| **5. Expire or reconcile** | At the application deadline, the reconciler expires an open Stripe session outside the lock and obtains its authoritative outcome. Under a fresh lock, release the hold only on terminal unpaid evidence or definitive proof that no payable session was created. If payment won and the seat is still protected, settle against that hold. | Terminal unpaid closes the request and cancels the pending subscription. Uncertain outcomes retain the hold. Verified payment that cannot be fulfilled enters `PaidReview` with payment evidence and no new entitlement. Resolve through authorized placement or verified recurring cancellation and refund. |

The **30 minutes** define the customer checkout window and the point at which expiry reconciliation begins. A 30-minute deadline can pass while a seat remains held, especially if Stripe is unavailable or a payment is racing expiry. The 32-minute provider expiry is a proposed buffer from the ENR-01 plan. Validate it with the pinned Stripe SDK and test-mode service, including creation near the edge of the creation window. Signature validation, session correlation, and durable state transitions apply equally when the webhook arrives before the browser returns. [StripeService](../../Masarak.Infrastructure/Services/StripeService.cs#L26) Â· [Webhook entry point](../../Masarak.API/Controllers/SubscriptionController.cs#L58) Â· [Payment](../../Masarak.Domain/Entities/Payment.cs) Â· [ENR-01 implementation plan](ENR-01-IMPLEMENTATION-PLAN-v1.0.md)

## C4 container and component view

The Angular frontend, ASP.NET Core API, and SQL Server are Masarak containers. The API boundary shows the components that coordinate checkout and placement.

```mermaid
flowchart LR
    Frontend["Masarak frontend<br/>Container Â· Angular"]
    Stripe["Stripe Checkout and webhooks<br/>External system"]
    Sql["Masarak database<br/>Container Â· SQL Server"]

    subgraph API["Masarak API Â· Container Â· ASP.NET Core"]
        Subscription["SubscriptionService<br/>Component Â· billing entry point"]
        Hybrid["HybridEnrollmentService<br/>Proposed component Â· reservation and settlement"]
        Academic["AcademicService<br/>Component Â· placement rules and persistence"]
        Gateway["StripeService<br/>Component Â· Stripe integration"]
        Reconciler["Checkout reconciler<br/>Proposed component Â· expiry and recovery"]
    end

    Frontend -->|"Initiate checkout or verify status over HTTPS"| Subscription
    Frontend -->|"Open hosted checkout"| Stripe
    Stripe -->|"Send signed webhook to the API"| Subscription
    Subscription -->|"Delegate hybrid checkout and settlement"| Hybrid
    Reconciler -->|"Reconcile overdue holds and interrupted checkout"| Hybrid
    Hybrid -->|"Create, retrieve, or expire Checkout outside the SQL lock"| Gateway
    Gateway -->|"Call Stripe over HTTPS"| Stripe
    Hybrid -->|"Apply placement in the shared transaction"| Academic
    Hybrid -->|"Acquire transaction lock and persist request, subscription, and payment"| Sql
    Academic -->|"Read Class and persist StudentClass and StudentClassSubject"| Sql
```

## Consequences and failure recovery

| Failure | Expected behavior and recovery |
| --- | --- |
| SQL contention, timeout, or API interruption | Abort an incomplete transaction. A lock ends with the transaction or its connection. Retry with the same operation identity and inspect committed state after an ambiguous commit. Treat an occupied section and a lock timeout as different outcomes. |
| Stripe create response lost or binding fails | Retain the hold. Retry the identical create within the permitted window or correlate and bind the original session during reconciliation. Publish a checkout URL only after binding commits. |
| Stripe outage or delayed webhook | Preserve uncertain holds and surface overdue age. Recover using the reconciler or replay against authoritative Stripe state. Capacity availability may temporarily fall while those holds remain protected. |
| Paid checkout conflicts with placement or terms | Record verified payment evidence and send the case to `PaidReview`. Restore eligibility before fulfillment, or verify cancellation and refund before closing as refunded. Preserve one payment record for the initial charge. |
| Redis or RabbitMQ unavailable | SQL and Stripe remain authoritative for placement and payment. Retry post-commit cache invalidation or delivery independently. Verify current SQL state when a cached denial would hide a committed placement. |
| Existing data violates the capacity invariant or has ambiguous payment references | Report affected sections or requests for reconciliation before release. Preserve existing placements and payment history while resolving the discrepancy. |

### Allowed Files:

None. ENR-01-SYS is a read-only ADR handoff. Any future implementation uses the separately approved ENR-01 file allowlist. [ENR-01 implementation plan](ENR-01-IMPLEMENTATION-PLAN-v1.0.md) Â· [Permanent Agent Rules](PERMANENT_AGENT_RULES-v1.0.md)

### Gate Commands:

Run each command from the repository root in PowerShell. Every gate requires exit code `0`. Capture the status output before and after review and compare it with the existing baseline. The Mermaid gate requires an already available `mmdc` and the diagram body copied to `ADR-ENR-01.mmd` in the OS temporary directory. Its output also stays in that directory.

- `git status --porcelain=v1 --untracked-files=normal`
- `git diff --check`
- `git diff --cached --check`
- `git grep -q -F 'UX_student_classes_Student_Year' -- Masarak.Infrastructure/Persistence/Context.cs`
- `git grep -q -F 'e.HasKey(x => new { x.StudentClassId, x.SubjectId });' -- Masarak.Infrastructure/Persistence/Context.cs`
- `git grep -q -F 'sc.ClassId == classId && sc.IsActive' -- Masarak.Infrastructure/Persistence/Repositories/ClassRepository.cs`
- `mmdc -i "$env:TEMP/ADR-ENR-01.mmd" -o "$env:TEMP/ADR-ENR-01.svg"`

### Verification status

The Git status command, both diff checks, and all three source probes exited `0`. The working tree already contained tracked and untracked changes. No repository files were modified. The Mermaid CLI was unavailable in the inspected environment, so rendering remains pending. Runtime concurrency, SQL migration, and Stripe test-mode validation belong to the later implementation gate and were not run. Antigravity was not dispatched.

## TEST PLAN

### ADR acceptance

- **ADR-01 â€” Evidence.** Confirm the EF model and migration snapshot enforce one student-year row across active and inactive placements, and that the subject join permits two distinct subjects. Confirm all capacity-changing and hold-invalidating writers are accounted for.
- **ADR-02 â€” Transaction review.** Walk through last-seat contention, lost checkout creation response, webhook replay, payment versus expiry, and an ambiguous commit. Each walkthrough must identify the committed state, the retry identity, and the authority required before releasing a seat.
- **ADR-03 â€” Diagram and scope.** Render the diagram and verify the frontend, API, database, and Stripe boundaries. The API view must show `SubscriptionService`, `HybridEnrollmentService`, and `AcademicService`. Compare the before and after workspace baseline. Accept zero task-created, modified, or deleted repository files.

### Implementation fixtures and cases

The following cases specify evidence for the separately approved feature. Use an isolated migrated SQL Server database, separate API scopes and SQL connections, a controllable UTC clock, and a controllable Stripe fake that can record calls and pause at race boundaries. Seed a grade, a year, an active class at `MaxCapacity - 1`, a second eligible class, Math and Science with active teaching coverage, two students, a linked parent, and an unrelated caller. Add compatible active, incompatible active, inactive, and full-class placement variants. Use authorized Stripe test mode to verify real session creation, signed delivery, and expiry behavior.

| ID | Exercise | Pass criteria |
| --- | --- | --- |
| ENR-SYS-01 | Race two checkout requests on the last seat across independent connections. Repeat checkout versus manual enrollment and checkout versus an admin capacity reduction. | Every committed snapshot satisfies the capacity invariant. Exactly one operation acquires the last seat, and the losing operation produces its defined review, conflict, or retryable outcome. An unfunded loser creates no Stripe session. |
| ENR-SYS-02 | Place a student for Math and Science. Replay settlement. Exercise compatible reuse at capacity, inactive reactivation, and an incompatible active placement. | One `StudentClass` per student-year and one link per distinct subject. Reuse preserves `StudentClassId` and an existing `FullClass` type. An incompatible placement enters review with no automatic move. |
| ENR-SYS-03 | Race duplicate initiation for the same beneficiary. Drop the Stripe create response, fail local binding, and restart the worker. Deliver a webhook before binding completes. | One open request and at most one payable session. Retries use identical create inputs and the original key. No URL is returned before binding commits. Early provider evidence is recoverable through durable correlation or retry. |
| ENR-SYS-04 | Send invalid-signature and unpaid events. Race duplicate paid events, different event IDs for the same session, and authorized browser verification. Verify from an unrelated caller. Inject a failure before settlement commit. | Invalid, unpaid, and unauthorized inputs grant no entitlement. The failed transaction leaves no partial settlement. Authoritative replay produces exactly one initial completed payment, one activation, one placement, and the expected links. |
| ENR-SYS-05 | Advance the UTC clock through 30 minutes. Test terminal unpaid, provider outage, payment winning the expiry race, and a mismatched paid result. | An open or uncertain session retains its hold. Terminal unpaid releases it once. Valid payment racing expiry settles against its protected seat. Mismatched or unfulfillable paid checkout enters `PaidReview` without activating the subscription. |
| ENR-SYS-06 | Hold the placement lock on another connection beyond the acquisition timeout. Then retry after release. While a hold is open, attempt a capacity reduction or a change that removes required teaching coverage or the backing placement. | Timeout produces a retryable result and zero partial writes. Retry converges on one outcome. Hold-invalidating operations are rejected and preserve existing state. |
| ENR-SYS-07 | Apply the feature migration to a fresh database and upgrade a seeded database from `20260712013526_AddProfileFields`. Then run a paid checkout with signed webhook replay and an unpaid checkout through expiry in Stripe test mode. | Existing row IDs and academic constraints survive the upgrade. The gateway acceptance run demonstrates one settlement after replay and terminal unpaid Stripe state before seat reuse. [ENR-01 implementation test plan](ENR-01-IMPLEMENTATION-TEST-PLAN-v1.0.md) |

The approved feature pipeline must run the build, SQL-backed backend tests, and frontend gates below with exit code `0`. The backend test project and `enr-01.spec.ts` are planned additions. SQL race tests must execute against SQL Server and report their assertions. A skipped race test or unavailable Stripe test-mode fixture leaves that acceptance check pending. [ENR-01 implementation plan](ENR-01-IMPLEMENTATION-PLAN-v1.0.md)

```powershell
dotnet build Masarak.slnx --configuration Release
dotnet test Masarak.Tests.HybridEnrollment/Masarak.Tests.HybridEnrollment.csproj --configuration Release --logger "console;verbosity=normal"
npm --prefix MasarkFront/MasarkFront-main run test -- --watch=false
npm --prefix MasarkFront/MasarkFront-main run build
```

From `MasarkFront/MasarkFront-main`:

```powershell
npx --no-install playwright test tests/e2e/specs/enr-01.spec.ts --project=chromium --project=chromium-mobile-390
```

For a failed gate, record the command, native exit code, case ID, sanitized correlation ID, and committed row counts. Compare with the baseline before changing the fixture or implementation. Re-run SQL races using independent connections. If payment or capacity remains uncertain, preserve the evidence and reconcile the affected request before resuming acceptance. The approved implementation workflow permits at most two targeted repair attempts within its allowlist. [Permanent Agent Rules](PERMANENT_AGENT_RULES-v1.0.md)

## ANTIGRAVITY BRIEF

**Task ENR-01-SYS. Perform a read-only verification of the Codex-authored ADR-ENR-01.** Use the local runner's read-only QA lane in `scripts/ai-workflow/run-readonly.ps1`. The `system-design-architect` role is routed to Codex. The write allowlist for this task is empty. Return findings in the runner response. Feature implementation requires its own human-approved task, brief, and file allowlist.

Read `docs/improvement/ENR-01-IMPLEMENTATION-PLAN-v1.0.md`, `docs/improvement/ENR-01-IMPLEMENTATION-TEST-PLAN-v1.0.md`, and `docs/improvement/PERMANENT_AGENT_RULES-v1.0.md`. Verify the decisions against `Masarak.Domain/Entities/Class.cs`, `StudentClass.cs`, `StudentClassSubject.cs`, `Subscription.cs`, and `Payment.cs` in the same entities directory, `Masarak.Infrastructure/Persistence/Context.cs`, `Masarak.Infrastructure/Persistence/Repositories/ClassRepository.cs`, `Masarak.Infrastructure/Services/AcademicService.cs`, `SubscriptionService.cs` and `StripeService.cs` in the same services directory, and `Masarak.API/Controllers/AcademicAdminController.cs`.

Check these acceptance conditions:

1. The chosen mechanism is an exclusive, transaction-owned, database-scoped `sp_getapplock` on `Masarak:AcademicPlacement`, with a five-second acquisition timeout. Compare it with EF Core `rowversion` and an atomic occupancy-counter update. Every participating writer must preserve the invariant that active placements plus capacity-consuming holds never exceed `Class.MaxCapacity`.
2. One `StudentClass` row owns the student-year placement. The composite key on `StudentClassSubject` permits separate Math and Science links to that row in one eligible section. Active compatible reuse consumes no extra seat. Inactive placement is reactivated by reusing the row.
3. Reserve and commit the pending subscription and 30-minute hold before Stripe creation. Create Checkout outside SQL using the request ID as the idempotency key. Persist the session binding before returning the URL. The proposed 32-minute Stripe expiry and two-minute creation window require test-mode validation. Terminal unpaid proof releases the seat. An uncertain result retains it. Signed paid evidence and authorized verification converge on one atomic settlement of `Payment`, `Subscription`, and academic placement. Route verified paid exceptions to `PaidReview`.
4. The Mermaid diagram represents the Angular frontend, API, Stripe, and SQL Server, with `SubscriptionService`, proposed `HybridEnrollmentService`, and `AcademicService` inside the API boundary. Report rendered validation only if it was performed.
5. Run the read-only Git status, diff, and source-probe gates from the ADR. Compare workspace status with the pre-review baseline. Report any failed or unavailable gate and the evidence needed to close it. Record findings by severity with file paths and line numbers. Return the review with zero repository writes, schema changes, or Git mutations.
