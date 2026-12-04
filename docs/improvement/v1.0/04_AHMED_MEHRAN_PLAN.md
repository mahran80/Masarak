# Eng. Ahmed Mehran · Learning and assessment systems

**Owner:** Eng. Ahmed Mehran, co-founder and author of the original Masarak plans. **State:** Proposed. **Release prerequisites:** reconciled Plan C baseline, accepted ENR target contract, migration `20261121000000_AddHybridEnrollment`, and approved assessment policy choices.

Preserve the inward layer dependencies, current service entrypoints, entity factories and intent-named repositories. The original roadmap’s `IDateTimeProvider` and MediatR layout are design provenance. Obtain explicit approval for the proposed `TimeProvider` substitution. Keep exam admission and authorization server-side and use the teaching assignment as the target. The diagnostic suggestions and the later implementation plan differ on early close: the proposed implementation contract releases at scheduled end only. [Original roadmap](../../../../00_Master_Roadmap.md) · [Diagnostics](../../EXM-01-DIAGNOSTICS-v1.0.md) · [Implementation plan](../../EXM-01-IMPLEMENTATION-PLAN-v1.0.md) · [Test plan](../../EXM-01-IMPLEMENTATION-TEST-PLAN-v1.0.md)

## EXM-01A-SECURITY-TIMING-CONCURRENCY

- Resolve authenticated User ID → Student ID, then exam → teaching assignment → class, subject and year. Require the matching active placement and in-date active subscription plus active plan. Require each applicable PerSubject selection. Check discovery, direct start, resume, save, submit, result and grades. Keep account-level middleware and existing roles.
- Verify owning teacher, nested exam/question and subject/bank pair, and attempt ownership. Validate all requested bank clones before writing. Keep `401` for anonymous, `403` for role/ownership, existing `402` for account-level subscription denial, `400` for invalid input, and `409` for known lifecycle or revision conflicts. Denials disclose no protected material.
- **Core contract from the implementation plan:** “Create `Draft`. Publish only an exam with a valid window, positive duration, at least one valid question, and valid keys for automatically graded questions.” Freeze questions, options, marks, order, keys and timing after any attempt. Same-state publish/close is idempotent, and reopen is outside scope. Add teacher-owned `GET /api/teacher/assessment/exams/{examId}` for draft edit with teacher-only keys. Preserve single-choice `MCQ` and answer-key-free student DTOs.
- **Core contract from the implementation plan:** “Allow new starts only in `[StartTime, EndTime)` and set the immutable deadline to `min(StartedAt + DurationMins, EndTime)`.” Accept offset-bearing inputs, normalize to UTC and pass explicit clock instants into domain transitions. Return `startedAt`, `expiresAt`, `serverNowUtc`, and `secondsRemaining` including zero. Use `GET /api/student/assessment/exams/{examId}/attempt` for resume and canonical reconciliation without start.
- Serialize start and definition operations with a transaction-scoped SQL update lock on the exam row. Serialize save, submit, expiry and manual grade on the attempt row. Acquire exam before attempt if both are needed. Reload state and sample time after locking. Run the whole transaction through the execution strategy. Keep unique exam/student and attempt/question indexes. Re-read committed state in a fresh scope when a duplicate-key or ambiguous commit needs reconciliation.
- **Core contract from the implementation plan:** “Add `student_answers.Revision bigint NOT NULL DEFAULT 0`.” Require `expectedRevision` per save, represent revisions as opaque decimal strings, increment once under the attempt lock and retain the row on clear. After a conflict or lost response, reload canonical state. A byte-for-byte equivalent committed intent can be acknowledged; a divergent stale intent remains visible for explicit resolution. An already committed authorized submit returns the existing receipt/result without another transition.
- Scope the proposed migration to `20261203000000_AddExamAnswerRevision` plus designer and snapshot on the approved ENR base. Resolve legacy in-progress timestamp provenance before cutover. No history table or timestamp backfill belongs in this package.
- Require a coordinated release with EXM-01B. If a standalone merge of 01A leaves premature disclosure or incomplete finalization possible, hold the assessment pathway out of release until 01B passes. Split test ownership by behavior while sharing the approved fixture project.

