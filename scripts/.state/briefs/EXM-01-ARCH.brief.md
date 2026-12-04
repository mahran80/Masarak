```text Task EXM-01-ARCH — Masarak assessment lifecycle architecture review.  Operate read-only and return Markdown to the local runner. The allowed write set is empty. Do not edit files, dispatch implementation, run write-producing gates, update schemas, start services, or change Git state.  Inspect only these application sources: - Masarak.Domain/Entities/Exam.cs - Masarak.Domain/Entities/Question.cs - Masarak.Domain/Entities/StudentExam.cs - Masarak.Domain/Entities/StudentAnswer.cs - Masarak.Domain/Services/ExamTimerEnforcer.cs - Masarak.Infrastructure/Services/AssessmentService.cs - Masarak.Infrastructure/Services/ExamAutoExpireJob.cs - Masarak.Infrastructure/Persistence/Context.cs, lines 460–615 inclusive - Masarak.Infrastructure/Messaging/PerformanceRecalculationConsumer.cs - Masarak.API/Controllers/StudentAssessmentController.cs - Masarak.API/Controllers/TeacherAssessmentController.cs - Masarak.API/Controllers/SecuredControllers.cs  Return a read-only verification of the proposed ADR, with file and symbol citations for each observed current behavior. Include a C4 component view, a sequence, Allowed Files, Gate Commands, and a TEST PLAN. Label any dependency or behavior outside the inspected sources as unverified.  Use these target invariants: 1. TimeProvider UTC governs all decisions. Admit starts in [StartTime, EndTime).    Persist StartedAt and the lesser of StartedAt plus duration and EndTime as    ExpiresAt. Equality triggers expiry. Sample time after locking. Use the    server timestamp and persisted deadline to synchronize the client. 2. Exam progresses Draft, Published, Closed. Serialize first start with exam    mutation on the exam row and freeze the definition when any attempt exists.    Early close blocks new starts and preserves existing deadlines. 3. Keep the unique attempt and answer keys as database backstops. Serialize    save, submit, expiry and grading on the attempt row. Require a version and    operation ID for autosave. Recheck state under lock. Submission and expiry    share grading rules and preserve the terminal cause through Graded. 4. Commit grading and a durable event record together. Recover delivery    idempotently from committed data, with verified academic-year and class    attribution. Public grade projections honor release eligibility. 5. Release student answer details only when Graded and the exam end has    arrived or the owner has explicitly released a closed exam with zero    writable attempts. Hold score and feedback fields that would reveal    outcomes before release. Keep parent projections aggregate-only. 6. Enforce teacher ownership and nested resource binding. Check student    ownership plus target class and subject entitlement through ENR-01.    Validate parent linkage and child subject entitlement. Report ENR-01    integration and historical-access policy as implementation dependencies.  Run git ls-files --error-unmatch -- and git status --porcelain=v1 --untracked-files=normal -- with the 12 listed paths as arguments. Require exit code 0 for each and compare the scoped status before and after. Preserve pre-existing edits. Include UTC boundary, SQL race, stale save, grading retry, disclosure, and role/entitlement cases. Return the architecture review and stop. Any implementation requires a new owner-approved brief and an exact file allowlist. ```  **Completion record.** No repository files were modified. Both read-only Git checks exited `0`. Application builds, runtime tests, and Mermaid rendering were not run. The explicit inspection limit excluded discovery documents and the implementation dependencies named above. The decisions for early closure, pre-release score visibility, historical entitlement, and blank manual answers are proposed policies for owner review before implementation. # EXM-01-ARCH â€” Assessment Lifecycle System Architecture

**Deliverable:** Proposed ADR, C4 component view, lifecycle sequence, and verification plan  
**Status:** Read-only architecture review complete. Implementation requires separate approval.

## ADR â€” SQL Server owns assessment transitions

Use a shared UTC clock contract for request-time and background decisions. Serialize lifecycle changes in SQL Server. Treat grading completion, answer release, and performance projection as separate decisions. Keep enrollment and subscription policy with ENR-01 and enforce it at the assessment service boundary.

### Current behavior and gaps

