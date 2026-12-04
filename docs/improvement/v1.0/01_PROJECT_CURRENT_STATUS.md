# Project current status

**Snapshot:** Local read-only inspection on 2026-12-03. Counts use the Git index and individual untracked paths with standard ignores. Remote-tracking refs describe locally available evidence.

| Worktree or ref | Full SHA | Tracked paths at tip | Unstaged tracked / staged / untracked |
|---|---|---:|---:|
| `D:/ITI/MVC/final project/Masarak/Masarak`, `ai/sequential-setup` | `9133194adcf1c19de1d92ff7fb198cca40228af4` | 3,127 | 57 / 0 / 497 |
| `D:/ITI/MVC/final project/Masarak/masarak-publish`, `publish/masarak-clean` | `c5a4ad2d6d1e5c5d6ff14030b095c68fb9f8ca49` | 691 | 6 / 0 / 0 |
| `origin/main`, local remote-tracking ref without an attached worktree | `afa2991d9a571d8aa400cc97bae85834cdc1f34f` | 281 | N/A |

The two branch tips have `60` and `4` unique commits respectively against the shared base `afa2991`. Local `main@b7342f8` is a separate historical ref. The six publish changes are `StudentAcademicController.cs`, `GlobalExceptionMiddleware.cs`, `LiveSessionHub.cs`, `Masarak.API.csproj`, `SessionService.cs` and `LiveSessionAuthorizationTests.cs`. Development changes include ENR controllers, services, hub, EF model, Angular contracts and shell, plus untracked ENR sources, tests, local tooling and documentation. [Architecture evidence](specialist-reports/system-design-architect.md)

## Build and schema baseline

`Masarak.slnx` has four .NET 9 application projects: API, Application, Domain and Infrastructure. The development copy of the solution also lists the untracked `Masarak.Tests.HybridEnrollment` project. Publish includes `Masarak.Tests` on disk and in its commit, with no solution entry there. The older `origin/main` also has a `Masarak.Tests` project and registers it in its solution. Run each suite explicitly in the candidate that includes it. The development frontend at `MasarkFront/MasarkFront-main` declares Angular `^21.2.0` and Vitest `^4.0.8`, with Playwright `^1.65.0` in the working copy. The default Playwright configuration uses Chromium and mocked API setup. [Solution](../../../../Masarak.slnx) · [Package manifest](../../../../MasarkFront/MasarkFront-main/package.json) · [Browser config](../../../../MasarkFront/MasarkFront-main/playwright.config.ts)

| Migration | Evidence |
|---|---|
| `20260712013526_AddProfileFields` | Both committed local tips. Migration directories match and share committed snapshot blob `42ad4b07b0f3bea0eba97920a02b6dc0712024c9` |
| `20261121000000_AddHybridEnrollment` | Untracked development migration/designer plus dirty `Context` and snapshot. Static designer/snapshot comparison is recorded |
| `20261203000000_AddExamAnswerRevision` | Proposed only. Scaffold against accepted ENR, with exactly one additive `bigint NOT NULL DEFAULT 0` column on `student_answers` |

The remote-tracking `origin/main` migration chain ends at `20260628022529_Phase6_Notifications`. The inspected refs establish source history. Database history and runtime model parity remain future gates.

## Delivered and partial

- The source implements JWT login and refresh rotation, profiles, academic administration and student placements, session scheduling, attendance, content, chat, notifications, subscription and payment flows, assignments, exams, and analytics. The original phase documents establish the intended capabilities. The working implementations vary by branch and workflow. [Phase progress](../../../../Phaseprogress.md) · [Backend audit](specialist-reports/backend-developer.md)
- MAS discovery and mocked UI evidence exist. The shell and Angular tests have development changes. Agora integration has recorded closure evidence for its original scope. SEC JWT, seeder and hub work was carried forward on publish, with six further dirty paths and a Cycle 3 `CHANGES_REQUESTED` verdict. ENR is present as working-copy scope with a focused `CHANGES_REQUESTED` verdict. The combined candidate and connected release gate remain pending. [Master improvement plan](../../MASTER_PLAN-v1.0.md) · [Agora closure](../../AGORA_INTEGRATION_CLOSURE_REPORT-v1.0.md) · [SEC Cycle 3](../../SEC-01-v1.6-CODEX-FINAL-REVIEW.md) · [ENR review](../../ENR-01-RELEASE-REVIEW-v1.0.md)
- Parent subscription, schedule entry, grades UI, admin hybrid queue, teacher assessments and student dashboard have incomplete workflows. `BRAND-01` is paused for joint creative-direction and logo approval. Its 15 prototype results belong to exploratory artifacts, with zero application integration. [Frontend audit](specialist-reports/frontend-developer.md) · [UI/UX audit](specialist-reports/ui-ux-auditor.md) · [Visual design audit](specialist-reports/visual-design-specialist.md)

## Verified release findings