## EXM-01B-GRADING-RELEASE-UI

- Use one finalizer for submit and expiry. The job reads due IDs, establishes a fresh scope, rechecks deadline/state under lock and grades committed answer rows with their questions loaded. Record the persisted deadline on expiry and the accepted UTC instant on voluntary submit. Close expired Published exams under the exam lock and preserve assignment auto-close. The worker can finalize an admitted attempt after entitlement lapses.
- Score blank answers zero. Only nonblank manual answers require review. Handle invalid legacy key/answer associations with zero or exclusion as specified and a sanitized diagnostic. Restrict reviews to authorized submitted or expired attempts, accept marks within the question’s range, and atomically finalize `TotalAutoScore`, `TotalManualScore`, `FinalScore`, legacy `TotalScore` and `Graded`. Replaying the same grade is idempotent. A changed replay conflicts.
- **Core contract from the implementation plan:** “Release only when the attempt is `Graded` and `now >= Exam.EndTime`.” Share the receipt/result mapper across submit and result. Before release omit keys, rows, marks, correctness and feedback, with nullable scores. Keep the grades list released and entitled. An in-progress result can disclose state but cannot present submission confirmation.
- Publish `ExamFullyGradedEvent` after the committing transition. Derive class/year from `TeachingAssignment`. Serialize projection recalculation by existing student/subject/year key and preserve weighted assignment contributions. Normalize `YYYY-YYYY+1` reads to `YYYY`. Parent grade defaults use September 1 UTC. Grade reads derive released eligible exam inputs independently of the worker and bus. Apply the same release policy to new AI/report inputs. Inventory old cached or persisted content before rollout. Treat durable event delivery as a separate platform decision.
- Keep `/dashboard/teacher/exams` and `/dashboard/teacher/assessment/exams/create`. Reuse saved draft ID on Back/Next, load existing metadata and key/options, and wire `RouterLink` on grading completion. Use the correct attempt identifier in the grading flow. The audit’s grading-dashboard link issue needs separate path approval if its template must change, because the source allowlist below omits it. Teacher edit and student rendering must use the appropriate DTO.
- Render `FillInBlank` through a text input and match `AutoGraded`/`ManuallyGraded` badges. Render question content through the approved safe representation. Serialize dirty saves, contain network errors, support deliberate clear and retain edits queued behind an in-flight request. Store pending scalar edits only in user/exam/attempt/question-scoped session storage. Reconcile on reconnect/reload. Use server deadline plus monotonic elapsed time. Keep `00:00` at expiry, disable writes, reconcile without a late flush. Wait for successful dirty saves before manual submit and prevent repeated clicks.
- Run connected SQL/API/browser cases using the proposed isolated xUnit project and Playwright config. Parent acceptance here is the API and release policy. A owns a subsequent parent-grade UI task.

## Founder decisions to record

| Decision | Proposed baseline and consequence |
|---|---|
| Early teacher close | Block new starts, preserve entitled in-progress attempts through their deadline, release at scheduled end. Forced expiry or early release changes the transition tests |
| Pre-release visibility | Status/timing only. Even a total can reveal the answer on a one-question exam |
| Historical access, deleting and retakes | Recheck current entitlement, keep one attempt, defer deletion and reopen. An archive or exception needs a revised contract |
| Blank manual answers | Zero without a review item. Mandatory teacher review would change the queue and scoring |
| `FileUpload` | Pause new exam file payloads and publishing new FileUpload exams. Existing legacy files require an approved private path and active legacy exams require a cutover decision. Preserve assignment upload behavior |
| Injected time | Approve `TimeProvider.System` and explicit UTC instants in domain transitions as the implementation of Ahmed’s original injectable-clock requirement |