| Boundary | Evidence from the inspected files |
|---|---|
| Timing | `Exam.Create` copies the supplied window. `StudentExam.Begin`, `MarkSubmitted`, and `ExamTimerEnforcer` use local time. Start bypasses the exam window and calculates remaining seconds from local time. Listing and the expiry sweep use UTC. `SubmitExamAsync` has no deadline check. [Exam.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Domain/Entities/Exam.cs:39) Â· [StudentExam.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Domain/Entities/StudentExam.cs:37) Â· [ExamTimerEnforcer.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Domain/Services/ExamTimerEnforcer.cs:14) Â· [AssessmentService.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs:630) Â· [ExamAutoExpireJob.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/ExamAutoExpireJob.cs:47) |
| State and concurrency | The factory creates a `Published` exam despite the entityâ€™s `Draft` default. `Publish` and `Close` lack complete transition guards. Question mutations check `Closed` but do not check for attempts. Start uses a read-then-insert sequence. Save and submit independently read attempt state before writing. EF maps unique attempt and answer keys. [Exam.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Domain/Entities/Exam.cs:28) Â· [AssessmentService.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs:224) Â· [AssessmentService.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs:460) Â· [AssessmentService.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs:640) Â· [Context.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Persistence/Context.cs:533) |
| Grading and disclosure | Startâ€™s question mapper projects prompts and option labels/text. Submit returns the result projection, which exposes `CorrectAns` as soon as the attempt is `Graded`. The result also projects awarded marks and feedback. Submit and the expiry job decide pending manual grading differently. Submit and manual grading publish before their persistence calls, and the inspected expiry path emits no grading event. The performance consumer reads graded rows and supplies a fixed academic year. [Question.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Domain/Entities/Question.cs:21) Â· [StudentAnswer.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Domain/Entities/StudentAnswer.cs:25) Â· [AssessmentService.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs:561) Â· [AssessmentService.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs:702) Â· [AssessmentService.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs:851) Â· [ExamAutoExpireJob.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/ExamAutoExpireJob.cs:76) Â· [PerformanceRecalculationConsumer.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Messaging/PerformanceRecalculationConsumer.cs:15) |
| Authorization | The controllers apply role policies. Teacher exam operations generally check teaching-assignment ownership. Question update/delete actions accept `examId` but forward only `questionId`. Student discovery filters by active class, while direct start has no visible class or subject entitlement check in the service. Save, submit, and result check attempt ownership. Parent grades check linkage and a broad active subscription, then return subject aggregates. Repository queries, middleware, and the client were outside the inspection scope. [TeacherAssessmentController.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.API/Controllers/TeacherAssessmentController.cs:125) Â· [StudentAssessmentController.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.API/Controllers/StudentAssessmentController.cs:11) Â· [AssessmentService.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs:80) Â· [AssessmentService.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs:630) Â· [AssessmentService.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs:797) Â· [SecuredControllers.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.API/Controllers/SecuredControllers.cs:103) |

### 1. Authoritative UTC contract

- Use `TimeProvider.GetUtcNow()` in assessment orchestration and the expiry job. Pass explicit UTC instants into `Exam`, `StudentExam`, and `ExamTimerEnforcer`. Normalize offset-bearing API input to UTC, reject ambiguous offset-free window input, and ensure persistence round-trips UTC semantics. Validate `StartTime < EndTime` and `DurationMins > 0`. Existing timestamps require a data audit before conversion because the inspected paths use both local and UTC values.
- An eligible student may start only when the exam is `Published` and `StartTime <= now < EndTime`. Persist `StartedAt = now` and `ExpiresAt = min(StartedAt + DurationMins, EndTime)` once. Resume returns the same attempt and deadline. Save and voluntary submit require `InProgress` and `now < ExpiresAt`. At equality, expiry is due. Use a fresh clock sample after obtaining the relevant lock and before deciding the transition.
- The sweep discovers candidates with `ExpiresAt <= now`. It rechecks each candidate inside the same finalization boundary used by submit. Automatic closure is due at `EndTime <= now`. Persist `SubmittedAt = ExpiresAt` for expiry and the accepted server instant for voluntary submission. Sweep delay affects when status becomes visible. Request-time enforcement takes effect at the deadline.
- Return `serverNowUtc` and `expiresAtUtc` on start/resume in a separately approved API contract. The client anchors the countdown to the server response, advances it using monotonic elapsed time, and resyncs after reconnect, tab resume, or server rejection. The client displays zero at the deadline and reconciles against server state. This brief defines the client contract without prescribing client files.

### 2. State machine and concurrency

