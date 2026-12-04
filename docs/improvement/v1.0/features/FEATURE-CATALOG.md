# COLLAB-01 feature catalog v1.0

## Executable packages

Executable means the package defines a file scope, gates and evidence. Approval, implementation and release are separate tracker states.

| Task | Accountable owner | Deliverable and dependency | Package |
|---|---|---|---|
| `PLAT-01` | Plan C custodian | Reconcile reviewed SEC overlay and candidate, protect registration/dev/errors/uploads and restore faithful Angular test wiring. Resolve publication blockers before promotion. | [Feature spec](PLAT-01-SECURITY-RECONCILIATION/FEATURE-SPEC-v1.0.md) |
| `ENR-01R` | Developer A | Payment, seats, holds, review, settlement and refund integrity on approved baseline. Seal `20261121000000_AddHybridEnrollment` and pass parity and provider gates. | [Feature spec](../developer-a/ENR-01R-PAYMENT-SEATS/FEATURE-SPEC-v1.0.md) |
| `ENR-02` | Developer A | Live/session/attendance target filtering, room generation and linked UI contracts, after commercial and SEC checkpoints. | [Feature spec](../developer-a/ENR-02-LIVE-PERSUBJECT/FEATURE-SPEC-v1.0.md) |
| `EXM-01A` | Eng. Ahmed Mehran | Exam target security, authoring, time and write serialization after ENR acceptance. Adds only the revision column. | [Feature spec](../developer-b/EXM-01A-SECURITY-TIMING-CONCURRENCY/FEATURE-SPEC-v1.0.md) |
| `EXM-01B` | Eng. Ahmed Mehran | Finalization, release, projections, functional Angular and connected acceptance after A. Release together with A after applicable holds close, including `EXM-GRD-ENTRY` for grading. | [Feature spec](../developer-b/EXM-01B-GRADING-RELEASE-UI/FEATURE-SPEC-v1.0.md) |
| `STU-01` | Eng. Ahmed Mehran | Functional PerSubject dashboard after accepted ENR target contract. Serialize student service edits with EXM. | [Feature spec](../developer-b/STU-01-PERSUBJECT-DASHBOARD/FEATURE-SPEC-v1.0.md) |

## Release follow-ups