## STU-01-PERSUBJECT-DASHBOARD

Deliver after the ENR target contract lands, with a separate lease for `student.service.ts` when EXM also touches it and for C’s `error.interceptor.ts`. Preserve dashboard route, layouts, subscription API and theme. Resolve subscription status and placement, treat recognized `404` missing placement and flagged `402 SUBSCRIPTION_REQUIRED` as dashboard states, and preserve regular failures/retry behavior. Active unplaced receives an Arabic placement state. Inactive/unplaced receives neutral wording that does not infer `PaidReview` from `/subscriptions/me`. Render all returned PerSubject courses and provided teacher names. Filter performance to authorized subject IDs. Sort future Scheduled plus active Live sessions and show the first three. Correct the five Arabic direction overrides. Use no BRAND-01 tokens or global styling changes. [STU addendum](../../STU-01-PERSUBJECT-DASHBOARD-ADDENDUM-v1.0.md)

## Discovery queue

| Task | Scope and required discovery result |
|---|---|
| Lessons | Trace `LessonService.cs:249–298` list/detail and attached resources to teaching-assignment year and target entitlement. Propose a single scoped predicate with legacy coverage |
| Content library | Trace `ContentService.cs:119–155` listing/download, existing links and `LocalFileStorageService`. Work with C on private files, authorization and pre-existing exposure disposition before delivery |
| Assignments | Trace create/discover/submit/grade, due dates, private files and identity. Preserve assignment weights in exam projection changes and propose a separate scoped authorization task |
| Teacher analytics | Trace `TeacherAnalyticsController.cs:22–46` and the AI service ownership boundary. Require teacher-assignment authorization before any data or provider call |
| Teacher dashboard | Replace hardcoded attendance/performance data only after product owners define reporting periods and denominators. Use fixture-driven values, teacher scope and released grades |

### Allowed Files:

The following exact paths reproduce the **combined** EXM implementation plan inventory. The human approves a per-package subset. Split files shared by 01A and 01B sequentially, with rebaseline and peer review between them. This document authorizes no edits.

**Existing files**

- `Masarak.Domain/Entities/Exam.cs`
- `Masarak.Domain/Entities/StudentExam.cs`
- `Masarak.Domain/Entities/StudentAnswer.cs`
- `Masarak.Domain/Services/ExamTimerEnforcer.cs`
- `Masarak.Application/DTOs/AssessmentDTOs.cs`
- `Masarak.Application/Interfaces/IAssessmentService.cs`
- `Masarak.API/Controllers/TeacherAssessmentController.cs`
- `Masarak.API/Controllers/StudentAssessmentController.cs`
- `Masarak.API/Controllers/SecuredControllers.cs`
- `Masarak.API/Extensions/ServiceCollectionExtensions.cs`
- `Masarak.Infrastructure/Services/AssessmentService.cs`
- `Masarak.Infrastructure/Services/ExamAutoExpireJob.cs`
- `Masarak.Infrastructure/Services/AI/AiAnalyticsService.cs`
- `Masarak.Infrastructure/Persistence/Repositories/ExamRepository.cs`
- `Masarak.Infrastructure/Persistence/Repositories/StudentExamRepository.cs`
- `Masarak.Infrastructure/Persistence/Context.cs`
- `Masarak.Infrastructure/Persistence/Migrations/ContextModelSnapshot.cs`
- `Masarak.Infrastructure/Messaging/PerformanceRecalculationConsumer.cs`
- `Masarak.slnx`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/components/teacher-exams/teacher-exams.html`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/pages/assessment/exam-creator/exam-creator.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/pages/assessment/exam-creator/exam-creator.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/pages/assessment/question-editor/question-editor.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/pages/assessment/exam-grader/exam-grader.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/services/teacher-assessment.service.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/models/student-exam.model.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/services/student.service.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/services/exam-attempt.store.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/components/answer-input/answer-input.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/components/exam-timer/exam-timer.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/pages/exams/exams.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/pages/exams/exams.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/student/pages/exam-result/exam-result.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/pages/exam-result/exam-result.component.html`