| Aggregate | Allowed transitions and invariants |
|---|---|
| `Exam` | `Draft â†’ Published â†’ Closed`. Create in `Draft`. Publish requires a valid window and at least one valid question. An already-applied publish or close may return idempotent success. Reject `Draft â†’ Closed` and `Closed â†’ Published`. Once any attempt exists, freeze the window, duration, teaching-assignment association, questions, options, answer keys, marks, and question order. This includes bank imports. |
| `StudentExam` | `InProgress â†’ Submitted â†’ Graded` or `InProgress â†’ AutoExpired â†’ Graded`. Persist the terminal cause separately if `Graded` replaces the visible status. Save is permitted only in `InProgress`. Manual review and grading begin after submission or expiry. Grade once when review is complete. Fully automatic grading may complete in the same transaction as submission or expiry. |

- **Start versus exam mutation.** In one SQL transaction, take a transaction-scoped update lock on the exam row. Publish, close, and exam-definition mutations use the same lock before reloading state and checking for attempts. Under that lock, start validates the target and finds or inserts the attempt. Keep `UX_student_exams_Exam_Student` as the database backstop. On a duplicate-key race, roll back, reload the winning attempt, and reapply authorization, state, and timing checks. Verify the index on the test database as well as in the EF model. [Context.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Persistence/Context.cs:533)
- **Save versus finalization.** Save, submit, expiry, and manual grading serialize on the attempt row and reload state after acquiring the lock. When both locks are required, acquire exam before attempt. Validate that each question belongs to the attemptâ€™s exam. The winning finalizer grades exactly the answers committed before it acquired the attempt lock. The unique answer key enforces one row per question. Stage uploads outside the lock, attach the reference only on a successful save, and clean up abandoned staged files. [Context.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Persistence/Context.cs:561)
- **Out-of-order autosave.** Require an expected server-issued answer-set version and an operation ID. Increment the version atomically with each accepted mutation. An exact retry returns its recorded acknowledgment. A stale version or reused operation ID with different content returns a conflict and leaves persisted answers unchanged. An authorized client reloads the canonical state and retries only the latest intended edit.
- **Early close policy.** Teacher close blocks new starts. Existing eligible attempts retain their original deadline and may resume, save, or submit within it. Explicit early answer release requires a closed exam and zero attempts still eligible to write.
- **One finalization path.** Voluntary submit and expiry share answer validation, scoring, and manual-review rules. Unanswered questions contribute zero. An answered manual item remains pending until reviewed. Manual marks must be between zero and the question maximum, inclusive. The transition to `Graded` and its durable `ExamFullyGradedEvent` publication record commit together. Delivery can retry, and the consumer recomputes from committed rows idempotently. Resolve the academic year from the assessmentâ€™s academic context and verify class and year partitioning before rollout.

### 3. Answer confidentiality and result publication

- `Graded` records completion. Student-facing answer review requires ownership, authorization, `Graded`, and either `now >= Exam.EndTime` or an explicit, persisted release by the owning teacher. Record the releasing actor and UTC time. Serialize early release with exam close/start and verify that any in-progress attempts have reached their immutable deadlines.
- Before release, return permitted status and timing information plus the studentâ€™s own saved answers where relevant. Suppress correct answers, option correctness, awarded marks, feedback, and scores that would reveal a graded outcome. Apply the same gate to the response from submit, the result endpoint, the student grade list, and exam contributions to student and parent performance. At the exact end time, eligible results become visible even if the sweep or projection consumer is delayed.
- The performance consumer can calculate internal grades after commit. Public exam aggregates must use release-eligible attempts at read time or a publication-aware projection with equivalent timing guarantees. The existing all-graded aggregate cannot by itself authorize a public read. Parent grades remain subject summaries. Answer content and attempt-level review stay within the appropriate student and teacher projections.

### 4. Enforced authorization and ENR-01 dependency

| Actor | Required service boundary |
|---|---|
| Teacher | Require `TeacherOnly` and `Exam â†’ TeachingAssignment â†’ Teacher.UserId` ownership for exam management, question mutations, grading, and release. Bind nested `examId` and `questionId` to the same resource. Resolve an attempt or answer through its actual exam before authorizing access. Verify question-bank imports against the authorized subject scope as well as destination exam ownership. |
| Student | Require `StudentOnly` and resolve `userid` to `StudentId`. Resolve the target examâ€™s class and subject from its teaching assignment. Discovery and direct start use the same ENR-01 entitlement decision. Resume, save, submit, and result additionally require attempt ownership. Apply the entitlement per exam when projecting grades. The proposed default rechecks current entitlement on historical reads. Any history exemption needs an explicit policy decision. |
| Parent | Require `ParentOnly`, resolve `childId` using the linkage contractâ€™s identifier type, and validate the link before reading grades. Apply the childâ€™s applicable ENR-01 subject entitlements when projecting aggregates. Test with different `StudentId` and `UserId` values. |
| ENR-01 | Own active class membership and `Class` versus `PerSubject` subscription semantics. EXM-01 passes the authenticated student and the server-resolved target class and subject, and requires an affirmative entitlement decision. Missing or indeterminate decisions deny protected access. An already accepted attempt can still be finalized by the system at expiry. The inspected code establishes this dependency through the existing `ISubscriptionAccessService` reference. The exact target-aware method and entitlement semantics require verification in an approved implementation scope. [AssessmentService.cs](/D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs:23) |

