# Ahmed Mehran implementation review

**Verdict** — Implementation is present on the local feature branch. The complete acceptance and release gates are open. Keep this candidate out of the shared branch until the findings below are closed.

- Branch `feature/b/ahmed-mehran-learning-assessment`, based on `8264cff4ae20606696de76fdbfa56b944d69b226`.
- Intended integration target `integration/masarak-shared-baseline`.
- Source edits and new test files were produced by Antigravity CLI. Codex reviewed the diff, ran verification, supplied the scoped prompts and ran Antigravity's reviewed migration designer generator. The scope uses an assessment-only entitlement adapter on this baseline, pending reconciliation with the shared ENR-02 helper.
- Implementation began after Ahmed approved the proposed decisions and local scope. The long initial CLI run made no edits on Windows, so implementation was assigned in smaller native-editor runs. The pre-existing `Masarak.API/wwwroot/` entry was excluded.
- No commits, remote pushes, deployments or modifications to the configured application database were made.
- [Task handoff and 37 case IDs](04_AHMED_MEHRAN_ANTIGRAVITY_HANDOFF.md) · [Owner plan](04_AHMED_MEHRAN_PLAN.md)

## Implementation reviewed

| Scope | Reviewed changes |
| --- | --- |
| EXM-01A | Assessment-scoped eligibility, teacher ownership and nested parent checks, owner detail, draft publication rules, UTC windows, immutable capped deadline, exam and attempt row locking on primary mutation paths, canonical attempt lookup and decimal-string answer revision with a one-column migration. |
| EXM-01B | Shared submit/expiry scoring, manual grade guard and replay, scheduled release mapper, direct released student/parent reads, worker batching, initial analytics and notification protections, teacher draft restoration, student serialized dirty saves and scoped pending drafts. |
| EXM-GRD-ENTRY | Grade list now sends an explicit attempt ID and the Angular route consumes it. Legacy field retained for compatibility. |
| STU-01 | Dashboard subscription and placement flow, recognized error handling, PerSubject cards and performance filter, eligible schedule ordering, Arabic placement UI and unit/browser fixtures. |

## Review findings