**Allowed Additions**

- `Masarak.Infrastructure/Persistence/Migrations/20261203000000_AddExamAnswerRevision.cs`
- `Masarak.Infrastructure/Persistence/Migrations/20261203000000_AddExamAnswerRevision.Designer.cs`
- `Masarak.Tests.ExamLifecycle/Masarak.Tests.ExamLifecycle.csproj`
- `Masarak.Tests.ExamLifecycle/ExamLifecycleFixture.cs`
- `Masarak.Tests.ExamLifecycle/ExamLifecycleTests.cs`
- `Masarak.Tests.ExamLifecycle/ExamLifecycleSqlTests.cs`
- `Masarak.Tests.ExamLifecycle/ExamLifecycleConnectedTests.cs`
- `MasarkFront/MasarkFront-main/src/app/features/student/services/exam-attempt.store.spec.ts`
- `MasarkFront/MasarkFront-main/tests/exam-lifecycle/playwright.config.ts`
- `MasarkFront/MasarkFront-main/tests/exam-lifecycle/exam-lifecycle.spec.ts`

**STU-01 existing files**

- `MasarkFront/MasarkFront-main/src/app/features/student/pages/dashboard/dashboard.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/pages/dashboard/dashboard.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/student/components/dashboard-cards/dashboard-cards.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/components/dashboard-cards/dashboard-cards.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/student/components/course-card/course-card.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/student/components/schedule-card/schedule-card.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/student/services/student.service.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/models/student-class.model.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/models/student-dashboard.model.ts`
- `MasarkFront/MasarkFront-main/src/app/core/interceptors/error.interceptor.ts`
- `MasarkFront/MasarkFront-main/tests/e2e/helpers/mock-api.ts`

**STU-01 additions**

- `MasarkFront/MasarkFront-main/src/app/features/student/services/student.service.spec.ts`
- `MasarkFront/MasarkFront-main/tests/e2e/specs/stu-01-persubject-dashboard.spec.ts`

### Gate Commands:

EXM gates are reproduced from the source plan. Run each from the root and require exit `0`. Provision the approved SQL lane and supply `EXM_TEST_SQL_CONNECTION` through the process environment. The connected xUnit fixture owns the real API/Angular/Chromium processes and propagates failure and missing cases.

- `dotnet build .\Masarak.slnx`
- `dotnet test .\Masarak.slnx --no-build --logger trx`
- `npm --prefix MasarkFront/MasarkFront-main run ng -- build`
- `npm --prefix MasarkFront/MasarkFront-main run ng -- test --watch=false`
- `git diff --check`

Direct suite verification and fixture-invoked connected command:

- `dotnet test Masarak.Tests.ExamLifecycle/Masarak.Tests.ExamLifecycle.csproj --no-build --logger trx`
- `npm --prefix MasarkFront/MasarkFront-main exec -- playwright test --config tests/exam-lifecycle/playwright.config.ts --retries=0`

For STU, run the same Angular build/unit gates and this mocked browser gate from the root after provisioning Chromium:

- `npm --prefix MasarkFront/MasarkFront-main exec -- playwright test --config playwright.config.ts tests/e2e/specs/stu-01-persubject-dashboard.spec.ts tests/e2e/specs/role-access.spec.ts --project=chromium --project=chromium-mobile-390`

## TEST PLAN

All cases below are planned. The source test plan retains the full verbatim fixture and assertion text; this root plan reproduces the IDs and operative acceptance without claiming a separate executed suite. Do not use the historical `12/12` as evidence for these cases.