**Trade-offs.** The exam row lock serializes starts for the same exam. It gives first start and definition mutation a common ordering point with the existing SQL model. The attempt lock keeps autosaves for different students independent. An optimistic-only design would require conditional writes for each transition and a separate guard for the first-attempt versus definition-mutation race. A distributed lock would add coordination and recovery work while SQL uniqueness and write checks would still be required. Measure start contention in the eventual SQL validation lane before considering a narrower lock.

## C4 component view

The diagram shows the proposed assessment boundaries. ENR-01 and the client appear as external dependencies of the reviewed assessment components.

```mermaid
flowchart LR
    Student["Student client"]
    Teacher["Teacher client"]
    Parent["Parent client"]
    ENR["ENR-01: enrollment and subscription policy"]
    SQL[("SQL Server: exams, attempts, answers, performance")]

    subgraph Backend["Masarak backend"]
        SC["StudentAssessmentController"]
        TC["TeacherAssessmentController"]
        PC["ParentController in SecuredControllers"]
        AS["AssessmentService: authorization, lifecycle, projection"]
        Timer["ExamTimerEnforcer: UTC deadline rule"]
        Job["ExamAutoExpireJob: close and expiry candidates"]
        Consumer["ExamGradedConsumer: performance projection"]
    end

    Student --> SC
    Teacher --> TC
    Parent --> PC
    SC --> AS
    TC --> AS
    PC --> AS
    AS --> ENR
    AS --> Timer
    AS --> SQL
    Job --> AS
    AS -->|"Committed grading event via durable delivery"| Consumer
    Consumer --> SQL
```

## Lifecycle sequence

```mermaid
sequenceDiagram
    actor Student
    participant API as StudentAssessmentController
    participant Service as AssessmentService
    participant ENR as ENR-01
    participant DB as SQL Server
    participant Job as ExamAutoExpireJob
    participant Consumer as ExamGradedConsumer

    Student->>API: Start or resume
    API->>Service: Authenticated user and exam ID
    Service->>ENR: Check student, target class and subject
    Service->>DB: Lock exam, recheck window and state, find or create attempt
    DB-->>Student: Via API, server UTC, persisted expiry and answer version

    Student->>API: Save with expected version and operation ID
    API->>Service: Authorized save
    Service->>DB: Lock attempt, check state, UTC and version, commit answer

    alt Voluntary submit wins before deadline
        Student->>API: Submit
        API->>Service: Authorized finalization request
    else Expiry is due
        Job->>Service: Finalize due attempt
    end

    Service->>DB: Lock attempt, recheck eligibility and freeze committed answers
    Note over Service,DB: Automatic scoring and any later manual completion use the same grading invariants
    Service->>DB: Commit Graded and durable event record when grading completes
    DB-->>Consumer: Committed event via durable delivery
    Consumer->>DB: Recompute internal performance
    Student->>API: Read result
    API->>Service: Check ownership, entitlement and release
    Service-->>Student: Via API, status or released result
```

### Allowed Files:

**None.** `EXM-01-ARCH` is a read-only review. The Markdown response is the deliverable. A future implementation plan must name its exact files after owner-approved discovery of the API contracts, dependency registration, persistence and migrations, ENR-01 integration, and test harness.

### Gate Commands:

Run from the repository root in PowerShell. Each command must exit with code `0`. Capture and compare the status output before and after the read-only runner. The current baseline already contains edits to `Context.cs` and `SecuredControllers.cs`.

