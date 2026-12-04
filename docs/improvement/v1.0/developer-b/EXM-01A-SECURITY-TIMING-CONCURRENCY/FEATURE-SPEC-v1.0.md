# EXM-01A - Exam security, timing and concurrency

| # | Requirement | Mandatory field | Specification |
|---|---|---|---|
| 01 | `REQ_EXM01A_01` | Task ID | `EXM-01A`, COLLAB-01 Plan B. |
| 02 | `REQ_EXM01A_02` | Feature title | Exam security, timing and concurrency. |
| 03 | `REQ_EXM01A_03` | Version and date | v1.0, 2026-12-03 UTC. |
| 04 | `REQ_EXM01A_04` | Release status | Proposed, pending approval, full PLAT-01 and ENR handoffs, INT-GATE-01 fixture readiness and approval of applicable EXM decisions. All new tests are `PLANNED / NOT EXECUTED`. |
| 05 | `REQ_EXM01A_05` | Accountable owner and plan | Eng. Ahmed Mehran, Plan B, source WP-1. |
| 06 | `REQ_EXM01A_06` | Reviewers and affected owners | Human owner approves. Developer A reviews ENR compatibility, Plan C custodians own shared contracts, and Codex reviews independently. |
| 07 | `REQ_EXM01A_07` | Source requirements | [Diagnostics](../../../../EXM-01-DIAGNOSTICS-v1.0.md), [WP-1 and test matrix](../../../../EXM-01-IMPLEMENTATION-PLAN-v1.0.md), [backend review](../../specialist-reports/backend-developer.md), [performance review](../../specialist-reports/performance-engineer.md). |
| 08 | `REQ_EXM01A_08` | Baseline | Observed `ai/sequential-setup`, HEAD `9133194adcf1c19de1d92ff7fb198cca40228af4`, with local modifications. Require the separately accepted ENR head, candidate SHA and SHA-256 baseline before dispatch. |
| 09 | `REQ_EXM01A_09` | Problem statement | Exam admission, authoring and writes can escape target scope or timing, and stale requests can overwrite newer answers. |
| 10 | `REQ_EXM01A_10` | Current implementation | `AssessmentService`, teacher and student assessment controllers, exam and student-exam repositories, `Exam`, `StudentExam`, `StudentAnswer` and `ExamTimerEnforcer`. |
| 11 | `REQ_EXM01A_11` | Verified root cause | Discovery ignores its window predicate, direct start omits target checks, questions are mutable after admission, and uniqueness alone cannot serialize lifecycle transitions or detect stale writes. |
| 12 | `REQ_EXM01A_12` | Goal and success metric | Zero unauthorized writes, one attempt per exam and student, one answer per question and attempt, and precisely one revision increment per accepted save. |
| 13 | `REQ_EXM01A_13` | Personas and roles | Owning and unrelated Teachers, eligible and ineligible Students, anonymous and wrong-role callers. EXM-01B consumes the Parent grade policy. |
| 14 | `REQ_EXM01A_14` | Preconditions | Accepted ENR contract and migration, ENR-02 eligibility and room closure, PLAT private upload and download handoff, explicit policy approval, INT-GATE-01 fixture readiness, synthetic identities, isolated SQL and granted leases. |
| 15 | `REQ_EXM01A_15` | Primary user journey | Create Draft, reopen owner detail, add valid questions, publish, discover and open as an eligible student, start, save and reconcile against the same attempt. |
| 16 | `REQ_EXM01A_16` | Alternate and negative journeys | Exercise wrong class, year or subject, foreign question or attempt, empty bank selection scope, early close, deadline equality, repeat submit and stale clear. Early close denies new starts while eligible in-flight attempts keep their original expiry. |
| 17 | `REQ_EXM01A_17` | In-scope behavior | Target entitlement, authoring guards, teacher-only key DTO, attempt recovery, UTC clock, SQL ordering, CAS and the temporary exam-upload pause. |
| 18 | `REQ_EXM01A_18` | Out-of-scope behavior | Assignments, enrollment and payment changes, exam deletion, reopening and retakes, private upload architecture, data backfill and visual redesign are separate scopes. |
| 19 | `REQ_EXM01A_19` | Business invariants | New definitions start Draft. The owner may edit and publish a valid definition with one or more questions. Repeat publish and close are idempotent, and any attempt freezes protected definition fields. Preserve single-choice `MCQ`. |
| 20 | `REQ_EXM01A_20` | Authorization and ownership | Bind exam/question and subject/bank pairs, the owning teacher and the owning student attempt. Validate the whole import before cloning. Enforce exact assignment and attempt ownership in discovery, start, resume, save and history. |
| 21 | `REQ_EXM01A_21` | Entitlement and linkage | Resolve User ID to Student ID, then require active target class/year placement and an account-owned, active, in-date subscription on an active plan. Use ENR-02 `AcademicSubjectEligibility` with `requireLiveClass: false`. Require each applicable PerSubject join on the matching placement and subscription. Empty required links deny the target with `403` where the broader existing `402` gate has passed. Preserve eligible broad FullClass, FullCurriculum and legacy Monthly access. |
| 22 | `REQ_EXM01A_22` | API and error contracts | Provide owner `GET /api/teacher/assessment/exams/{examId}`, recovery `GET /api/student/assessment/exams/{examId}/attempt`, idempotent start, canonical decimal-string `expectedRevision` and committed revision, and explicit clear. Retain safe `400`, `401`, existing `402`, `403` and `409` per source plan, plus bounded lock timeout `503`. Before approved release, `SubmitExamAsync`, `GetStudentExamResultAsync` and `GetStudentExamGradesAsync` expose status and timing only and omit keys, scores and feedback. Suppress early user-visible `ExamFullyGradedEvent` exposure. EXM-01B completes Parent and analytics projections and connected verification. |
| 23 | `REQ_EXM01A_23` | UI and navigation | Teacher detail supports the existing editor. EXM-01B integrates client routes, receipts, save recovery and countdown. |
| 24 | `REQ_EXM01A_24` | Accessibility and RTL | EXM-01B owns viewport and keyboard proof for the new API behavior through existing Arabic RTL routes. |
| 25 | `REQ_EXM01A_25` | Data model | Preserve unique `(ExamId, StudentId)` and `(StudentExamId, QuestionId)` identity. Keep revision-bearing clear rows. |
| 26 | `REQ_EXM01A_26` | Migration and persisted data | On accepted `20261121000000_AddHybridEnrollment`, `20261203000000_AddExamAnswerRevision` adds only `student_answers.Revision bigint NOT NULL DEFAULT 0`. Preserve ENR model, IDs and indexes. Assess legacy in-progress timestamps separately. |
| 27 | `REQ_EXM01A_27` | Concurrency and idempotency | The execution strategy wraps the whole transaction. Clear retry state before reacquiring locks. Serialize definition, attempt and answer mutations with bounded SQL lock waits in global exam, attempt and answer order. Use exam `UPDLOCK` for start and definition and attempt `UPDLOCK` for saves and finalization, acquiring exam first if both are needed. Use revision CAS and fresh-scope reconciliation for uncertain commit. |
| 28 | `REQ_EXM01A_28` | Time and timezone | Inject the inherited `TimeProvider`, normalize offset-bearing inputs to UTC, admit in `[StartTime, EndTime)`, cap expiry at `min(StartedAt + Duration, EndTime)` and stop voluntary writes at equality. Pass explicit instants to Domain. |
| 29 | `REQ_EXM01A_29` | Integration contracts | Preserve role policies and subscription middleware. EXM-01B connects the worker, finalizer and event delivery. |
| 30 | `REQ_EXM01A_30` | Security and secrets | Owner-scoped teacher draft detail may contain keys. Student attempt payloads omit keys and correctness and protected denials omit resource data. Reject a non-null exam `IFormFile` before any storage or answer mutation. Reject new FileUpload through AddQuestion, bank add and PublishExam. Preserve PLAT protected legacy downloads and assignment validation. |
| 31 | `REQ_EXM01A_31` | Privacy, retention and logging | Private responses avoid shared caches. Evidence uses synthetic keys and redacted diagnostics. Retained legacy file references use the PLAT protection contract and require an explicit release disposition. |
| 32 | `REQ_EXM01A_32` | Performance and reliability | Prove 20 starts converge without duplicate-key failures. Keep transactions bounded and outside provider I/O. Record SQL waits, retries and query counts. |
| 33 | `REQ_EXM01A_33` | Compatibility | Preserve broad-plan behavior, unique indexes and existing terminal rows under approved policy. Inspect imported PLAT tests and preserve compatible call shapes and intended assertions. Coordinate deployment with EXM-01B because saves gain a required revision. |
| 34 | `REQ_EXM01A_34` | Dependencies and sequence | Accept full PLAT-01, ENR-01R and ENR-02, including ENR schema under `C-001`, then deliver EXM-01A followed by EXM-01B for combined release. Hand off exact API, migration and security evidence. |
| 35 | `REQ_EXM01A_35` | Shared-file leases | `C-002` covers `StudentAnswer.cs`, `Context.cs`, the snapshot and the revision migration pair. `C-004-EXMA` covers the solution and isolated test project. `C-010-EXMA` covers the assessment service contract and controller paths. Inherit ENR-01R's `TryAddSingleton(TimeProvider.System)` and verify it at handoff. `Masarak.API/Extensions/ServiceCollectionExtensions.cs` is read-only for EXM-01A. [Lease register](../../integration/shared-file-leases.csv). |
| 36 | `REQ_EXM01A_36` | Decisions and architecture deviations | All six EXM business choices remain pending. `TimeProvider` replacing roadmap `IDateTimeProvider` is a separate architecture approval. [Decisions](../../12_DECISIONS_AND_RELEASE_BLOCKERS.md). |
| 37 | `REQ_EXM01A_37` | Risks and release blockers | P0 risks include target bypass, premature disclosure and write races. ENR schema drift, unresolved timestamps or legacy file access, and missing EXM-01B or connected release acceptance block release. |
| 38 | `REQ_EXM01A_38` | Acceptance and evidence matrix | Require `T_EXM_01`–`T_EXM_12`, `T_EXM_SQL_01`–`T_EXM_SQL_03`, supplemental `T_EXM_A_CONTRACT_01` and paired EXM-01B proof. [Gate commands](IMPLEMENTATION-PLAN-v1.0.md#gate-commands), [traceability](REQUIREMENT-TEST-TRACEABILITY.csv). |
| 39 | `REQ_EXM01A_39` | Rollout and rollback | Upgrade disposable SQL first, verify the exact delta and recovery point, and deploy API and UI together. If rolled back, keep the additive column and pause affected exam traffic under the approved procedure. |
| 40 | `REQ_EXM01A_40` | Required sign-offs and artifact links | Ahmed, ENR and Plan C custodians, independent Codex and human owner sign one candidate. [Plan](IMPLEMENTATION-PLAN-v1.0.md), [tests](TEST-PLAN-v1.0.md), [checklist](DELIVERY-CHECKLIST-v1.0.md), [ownership](FILE-OWNERSHIP.csv), [traceability](REQUIREMENT-TEST-TRACEABILITY.csv). |

### Allowed Files:

**MODIFY**

- `Masarak.Domain/Entities/Exam.cs`
- `Masarak.Domain/Entities/StudentExam.cs`
- `Masarak.Domain/Entities/StudentAnswer.cs`
- `Masarak.Domain/Services/ExamTimerEnforcer.cs`
- `Masarak.Application/DTOs/AssessmentDTOs.cs`
- `Masarak.Application/Interfaces/IAssessmentService.cs`
- `Masarak.API/Controllers/TeacherAssessmentController.cs`
- `Masarak.API/Controllers/StudentAssessmentController.cs`
- `Masarak.Infrastructure/Services/AssessmentService.cs`
- `Masarak.Infrastructure/Persistence/Repositories/ExamRepository.cs`
- `Masarak.Infrastructure/Persistence/Repositories/StudentExamRepository.cs`
- `Masarak.Infrastructure/Persistence/Context.cs`
- `Masarak.Infrastructure/Persistence/Migrations/ContextModelSnapshot.cs`
- `Masarak.slnx`

**CREATE**

- `Masarak.Infrastructure/Persistence/Migrations/20261203000000_AddExamAnswerRevision.cs`
- `Masarak.Infrastructure/Persistence/Migrations/20261203000000_AddExamAnswerRevision.Designer.cs`
- `Masarak.Tests.ExamLifecycle/Masarak.Tests.ExamLifecycle.csproj`
- `Masarak.Tests.ExamLifecycle/ExamLifecycleFixture.cs`
- `Masarak.Tests.ExamLifecycle/ExamLifecycleTests.cs`
- `Masarak.Tests.ExamLifecycle/ExamLifecycleSqlTests.cs`

**DELETE** None.

### Inherited DI and ownership alignment

EXM-01A inherits `TryAddSingleton(TimeProvider.System)` from ENR-01R. `Masarak.API/Extensions/ServiceCollectionExtensions.cs` is outside the EXM-01A write set. Both `IMPLEMENTATION-PLAN-v1.0.md` and `FILE-OWNERSHIP.csv` reflect this boundary (the historical `C-005` `MODIFY` row was removed in `FIX2` and the task-specific leases were aligned in `FIX3`). [Implementation plan](IMPLEMENTATION-PLAN-v1.0.md), [ownership CSV](FILE-OWNERSHIP.csv), [review finding](../../reviews/COLLAB-01-PLAN-REVIEW-v1.0.md).