**Fixtures.** UTC `2027-10-04T08:00:00Z`. `E-AUTO` belongs to Teacher User `501`, Class `101`, Math `11`, year `2027`. Window `08:00Z`–`08:30Z`, duration 20 minutes. `Q1` MCQ `B` is worth 2, `Q2` TrueFalse `True` is worth 1, `Q3` FillInBlank `Cairo` is worth 2. `E-MIX` adds `Q4` essay worth 5 and `Q5` manual short answer worth 2. `E-ONE` has one MCQ. `E-OTHER` uses Teacher `502`, Class `102`, Science `12`. Seed `S1` User `601`/Student `901` with FullClass and FullCurriculum, `S2` User `602`/Student `902` with Math in both subject tables, `S3` with placement Math and purchased Science, `S4` with the reverse, `S5` in another class and `S6` with expired active-status subscription. Add inactive/wrong-year placements and a legacy Monthly student. Parent `701` is linked to User `601`, Parent `702` is unlinked. Seed both years, cross-class records, assignment contributions and a revision-zero legacy answer. Use independent SQL connections, fixed clock, named barriers and `MasarakExm01_<runId>` databases. Connected tests use real JWT and API responses over loopback at 1440/1280/768/767/390 RTL.

| ID | Preconditions and measurable result |
|---|---|
| `T_EXM_01` | Open published `E-AUTO`, anonymous/wrong role, inactive/wrong-year/expired/wrong-class identities, foreign teacher and mixed bank import. Denials have correct statuses and zero writes or protected fields |
| `T_EXM_02` | `S1` attempt and authorized same-class `S2` plus a synthetic out-of-exam question association. Ownership and validation deny mutation and disclosure |
| `T_EXM_03` | Start before, at open, at `08:25Z` and at end. Deadlines `08:20Z`/`08:30Z` on valid starts. Invalid offset-free/window/duration and empty publish fail |
| `T_EXM_04` | Release 20 independent SQL starts simultaneously. Exactly one attempt and deadline, no unhandled duplicate, terminal state preserved |
| `T_EXM_05` | Save all answer types and clear `Q3`; legacy revision zero, one row per question, monotone revisions, canonical reload and zero writes for invalid shapes |
| `T_EXM_06` | Resume after reload and early close. Same ID, timestamps and acknowledged answers. Existing entitled attempt continues before deadline, new start denied |
| `T_EXM_07` | Exercise lost request and commit-with-lost-response. Reconcile canonical revision and subsequent edit, with zero extra writes on already committed intent |
| `T_EXM_08` | Stale update and replay after content changes back. Conflicts with unchanged committed state, local intent and revision preserved appropriately |
| `T_EXM_09` | Freeze sweep, test before/equal deadline and sweep at `08:24Z`. Zero UI timer remains zero, late writes denied, expiry submission recorded at `08:20Z` |
| `T_EXM_10` | Lose response after committed submit; retry after deadline before release. Same authorized receipt and timestamps, at most one logical event |
| `T_EXM_11` | Simultaneous submit and replay after release. Same terminal attempt, one transition, confidential before end and canonical score afterward |
| `T_EXM_12` | Force save-before-finalize and finalize-before-save for submit and expiry. The committed snapshot determines grading and losing save mutates nothing |
| `T_EXM_13` | All correct scores `5/5`, blank `Q3` gives `3/5`, legacy invalid key gives zero and sanitized diagnostic. Equal outcomes on submit and expiry |
| `T_EXM_14` | `E-MIX` with nonblank essay and blank `Q5`. Only essay requires review. Deny active/foreign/out-of-range grading. Essay `3/5` yields `8/12` and exact replay is idempotent |
| `T_EXM_15` | Inspect pre-release raw payloads and analytics inputs, including `E-ONE`. No keys or correctness in student attempt; no scores, rows, feedback or unreleased aggregates before end |
| `T_EXM_16` | Query one tick before and at exam end with worker and publisher stopped. Released grade appears exactly at boundary once; pending attempt stays receipt-only |
| `T_EXM_17` | Parent `701` vs `702`, `601` vs `901`, `"2027"` vs `"2027-2028"`, Sept 1 default. Return only linked eligible released aggregates and preserve assignment contribution |
| `T_EXM_18` | FullClass, Monthly, both subject-selection mismatch cases and empty required sets. Revoke after admission. Deny student writes and still finalize admitted attempt at expiry |
| `T_EXM_SQL_01` | Migrate legacy answer, force concurrent start and both definition-race orders. Revision starts at zero, two unique constraints preserved, allowed mutation or start wins consistently |
| `T_EXM_SQL_02` | Force concurrent first save and both save/submit orders. One answer row and winner per revision, correct persisted score and no stale write after clear |
| `T_EXM_SQL_03` | Race sweep scopes, voluntary submit and last manual reviews. Hold lock over deadline. One committed transition, time sampled under lock and one logical healthy-path event |
| `T_EXM_SQL_04` | Replay grading event, overlap recalculation, simulate publisher failure. One canonical projection key, class/year partition and preserved assignment weight. Authorized reads correct |
| `E2E_EXM_01` | Real teacher draft, Back/Next, reopen, edit key, publish. One draft row, eligible discovery and working routes |
| `E2E_EXM_02` | Real student FillInBlank, reload, offline/reconnect and clear. Keyboard input works, same attempt persists, API confirms canonical clear |
| `E2E_EXM_03` | Exercise expiry during save and double submit. Zero timer, committed terminal state, one receipt and no premature disclosure |
| `E2E_EXM_04` | Mixed grade, follow completion link, student and linked/unlinked parent release. Correct `8/12`, correct badge and access, no pre-release trace leakage |
| `T_STU_01` | Five purchased course cards including the fifth, correct Arabic names, no unpurchased course or performance contribution |
| `T_STU_02` | Class/year from `my-class`, distinct real teacher labels on courses and schedule |
| `T_STU_03` | Unsorted future/live/past/cancelled sessions yield first three eligible ordered rows, live action only on active item |
| `T_STU_04` | Active/unplaced `404`, inactive/unplaced `404`, inactive `402`, then refresh into placed. Arabic pending states, zero unrelated calls/toasts/redirects and successful recovery |
| `T_STU_05` | Loading/skeleton, `500` and retry, empty state, direction and keyboard at 1280/390 plus 768/767 breakpoint |