```powershell
$assessmentFiles = @(
    'Masarak.Domain/Entities/Exam.cs'
    'Masarak.Domain/Entities/Question.cs'
    'Masarak.Domain/Entities/StudentExam.cs'
    'Masarak.Domain/Entities/StudentAnswer.cs'
    'Masarak.Domain/Services/ExamTimerEnforcer.cs'
    'Masarak.Infrastructure/Services/AssessmentService.cs'
    'Masarak.Infrastructure/Services/ExamAutoExpireJob.cs'
    'Masarak.Infrastructure/Persistence/Context.cs'
    'Masarak.Infrastructure/Messaging/PerformanceRecalculationConsumer.cs'
    'Masarak.API/Controllers/StudentAssessmentController.cs'
    'Masarak.API/Controllers/TeacherAssessmentController.cs'
    'Masarak.API/Controllers/SecuredControllers.cs'
)
git ls-files --error-unmatch -- $assessmentFiles
git status --porcelain=v1 --untracked-files=normal -- $assessmentFiles
```

For a separately approved implementation, the proposed minimum executable gates are below. The implementation plan must wire the lifecycle suite into the solution and provision an isolated SQL Server fixture. Gate acceptance requires executed `ExamLifecycle` cases and evidence for the matrix below, including the SQL-backed races. A zero-test run is insufficient.

```powershell
dotnet build .\Masarak.slnx
dotnet test .\Masarak.slnx --no-build --filter "FullyQualifiedName~ExamLifecycle"
dotnet test .\Masarak.slnx --no-build
```

## TEST PLAN

**Fixtures.** Use a controllable `TimeProvider`, a non-UTC test host, and an isolated SQL Server database. Use two independent service scopes and connections with barriers to control race ordering. Seed two teachers and two teaching assignments across distinct classes and subjects. Seed students with valid `Class` access, matching and mismatching `PerSubject` access, a wrong class, and expired access. Include linked and unlinked parents and deliberately distinct user and student identifiers. Seed automatic, mixed, and unanswered questions, a 30-minute exam window, and a 20-minute attempt duration. Capture committed events, public JSON, and aggregate rows.

| ID | Test and measurable acceptance |
|---|---|
| EXM-T01 | Exercise start just before `StartTime`, exactly at start, just before end, and at end. The allowed interval is `[StartTime, EndTime)`. Starting five minutes before end yields five minutes. Invalid windows and ambiguous timestamp input are rejected. Equivalent offset-bearing inputs round-trip to the same instant on both host time zones. |
| EXM-T02 | Resume the same attempt twice and run a client-clock skew and reconnect check. The same ID, `StartedAt`, and `ExpiresAt` return each time. Countdown resync converges to the server deadline, and save and voluntary submit at equality fail even with the job paused. |
| EXM-T03 | Exercise create, empty publish, valid publish, repeated publish/close, and reopen. Verify only allowed transitions. Race first start against add, update, delete, and bank import. Each outcome reflects a serial order, and no definition mutation commits after the first attempt. |
| EXM-T04 | Issue 20 concurrent starts from independent scopes for one eligible student and exam. Verify one attempt row, one ID and deadline across successful responses, and zero unhandled duplicate-key failures. A finalized attempt cannot be reopened. |
| EXM-T05 | Force both save/submit orderings and a save/expiry race. A winning save is included in grading. A losing save leaves answer rows, version, and attached file reference unchanged. Verify a foreign-exam question is rejected and an abandoned upload is cleaned up. |
| EXM-T06 | Deliver autosaves out of order, retry an accepted operation, and reuse its ID with changed content. The stale and conflicting requests leave the latest answer and version intact. An exact retry returns the original acknowledgment with no extra write. |
| EXM-T07 | Race submit and two sweep workers at the expiry boundary. Verify one terminal cause, one logical grading completion, and one durable grading event record. A delayed sweep records the deadline as `SubmittedAt`. Early close blocks new starts while an existing attempt retains its deadline. |
| EXM-T08 | Grade equivalent automatic and mixed attempts through submit and expiry, including blank manual items. Verify equal scoring and pending-review outcomes. Race the last two manual grades, reject marks outside the allowed range, and verify final score, legacy score, status, and event agree. |
| EXM-T09 | Inspect start, submit, result, grade list, and both performance projections before release and exactly at `EndTime`. Use a one-question exam to detect score-based disclosure. Verify no restricted fields or grade contributions before release. Verify early release fails while writes remain possible and succeeds for the owning teacher once its conditions hold. |
| EXM-T10 | Exercise discovery, direct start, resume, save, submit, result, and grade filtering across the entitlement fixtures. Verify wrong-role denial and service-level denials for wrong class, mismatched subject, expired or unavailable entitlement, and another studentâ€™s attempt. Verify the denial causes no mutation. |
| EXM-T11 | Exercise teacher ownership, nested exam/question mismatch, grading of another teacherâ€™s answer, and release. Exercise parent linkage and subject eligibility. Denied operations perform no writes or disclosures. The linked parent receives only authorized aggregate fields. |
| EXM-T12 | Stop event delivery after the grade commits, replay the event twice, and force recalculations to overlap. The grade stays committed and the authorized projection converges without duplicate counts or cross-year, cross-class, or unreleased contributions. Test an academic year other than `2026-2027`. |