| Area | Verified defect and source |
|---|---|
| ENR · Critical · hold | A 30-minute local hold can stop counting while the gateway can still collect payment. Shared placement lock and pre-write capacity checks already exist. `HybridEnrollmentService.cs:215,287`, `AcademicService.cs:416,511` |
| ENR · Critical · settlement/refund | `PaidReview` can rely on incomplete gateway evidence. Recurring cancellation can go unverified and a later settlement can reactivate a refunded request. `HybridEnrollmentService.cs:798,1155,1191`, `StripeService.cs:274` |
| ENR · High · webhook/return | Missing completion fields can be accepted. Hybrid verification has parent purchaser/linkage gaps. `SubscriptionService.cs:97,228`, `HybridEnrollmentService.cs:581,622` |
| ENR · High · live/attendance | Empty PerSubject purchases can authorize live access or details. Attendance may reflect enrollment subjects outside the purchase. `LiveSessionHub.cs:235`, `SessionService.cs:304`, `AttendanceService.cs:184` |
| SEC · Cycle 3 | Publish room lifecycle synchronization improved. Draw and grant/revoke delivery can outlive their room generation. Room tests lack the required forced overlaps and a fault while gate and lease are held. Publish `LiveSessionHub.cs:387,458,484`, `LiveSessionAuthorizationTests.cs:1266` |
| EXM · P0 | Target entitlement absent, foreign question association unchecked, keys exposed before end, bank import lacks subject scope, exam timing disabled/incomplete, and definition starts Published and stays mutable. `AssessmentService.cs:468,594,640,682,702,744`, `ExamRepository.cs:35`, `Exam.cs:51` |
| EXM · P1 | Local/UTC mismatch, unbounded expiry, duplicate or stale writes, failed autosave recovery, missing FillInBlank input, zero timer fallback, incomplete expiry relation loading/grading, blank manual-answer deadlock, teacher key edit omissions, nested route/upload gaps and year mismatch. [EXM diagnostics](../../EXM-01-DIAGNOSTICS-v1.0.md) |
| EXM · P2 | Route and workflow drift, duplicate draft navigation, grading parameter mismatch, missing `RouterLink`, wrong result badges, raw rendering and missing parent-grade UI/linkage consistency. The grader ID mismatch requires explicit scope disposition. [Frontend audit](specialist-reports/frontend-developer.md) |
| Public identity | Anonymous registration can mint an Admin or Teacher role under current allowlist behavior. `AuthController.cs:25–36`, `AuthService.cs:39–70`. Development-only controller actions lack authorization. `DevController.cs:19–37,199–217` |
| Scoped data | Teacher analytics lacks assignment ownership checks. `TeacherAnalyticsController.cs:22–46`, `AiAnalyticsService.cs:243–367`. Content download lacks item-target authorization and local storage serves public upload paths. `ContentService.cs:138–155`, `LocalFileStorageService.cs:47–59` |
| Job and notification | `SubscriptionExpiryJob` exists without a hosted-service registration. `Program.cs:28–31`. Both `dashboard-layout.spec.ts` cases fail during setup because the expected notification lookup is skipped without a non-audit token. `dashboard-layout.spec.ts:41`, `dashboard-layout.ts:222–232` |

[ENR release review](../../ENR-01-RELEASE-REVIEW-v1.0.md) · [SEC final review](../../SEC-01-v1.6-CODEX-FINAL-REVIEW.md) · [Security audit](specialist-reports/security-engineer.md)

## Historical test evidence

| Result | Classification and limits |
|---|---|
| `26/26` development ENR | Mixed xUnit service/domain cases, real SQL in selected cases, EF/test doubles and mocked SignalR. SQL race coverage includes an unexpired hold. Production Stripe refund adapter, unsuppressed model parity and real HTTP pipeline remain unverified |
| `12/12` publish Assessment | Ten automatic-grading unit tests, one InMemory lifecycle and one serialization stub with the HTTP call commented out. This run proves neither SQL concurrency nor the admission boundary |
| `80/80` publish SEC verification TRX | Actual breakdown: 49 live-session cases with InMemory and mocked hubs/direct calls, 12 JWT, six seeder, 12 Assessment, one placeholder unit case. The verification document attributed all 80 to live-session categories. Nine later publish worktree whiteboard cases are separate from the historical TRX |
| `69/71` development Angular | Vitest/TestBed, two notification setup failures. Record the red baseline and repair the authenticated fixture through an approved Plan C task |
| `12/12` ENR Playwright | Historical mocked browser outcomes. Browser rendering and route contracts were exercised without a real API or SQL Server |
| `0` connected E2E | No verified Angular + real .NET API + SQL browser journeys for this combined release. EXM diagnostic Chromium probes used mocked responses |

This batch modified zero files and dispatched zero agents. Both tracked-tree whitespace checks exited `0` with existing line-ending advisories. The committed migration-directory comparison exited `0`. No runtime, database, deployment, remote GitHub or publication checks were executed. [Unit evidence](specialist-reports/unit-test-engineer.md) · [Browser evidence](specialist-reports/qa-e2e-engineer.md)