Require all 26 EXM IDs and all five STU IDs at their respective gates, zero skipped required cases, zero duplicate rows, and exactly one schema column. Reproduce timing and write races with fixed clocks/barriers, retain sanitized TRX/trace/SQL metadata and re-run all gates after repair. A mixed timestamp legacy record, an unsafe fixture or a prior public attachment/report requires explicit disposition before cutover. Application rollback retains the additive column and pauses the affected workflow if reverting would restore disclosure. [Full EXM cases](../../EXM-01-IMPLEMENTATION-TEST-PLAN-v1.0.md) · [Full STU cases](../../STU-01-PERSUBJECT-DASHBOARD-ADDENDUM-v1.0.md)

## ANTIGRAVITY BRIEF

Implement the approved task identified by the runner from `EXM-01A-SECURITY-TIMING-CONCURRENCY`, `EXM-01B-GRADING-RELEASE-UI` or `STU-01-PERSUBJECT-DASHBOARD`. Pin the accepted candidate SHA, verify ENR schema and entitlement handoff, and require Plan C leases for schema, solution, DI, shared parent grade action, AI inputs and the STU interceptor as applicable. Use the approved exact modification and addition paths for that single task. For EXM use scoped authorization and UTC, one answer revision column, canonical attempt recovery, one finalizer, release-filtered results and current Angular functional entrypoints. For STU apply the dashboard-only context and use already authorized course/schedule data with current styling. Use the fixtures, assertions and exact gate commands specified above and in the approved source plans. Return native exit codes and executed IDs, migration metadata, sanitized browser/SQL evidence and the exact post-diff. A changed business policy, missing prerequisite or needed extra path requires a stop and human disposition. This brief does not authorize edits without the task-specific approved state.