| Task | Accountable owner | Deliverable and dependency | Disposition |
|---|---|---|---|
| `EXM-GRD-ENTRY` | Eng. Ahmed Mehran | P1 follow-up after accepted EXM-01B handoff. Select the intended attempt in the Teacher Grading Dashboard and pass its `studentExamId` to `ExamGrader` in place of `examId`. | `BLOCKED` pending accepted handoff and separate scope approval. The connected grading-list-to-attempt gate must pass on the production candidate to close the open grading release hold. [Closure criteria](../12_DECISIONS_AND_RELEASE_BLOCKERS.md#grading-production-release-hold) |

### Shared-file and migration gates

| Exact surface | Lease and release condition |
|---|---|
| `Masarak.Infrastructure/Persistence/Context.cs` and `Masarak.Infrastructure/Persistence/Migrations/ContextModelSnapshot.cs` | C-001 then C-002. Accept, hash and hand over ENR first. Verify only `student_answers.Revision bigint NOT NULL DEFAULT 0` in `20261203000000_AddExamAnswerRevision` on top of accepted `20261121000000_AddHybridEnrollment`. C-003 stays separate. |
| `Masarak.API/Controllers/SecuredControllers.cs` | Close `C-008-ENR01R` action-level ENR work before the `C-011-EXMB` parent grade slice. Verify linked-child identity, release filtering and September boundary. |
| `Masarak.API/Extensions/ServiceCollectionExtensions.cs` | Use `C-005-ENR01R` on the approved candidate for ENR-01R’s clock registration after the PLAT predecessor. EXM inherits the registration. Preserve approved startup and DI composition. |
| `Masarak.slnx` | Serialize task-specific registrations under `C-004-PLAT`, `C-004-ENR`, `C-004-EXMA` and `C-004-INT`. Require one entry per approved project and direct nonzero test discovery. |
| `MasarkFront/MasarkFront-main/src/app/core/interceptors/error.interceptor.ts` | Use `C-014-STU` after the ENR checkpoint for STU’s dashboard-only flag. Preserve the global behavior elsewhere. |
| `MasarkFront/MasarkFront-main/src/app/features/student/services/student.service.ts` | Serial B/STU handoff at an accepted digest, with separate method-level scope. |

Pending EXM decisions are early close, pre-release visibility, history/delete/retakes, blank manual answers, FileUpload and event delivery. The time-provider substitution has its own architecture approval. [Decisions](../12_DECISIONS_AND_RELEASE_BLOCKERS.md), [Shared leases](../integration/shared-file-leases.csv), [Migration plan](../integration/MIGRATION-SEQUENCING-PLAN.md)

## Discovery Backlogs

Each item starts with source and contract verification, a proposed owner, exact allowlist, negative fixtures and an approval decision. The entries below grant no write scope.

| ID | Discovery subject | Source anchors | Required discovery exit |
|---|---|---|---|
| `DISC-01` | Content Library PerSubject and download IDOR exposure | `Masarak.API/Controllers/ContentController.cs`, `Masarak.Infrastructure/Services/ContentService.cs` and `Masarak.Infrastructure/Services/LocalFileStorageService.cs` | Trace list, detail, download and static URL authorization by target entitlement. Define private legacy disposition and tests for foreign/wrong-subject access before drafting implementation. |
| `DISC-02` | Lessons `AcademicYear` and `PerSubject` | `Masarak.Infrastructure/Services/LessonService.cs` | Trace list/detail and attachments to teaching assignment and canonical class/year/subject. Produce entitlement and legacy-year matrix. |
| `DISC-03` | Teacher Analytics IDOR and hardcoded Teacher Dashboard charts | `Masarak.API/Controllers/TeacherAnalyticsController.cs`, `Masarak.API/Controllers/TeacherDashboardController.cs`, `Masarak.Infrastructure/Services/AI/AiAnalyticsService.cs`, `MasarkFront/MasarkFront-main/src/app/features/teacher/services/teacher-dashboard.service.ts` | Verify assignment ownership before retrieval or provider use. Inventory chart inputs and define reporting period, denominator and released-data fixture before replacing hardcoded values. |
| `DISC-04` | Subscription expiry registration and `GetActiveByUserIdAsync` `EndDate` | `Masarak.Infrastructure/Services/SubscriptionExpiryJob.cs`, `Masarak.API/Extensions/ServiceCollectionExtensions.cs`, `Masarak.Infrastructure/Persistence/Repositories/SubscriptionRepository.cs` | Verify effective hosted registration and all lookup call sites, time/equality behavior, cache implications and impact on accepted ENR targets. |
| `DISC-05` | `AdminUserService` `ParentStudents` versus `ParentStudentLinks` cleanup | `Masarak.Infrastructure/Services/AdminUserService.cs`, `Masarak.Infrastructure/Persistence/Context.cs` | Inventory read and write paths, establish authoritative identity/link records and dependent cleanup order, and define link and account preservation tests. |
| `BRAND-01` | Post-decision visual rollout | [Roadmap](../02_MASTER_PRODUCT_ROADMAP.md), [Decision register](../12_DECISIONS_AND_RELEASE_BLOCKERS.md), [UI audit](../specialist-reports/ui-ux-auditor.md) | Joint approval of tokens, typography and rollout. Freeze functional baselines first and obtain C-016 plus four-role visual and Arabic RTL validation. |

[Discovery inventory](../../../MAS-00-Discovery-v1.0.md), [Master plan](../../../MASTER_PLAN-v1.0.md), [Master test catalog](../tests/MASTER-TEST-CATALOG.md)