**Failure recovery.** Roll back SQL failures before retrying with a fresh scope, current state, and fresh time. After an uncertain commit, use the attempt key or autosave operation ID to reconcile the outcome. Isolate expiry failures per attempt and retry on subsequent sweeps. Retry durable event delivery and rebuild stale performance projections from committed, properly scoped rows. Fail closed if release state or entitlement cannot be established. Stop rollout if legacy timestamp provenance is ambiguous or a confidentiality test fails. Reproduce concurrency failures against isolated SQL Server with the failing ordering preserved.

## ANTIGRAVITY BRIEF

```text
Task EXM-01-ARCH â€” Masarak assessment lifecycle architecture review.

Operate read-only and return Markdown to the local runner. The allowed write
set is empty. Do not edit files, dispatch implementation, run write-producing
gates, update schemas, start services, or change Git state.

Inspect only these application sources:
- Masarak.Domain/Entities/Exam.cs
- Masarak.Domain/Entities/Question.cs
- Masarak.Domain/Entities/StudentExam.cs
- Masarak.Domain/Entities/StudentAnswer.cs
- Masarak.Domain/Services/ExamTimerEnforcer.cs
- Masarak.Infrastructure/Services/AssessmentService.cs
- Masarak.Infrastructure/Services/ExamAutoExpireJob.cs
- Masarak.Infrastructure/Persistence/Context.cs, lines 460â€“615 inclusive
- Masarak.Infrastructure/Messaging/PerformanceRecalculationConsumer.cs
- Masarak.API/Controllers/StudentAssessmentController.cs
- Masarak.API/Controllers/TeacherAssessmentController.cs
- Masarak.API/Controllers/SecuredControllers.cs

Return a read-only verification of the proposed ADR, with file and symbol
citations for each observed current behavior. Include a C4 component view,
a sequence, Allowed Files, Gate Commands, and a TEST PLAN. Label any dependency
or behavior outside the inspected sources as unverified.

Use these target invariants:
1. TimeProvider UTC governs all decisions. Admit starts in [StartTime, EndTime).
   Persist StartedAt and the lesser of StartedAt plus duration and EndTime as
   ExpiresAt. Equality triggers expiry. Sample time after locking. Use the
   server timestamp and persisted deadline to synchronize the client.
2. Exam progresses Draft, Published, Closed. Serialize first start with exam
   mutation on the exam row and freeze the definition when any attempt exists.
   Early close blocks new starts and preserves existing deadlines.
3. Keep the unique attempt and answer keys as database backstops. Serialize
   save, submit, expiry and grading on the attempt row. Require a version and
   operation ID for autosave. Recheck state under lock. Submission and expiry
   share grading rules and preserve the terminal cause through Graded.
4. Commit grading and a durable event record together. Recover delivery
   idempotently from committed data, with verified academic-year and class
   attribution. Public grade projections honor release eligibility.
5. Release student answer details only when Graded and the exam end has
   arrived or the owner has explicitly released a closed exam with zero
   writable attempts. Hold score and feedback fields that would reveal
   outcomes before release. Keep parent projections aggregate-only.
6. Enforce teacher ownership and nested resource binding. Check student
   ownership plus target class and subject entitlement through ENR-01.
   Validate parent linkage and child subject entitlement. Report ENR-01
   integration and historical-access policy as implementation dependencies.

Run git ls-files --error-unmatch -- and
git status --porcelain=v1 --untracked-files=normal -- with the 12 listed
paths as arguments. Require exit code 0 for each and compare the scoped
status before and after. Preserve pre-existing edits. Include UTC boundary,
SQL race, stale save, grading retry, disclosure, and role/entitlement cases.
Return the architecture review and stop. Any implementation requires a new
owner-approved brief and an exact file allowlist.
```

**Completion record.** No repository files were modified. Both read-only Git checks exited `0`. Application builds, runtime tests, and Mermaid rendering were not run. The explicit inspection limit excluded discovery documents and the implementation dependencies named above. The decisions for early closure, pre-release score visibility, historical entitlement, and blank manual answers are proposed policies for owner review before implementation.