| Severity | Finding | Required closure |
| --- | --- | --- |
| Resolved | The LiveSession test hooks and room lifecycle were absent from the published hub. The implementation and its dependent tests now build and pass. | See [follow-up verification](#follow-up-on-the-reported-blockers). |
| Resolved | The published Hybrid Enrollment DDL already requires the rowversion column. The EF metadata now agrees and the pending-model gate passes. | Verified the regenerated forward DDL adds only the exam answer revision column. [Resolution](#ef-resolution) |
| Partially resolved | A protected download now exists for legacy answers with a known blob name, and the old local public exam attachment route is blocked. | Verify existing Azure permissions and disposition of URL-only references before release. [Assessment service](../../../Masarak.Infrastructure/Services/AssessmentService.cs) |
| High | EXM transaction code and authoritative release paths exist, but lock-timeout handling, ambiguous-commit reconciliation, scheduled release with publisher/storage outage, and repeated projection updates lack required connected proof. | Run the named barrier SQL and real API cases. Confirm retryable conflict and timeout status, post-commit notification behavior, one transition and the final projection value. [A test plan](developer-b/EXM-01A-SECURITY-TIMING-CONCURRENCY/TEST-PLAN-v1.0.md) · [B test plan](developer-b/EXM-01B-GRADING-RELEASE-UI/TEST-PLAN-v1.0.md) |
| High | Some teacher/cached report paths still consume materialized snapshots. Early graded notifications are gated but have no scheduled redelivery in this patch. | Inventory cached/persisted content, verify teacher/cache/provider authorization and release filtering, and record the approved notification policy. Apply the grading-list production gate on the release SHA. [Release blockers](12_DECISIONS_AND_RELEASE_BLOCKERS.md) |
| Medium | The teacher editor restores the saved draft and avoids a duplicate create. There is no metadata update endpoint for persisting changes on the already-created draft. | Verify the owner-approved editor contract and cover draft reopen, metadata and key persistence in the connected browser test. [B package](developer-b/EXM-01B-GRADING-RELEASE-UI/IMPLEMENTATION-PLAN-v1.0.md) |
| Medium | Intended case IDs are broader than the unit, DDL and mocked browser evidence. | Track exact executed cases and every required viewport. Keep all absent API/SQL/connected cases `NOT_RUN`. [Handoff](04_AHMED_MEHRAN_ANTIGRAVITY_HANDOFF.md) |

## Discovery queue

| Area | Starting points and follow-up |
| --- | --- |
| Lessons | `StudentLessonsController.cs:26,33` and `LessonService.cs:249,267`. Confirm assignment/year contract across list, detail and nested records with the accepted ENR handoff. |
| Content | `ContentController.cs:142,177` and `ContentService.cs:119,138`. Agree the Plan C file storage and disposition contract for metadata and download. |
| Assignments | `TeacherAssessmentController.cs` create/list/submissions/grade and `StudentAssessmentController.cs` list/submit. Verify due-boundary behavior and retain weighted contributions. |
| Teacher analytics | `TeacherAnalyticsController.cs:25,34` forwards the current user to `AiAnalyticsService.cs`. Verify target checks before cache and provider operations. |
| Teacher dashboard | Chart actions in `TeacherDashboardController.cs:139,160` return literal datasets. Agree reporting periods, denominators and empty values before implementation. |

## Verification

| Check | Observed result |
| --- | --- |
| `dotnet build Masarak.API/Masarak.API.csproj -c Release --no-restore` | Exit 0. |
| `dotnet test Masarak.Tests.ExamLifecycle/Masarak.Tests.ExamLifecycle.csproj -c Release --no-restore` | Exit 0. 7 passed, 0 skipped. Domain coverage for the open window, Draft publication, missing FillInBlank key, capped deadline, deadline equality, explicit submission time and initial revision. This suite does not exercise transaction races. |
| `dotnet build Masarak.slnx -c Release --no-restore` | Exit 1. 70 errors from the LiveSession baseline test project, which also failed before EXM edits were compiled. |
| EF forward script | Exit 0. Generated `ALTER TABLE [student_answers] ADD [Revision] bigint NOT NULL DEFAULT CAST(0 AS bigint)` and the migration history insert. |
| SQL smoke | Exit 0 on a disposable local database. One legacy answer and one new insert both had revision zero. Storage length was 8 bytes and the test catalog was dropped. This provides a subset of `T_EXM_SQL_01`. |
| EF pending-model gate | Final result exit 0 after correcting the required rowversion metadata. No application database migration was applied. |
| `npm --prefix MasarkFront/MasarkFront-main run build -- --progress=false` | Exit 0. |
| Focused Angular `student.service.spec.ts` | Exit 0. 6 passed. Placement, flagged subscription denial, ordinary errors and refresh. |
| Git diff hygiene | `git diff --check` exit 0. |

### Full Angular suite

With the lockfile installed and Node 26 experimental Web Storage disabled for the test process, the suite executed 77 tests. 75 passed and two in the existing dashboard layout suite failed while awaiting the notification feed request. The focused STU dashboard service tests passed. No dependency manifest was modified.

The EXM connected API/Playwright lane, projection concurrency proof and full grading-list release cases remain `NOT_RUN`.

### Mocked Chromium dashboard

Playwright exited 0 with 8 passed and 0 failed after fixing the subscription prewarm contract and registering the exact browser console messages for the two intentionally mocked HTTP errors. The run covered the populated dashboard at all five widths, active/inactive placement and error recovery. The connected database-backed browser suite is a separate gate.

The local Playwright artifact is filed under run `ahmed-mehran-review-stu-final`.

### EF before and after comparison

After fetching origin, the shared baseline still resolved to `8264cff4ae20606696de76fdbfa56b944d69b226`. Both the untouched baseline and a copy with the current working changes returned exit 1 from `dotnet ef migrations has-pending-model-changes` under the same isolated design-time configuration. Scaffolding in the two temporary copies produced identical migration bodies. The only pending operation changes `hybrid_enrollment_requests.Version` (`rowversion`) from nullable in the saved snapshot to non-nullable in the runtime model. The EXM revision changes introduced no additional pending model operation in this comparison. The audit did not connect to the application database or apply the generated migration.

### EF resolution

The published Hybrid Enrollment migration already creates `hybrid_enrollment_requests.Version` as a non-nullable SQL Server `rowversion`. The current EF snapshot and the EXM migration designer now record that same required column. The published migration and runtime entity were preserved. The pending-model gate now exits 0. The release build and all seven EXM domain tests passed. The regenerated forward SQL from Hybrid Enrollment to EXM adds only `student_answers.Revision`. No migration was applied to the application database.

## Clean Architecture and SOLID review

**Verdict** — Project-level dependency direction is intact. Class-level separation and testability need follow-up before calling the implementation fully aligned with SOLID.

| Check | Finding |
| --- | --- |
| Project boundaries | Domain has no project references. Application references Domain. Infrastructure implements the Application contracts. API acts as composition root and its assessment controllers call `IAssessmentService`. Exam state and timing rules are represented in Domain, and persisted teacher-only keys use a separate DTO. |
| Single responsibility and interface segregation | `AssessmentService` already covered several workflows and gained substantially more orchestration. It now owns eligibility, SQL transactions, attempts, scoring, grade projection and event publication. The expiry worker consumes the broad `IAssessmentService` for one method. Keep the current API routes while separating high-change workflows behind focused application contracts. [Assessment service](../../../Masarak.Infrastructure/Services/AssessmentService.cs) · [Application contract](../../../Masarak.Application/Interfaces/IAssessmentService.cs) |
| Dependency inversion | The student HTTP controller catches EF Core's `DbUpdateConcurrencyException` to express a stale answer revision. Model stale revision as an application-level outcome or exception, with the HTTP adapter still mapping it to 409. [Student assessment controller](../../../Masarak.API/Controllers/StudentAssessmentController.cs) |
| Policy duplication and determinism | Save, submit, expiry and manual grade repeat the same attempt lock and transaction setup. Scheduled release is evaluated in several code paths and uses inconsistent clock seams. Consolidate locking semantics within Infrastructure, share the release rule and use a controllable clock across the service and worker. Prove those seams with SQL race and release-boundary tests. [Assessment service](../../../Masarak.Infrastructure/Services/AssessmentService.cs) · [Expiry worker](../../../Masarak.Infrastructure/Services/ExamAutoExpireJob.cs) |
| Frontend responsibilities | `ExamAttemptStore` separates UI orchestration from HTTP transport, but now handles state, pending edits, save scheduling, reconciliation and browser storage. Its scope is significant enough to warrant focused queue and storage tests beyond the dashboard suite. [Attempt store](../../../MasarkFront/MasarkFront-main/src/app/features/student/services/exam-attempt.store.ts) |

The existing full-solution LiveSession build failures, full Angular suite failures and connected EXM acceptance remain tracked separately.

## Follow-up on the reported blockers

| Area | Root cause and repair | Evidence |
| --- | --- | --- |
| LiveSession build and tests | The shared baseline carried tests for a generation-aware room lifecycle while the hub still used the old participant lists. The documented original working copy was unavailable locally. Implemented generation-scoped rooms, membership/lease/disconnect cleanup and internal diagnostics. Updated one Agora test to assert the existing HTTP 403 contract and no token issuance. | Full solution builds. `Masarak.Tests` passes 88/88, including the LiveSession tests. [Hub](../../../Masarak.API/Hubs/LiveSessionHub.cs) |
| Angular dashboard layout | Both existing tests expected a notifications request even though the fixture had no authenticated session. Seeded a synthetic non-audit token in setup and restored storage in teardown. | Angular unit suite passed 77/77 using the lockfile and Node 26's experimental Web Storage disabled for the test process. Angular production build passed. [Fixture](../../../MasarkFront/MasarkFront-main/src/app/layouts/dashboard-layout/dashboard-layout.spec.ts) |
| Exam runtime coverage | The legacy test used EF InMemory for a SQL Server transaction path and did not model scheduled release. Moved its scenario to the EXM suite with real SQL and HTTP via TestServer. Test payloads match the production multipart contract. | EXM suite passed 13/13, seven domain and six HTTP/SQL tests. The SQL cases cover save/clear, capped deadlines, repeated and concurrent starts, correct 10/15 release at scheduled end, and attachment access. The opt-in cases are marked skipped when their SQL connection is absent. [Fixture](../../../Masarak.Tests.ExamLifecycle/ExamLifecycleFixture.cs) |
| Legacy exam files | Local storage previously returned a static URL. Added an authorized attachment stream for known stored blob names and blocked the old local public exam path. The teacher UI now fetches with the authenticated HTTP client. | The HTTP/SQL attachment test verifies the owning teacher receives the expected synthetic bytes and `no-store`, and anonymous access receives 401. Storage is mocked for that test. The app database and external Azure were untouched. [Route](../../../Masarak.API/Controllers/TeacherAssessmentController.cs) |

**Open acceptance** — EXM browser with JWT, the complete SQL race and projection matrix, grading-list connected acceptance, ambiguous legacy records that lack `FileBlobName`, and verification of existing Azure container permissions. The new SQL suite uses a run-owned catalog and `EnsureCreated`. The migration has separate DDL smoke evidence.


## Merge readiness audit against the original plan

**Decision — hold merge and push.** The user requires the entire plan with no temporary substitutes and no gaps. This review distinguishes existing functionality, passing automated evidence, and unmet acceptance.

| Original requirement | Status on this branch | Evidence or remaining gap |
| --- | --- | --- |
| EXM-01A — accepted ENR-02 and PLAT handoffs | Open | The latest queried GitHub baseline remained at `8264cff`. The accepted shared `AcademicSubjectEligibility` seam is absent. The local assessment-specific eligibility implementation was a substitute. |
| EXM-01A — SQL transaction semantics and migration | Partial | Schema parity passes and the migration adds only `Revision`. Concurrent start and revision flows passed in the synthetic HTTP/SQL lane. Bounded SQL lock wait with pooled-session reset, retryable `1222` mapping, and fresh-scope duplicate or ambiguous-commit reconciliation are unimplemented or lack required proof. |
| EXM-01B — grading and scheduled release | Partial | The connected HTTP/SQL test proves a receipt before scheduled end and the correct 10/15 result at the boundary. The complete SQL race matrix, release inputs through downstream caches and projections, publisher failure and sweep p95 acceptance are outstanding. |
| EXM-01B and EXM-GRD-ENTRY — real browser | Open | The new HTTP fixture uses TestServer and synthetic claims. It covers a mocked-storage attachment route. The named EXM and grader selection cases require real Angular, JWT, HTTP and SQL together across the specified viewports. |
| Legacy private exam files | Partial | The app now has an authorized route for known blob names, and its local static exam-file path is blocked. Existing Azure container policy and URL-only legacy rows still require disposition and deployment verification. |
| STU-01 and linked integration checks | Partial | Angular unit and mocked Chromium dashboard evidence is available. The connected role and PerSubject acceptance on the shared enrollment contract is outstanding. |
| Discovery queue | In progress | Starting points are recorded above. Eligibility contract and product decisions on teacher reporting metrics remain external dependencies. |

The missing upstream handoff and connected acceptance prevent promotion. The feature branch is the review destination. Promotion to the shared integration branch remains on hold.

### Final rerun of the available gates

The full solution test command exited 0 with **127 passed, 0 skipped** using test-scoped connection strings pointed at the local default SQL Server instance. The 88 main tests, 13 EXM tests and 26 Hybrid Enrollment tests passed. The enrollment fixture now accepts `ENR_TEST_SQL_CONNECTION` and keeps its previous default for other environments. Its whiteboard case joins the eligible fixture participants before asserting draw/grant/revoke, matching the current membership contract. The final EF pending-model check also exited 0. These results do not close the connected browser or prerequisite findings above.
