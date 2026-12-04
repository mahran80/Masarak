> The following is the self-contained brief for the local runner. It is a proposed dispatch artifact; Antigravity has not been invoked.  ```text TASK: MAS-03 — Backend Architecture and Business Logic Audit v1.1  REPOSITORY D:\ITI\MVC\final project\Masarak\Masarak  ROLE Act as the sole implementer of an approved documentation/read-only-tooling audit. Codex is the read-only reviewer. Execute only the developer-approved MAS-03 slices. Full-plan approval authorizes all six audit slices. A named-slice approval authorizes only that slice and shared artifacts. Stop when the approved scope is complete.  AUTHORIZATION Do not begin file modifications without explicit developer approval. Do not interpret this brief itself as approval. Do not spawn another implementer or delegate repository data elsewhere. Do not commit, push, merge, rebase, switch branches or discard existing work.  READ FIRST AGENTS.md docs/improvement/MAS-00-Discovery-v1.0.md docs/improvement/MASTER_PLAN-v1.0.md, especially Phase MAS-03  VERIFIED BASELINE - Four net9.0 projects in Masarak.slnx; no test project in the solution. - Installed SDK during planning: 9.0.318. - DbContext: Masarak.Infrastructure/Persistence/Context.cs, class Context. - Concrete services primarily reside in Masarak.Infrastructure/Services. - Stripe implementation: StripeService plus SubscriptionService. - Webhook: POST /api/subscriptions/webhook. - MassTransit registration uses UsingInMemory, with 11 registered consumers. - 28 controller files and 180 HTTP attribute occurrences were observed.   Reconcile actual routed actions; do not treat file count as class count. - Three hubs: /hubs/chat, /hubs/notifications, /hubs/live-session. - Supplied build succeeded, but listed warning locations total nine,   despite a stated total of ten. Reconcile actual distinct diagnostics. - Program.cs performs database migrations and seeding during startup.   Do not start the API or a default startup-based integration host. - rg and pwsh were unavailable; use PowerShell 5.1-compatible tools.  EXACT ALLOWED FILES docs/improvement/MAS-03.1-AUDIT-EF-v1.1.md docs/improvement/MAS-03.2-AUDIT-AUTH-v1.1.md docs/improvement/MAS-03.3-AUDIT-REALTIME-v1.1.md docs/improvement/MAS-03.4-AUDIT-MESSAGING-v1.1.md docs/improvement/MAS-03.5-AUDIT-INTEGRATIONS-v1.1.md docs/improvement/MAS-03.6-AUDIT-INVARIANTS-v1.1.md docs/improvement/MAS-03-TEST-PLAN-v1.1.md docs/improvement/MAS-03-EVIDENCE-v1.1.json scripts/audit/Test-Mas03Audit.ps1 docs/improvement/MAS-03-IMPLEMENTATION-v1.0.md  The last file is runner-owned: do not overwrite it. For partial approval, write only its slice report and shared artifacts. No broad directory write permission is granted.  FORBIDDEN No production C#, migration, frontend, project/solution, dependency, configuration, workflow-script or existing discovery/master-plan edits. No database migrations, seeders, destructive endpoints or Docker changes. No .env, user-secret or credential-value inspection. No actual Stripe, Agora, AI, email, RabbitMQ or Redis operations. No runtime claim without an executed test and recorded evidence. Build-generated bin/obj output is permitted as a gate side effect.  BASELINE AND SCOPE Before edits, obtain the runner/reviewer's independent baseline: commit, branch, full tracked/untracked status, existing dirty-file fingerprints and non-secret source fingerprints. Preserve pre-existing .gitignore changes and untracked work.  The current runner broadly exempts docs/improvement and compares status lines. Its scope result is insufficient. Require independent comparison against the exact allowlist, including changes to already dirty files. Do not modify the runner to address this within MAS-03.  SHARED ARTIFACTS Create/update the test plan and machine-readable evidence register. Evidence keys: schemaVersion, repository, approvalScope, inspectedFiles, inventory, subtasks, findings, checks, gates, limitations.  Each finding: ID, slice, severity, verification state, file:line, class/method signature, fixture/trigger, observed path, expected invariant, impact, proposed correction, compatibility/schema impact, verification and follow-up acceptance.  Verification states: CONFIRMED_STATIC, CONFIRMED_RUNTIME, HYPOTHESIS, FALSE_POSITIVE, BLOCKED.  Check results: PASS_STATIC, FAIL_CONFIRMED, BLOCKED_RUNTIME, NOT_RUN, NOT_APPLICABLE.  Do not label code-confirmed gaps as reproduced production exploits. Do not label the application secure because audit gates pass.  MAS-03.1 — EF Inspect Context and its snapshot/migrations, ChatService, ChatRoomRepository, ChatMessageRepository, LessonService, SessionRepository, StudentPerformanceRepository, SubscriptionRepository and AiAnalyticsService.  Trace: - ChatService.GetMyRoomsAsync(int userId, string role,   CancellationToken ct = default): per-room count N+1. - LessonService teacher/student listing and detail: multiple collection   includes, filtered includes, tracking and DTO counts. - ChatMessageRepository.GetRecentAsync(int chatRoomId, int count,   int skip, CancellationToken ct = default): stable paged ordering. - SessionRepository.HasConflictAsync(int classId, int teacherId,   DateTime start, DateTime end, Guid? excludeSeriesId = null,   CancellationToken ct = default): server-side overlap EXISTS. - StudentPerformanceRepository key predicates versus the unique   student/subject/year model key. - AiAnalyticsService.BuildStudentSubjectContextAsync: collection   loading, month predicates and academic scope.  Propose grouped message counts over authorized room IDs: Where(ids.Contains(m.ChatRoomId)).GroupBy(m => m.ChatRoomId) .Select(g => new { RoomId = g.Key, Count = g.Count() }). Preserve soft-delete filtering and zero-message rooms. Compare projections, AsNoTracking on read paths and justified split queries. Document measured versus inferred performance. Do not change queries/indexes.  MAS-03.2 — AUTH Inventory every routed action in Masarak.API/Controllers. Include effective class/action authorization, AllowAnonymous, resource ownership/link checks, subscription behavior and error shape. Handle multiple controller classes per file and combined policies.  Inspect: - ServiceCollectionExtensions.AddJwtAuthentication:   issuer/audience/signature/lifetime, zero skew, hubs-only query token. - JwtService.GetPrincipalFromExpiredToken(string token):   refresh-only lifetime bypass and algorithm validation. - AuthService.RegisterAsync(RegisterRequest request):   public requested-role resolution, including Admin escalation. - AuthService.RefreshTokenAsync(RefreshTokenRequest request):   pair/user binding, reuse and concurrent rotation. - DevController constructor, SeedMassive and CleanJunk:   environment isolation and missing authorization; never invoke them. - SubscriptionAccessMiddleware.InvokeAsync:   malformed IDs, role bypasses and development bypass header. - SubscriptionRepository.GetActiveByUserIdAsync:   status-only query versus StartDate/EndDate entitlement. - SubscriptionAccessService:   ten-minute cache validity and invalidation. - SubscriptionController.InitiateCheckout:   exception and stack-trace disclosure. - GlobalExceptionMiddleware:   authorization exception mappings and Debug disclosure. Trace parent/student resource checks through services, including cache hits.  MAS-03.3 — SIGNALR Inspect ChatHub, NotificationHub, LiveSessionHub, ChatService, ChatRoomAccessPolicy and SignalRNotificationPushService. Read frontend clients: core/services/signalr.ts core/services/notification-hub.service.ts features/shared/services/live-session.service.ts under MasarkFront/MasarkFront-main/src/app.  Inventory every public hub method. Check authorization before group membership/broadcast, claim parsing, message bounds, parent read-only policy, notification group identity, whiteboard resource permissions and payload bounds. LiveSessionHub currently accepts session IDs without membership checks; its teacher test does not verify ownership. Inspect static participant lists for thread safety, cleanup and scale-out. Document captured-token reconnect behavior and preserve event contracts.  MAS-03.4 — MESSAGING Inspect Program.cs, Domain/Events/DomainEvents.cs, Infrastructure/Messaging/PerformanceRecalculationConsumer.cs, Phase5Consumers.cs, Phase6NotificationConsumers.cs, AssessmentService, NotificationService, StudentPerformanceRepository and ExamAutoExpireJob.  Inventory every event's exact schema, publishers, consumers, commit ordering, idempotency, cache and external effects. Account for all 11 registered consumers and unhandled/unpublished events. Trace SubmitExamAsync publication before repository update. Inspect duplicate notification effects, swallowed AI failures, hard-coded academic years and performance class/year predicates. Compare normal versus automatic exam-completion events.  Provide an unimplemented RabbitMQ proposal with required package/config scope, queue naming, durability, bounded transient retries, permanent fault handling, outbox/inbox options, idempotency keys, schema effects and rollback. No transport or contract changes.  MAS-03.5 — INTEGRATIONS Inspect SubscriptionController, SubscriptionService, StripeService, SessionTeacherController, StudentAcademicController, SecuredControllers, AgoraTokenService, SessionService, AI providers and AI analytics.  Stripe: - Trace raw webhook body through EventUtility.ConstructEvent.   Signature validation exists; do not report it as missing. - Trace VerifyCheckoutSessionAsync(string sessionId,   CancellationToken ct = default).   Mock-session handling and StripeException catch mark paid without   an environment check; document fail-open behavior. - Inspect anonymous verify route, authoritative payment fields,   duplicated/concurrent events and separate activation/payment commits.  Agora: - Inspect both GetAgoraToken(int id) actions for ownership/enrollment,   entitlement, status and time-window checks. - GenerateRtcToken(string channelName, string uid,   string role = "publisher", int expireTimeInSeconds = 3600)   accepts uid but does not pass it into the builder call.   Determine actual installed SDK binding; do not assume user binding. - GetStudentSessionByIdAsync currently lacks enrollment validation;   do not propose it as a sufficient authorization check.  Map credential key names without values. Trace AI learner/question-data egress, timeout/cancellation/logging and parent-report cache authorization. Inspect Redis fallback/failure semantics without making network calls.  MAS-03.6 — INVARIANTS/WARNINGS Reconcile actual compiler diagnostics. Inspect three nullable lesson detach ThenInclude chains and AI nullable lesson sequences. Propose precise fixes without applying them. Inspect dashboard GetPerformanceChart(CancellationToken ct) and GetAttendanceChart(CancellationToken ct) async-without-await warnings. Do not add Task.Run, nullable suppression or NoWarn. Record lowercase migration warning; never rename/regenerate migration.  Trace: - StudentExam.Begin and ExamTimerEnforcer: local versus UTC time. - StartExamAttemptAsync: disabled time-window check and enrollment. - SaveAnswerAsync: question-to-exam association and save/submit races. - SubmitExamAsync versus ExamAutoExpireJob: consistent grading/events. - AutoGradingService.Grade and StudentAnswer.AutoGrade:   actual trim/case behavior, not unsupported comment claims. - StudentAnswer.ManualGrade and Submission.Grade: score bounds. - RecordAttendanceAsync: repeats, existing Absent and concurrency. - ReorderLessonsAsync: exact ID permutation. - SubscriptionExpiryJob: reconcile missing startup registration. - Money and TimeSlot: caller-enforced value invariants.  TEST PLAN Specify distinct user/profile IDs; two classes, teachers and students; linked/unlinked parents; active/future/expired/cancelled subscriptions; fixed UTC boundaries; foreign exam questions; missing lesson links; duplicate messages/events/payments; provider failures and races. Cover all six slice scenarios above with expected/actual evidence, severity, verification method and explicit execution status. Database, provider and concurrency harness execution requires separate approval. Do not create a test project or use zero-test dotnet test as proof.  AUDIT SCRIPT Implement PowerShell 5.1-compatible Test-Mas03Audit.ps1: -Mode SelfTest -Mode Validate -EvidencePath <path> -Slice <MAS-03.1..MAS-03.6|All>  It must perform no writes or network/provider/database operations. SelfTest uses in-memory fixtures to prove valid evidence acceptance and rejection of duplicate IDs, omitted inventory, broken references, stale hashes and incomplete required static checks. Validate checks schema, source locations/hashes, report references, approved-slice completeness and inventory reconciliation. Text searches are candidate discovery; require manual semantic review. Documented application defects may coexist with valid audit artifacts. Missing/ambiguous audit evidence must cause nonzero exit.  GATES — RUN FROM REPOSITORY ROOT; EACH APPLICABLE COMMAND MUST EXIT 0 dotnet build Masarak.slnx --no-incremental  dotnet build Masarak.slnx --no-incremental -p:EnableNETAnalyzers=true -p:RunAnalyzers=true -p:AnalysisLevel=9.0  powershell.exe -NoProfile -File scripts/audit/Test-Mas03Audit.ps1 -Mode SelfTest  For each approved partial slice, substitute its exact approved ID: powershell.exe -NoProfile -File scripts/audit/Test-Mas03Audit.ps1 -Mode Validate -EvidencePath docs/improvement/MAS-03-EVIDENCE-v1.1.json -Slice MAS-03.1  For complete delivery: powershell.exe -NoProfile -File scripts/audit/Test-Mas03Audit.ps1 -Mode Validate -EvidencePath docs/improvement/MAS-03-EVIDENCE-v1.1.json -Slice All  git diff --exit-code -- Masarak.slnx Masarak.API Masarak.Application Masarak.Domain Masarak.Infrastructure MasarkFront  Also require independent full tracked/untracked baseline comparison. Record exact commands, exit codes, timestamps and sanitized output. Do not use warnings-as-errors to force prohibited code changes.  FAILURE RECOVERY Correct artifact/script failures only within approved paths. For build/environment failures, retain evidence and report the blocker. Do not install packages, change configuration or suppress diagnostics. For scope violations, stop and report; do not reset/clean/discard. Keep runtime checks explicitly blocked when fixtures are unavailable.  COMPLETION Report: 1. Approved slices completed. 2. Exact modified files. 3. Findings by severity and verification state. 4. Gate commands and actual results. 5. Runtime checks not executed and reasons. 6. Remaining risks and independently approvable remediation proposals. 7. Independent scope-review status.  Do not claim vulnerabilities fixed, runtime tests passed or coverage measured without corresponding execution evidence. Stop after the approved audit scope and await developer instruction. ```  ## QUALITY VERDICT  **`[PLAN_QUALITY_VERIFIED: MEETS_ENGINEERING_STANDARD]`**  The plan defines six independently approvable slices, verified source targets, exact writable paths, executable artifact/build gates, concrete fixtures and measurable acceptance criteria.  **Current completion state:** planning and read-only inspection complete; no files modified. Builds, audit-tool implementation and runtime verification remain unexecuted. Approval of named slices is the next step. # MAS-03 â€” Backend Architecture and Business Logic Audit

**Version:** 1.1  
**Status:** Proposed for approval  
**Execution scope:** Documentation and read-only audit tooling  
**Production code changes:** None

## IMPLEMENTATION PLAN

### 1. Verified baseline and scope decisions

This plan uses [MAS-00-Discovery-v1.0.md](</D:/ITI/MVC/final project/Masarak/Masarak/docs/improvement/MAS-00-Discovery-v1.0.md>) and the MAS-03 specification in [MASTER_PLAN-v1.0.md](</D:/ITI/MVC/final project/Masarak/Masarak/docs/improvement/MASTER_PLAN-v1.0.md:141>), with targeted verification against local source.

| Item | Verified repository state | Planning consequence |
|---|---|---|
| Solution | `Masarak.slnx` contains API, Application, Domain and Infrastructure projects | Audit all four projects |
| Framework | All four projects target `net9.0`; installed SDK is `9.0.318` | Use the existing SDK and dependencies |
| DbContext | `Masarak.Infrastructure/Persistence/Context.cs`, class `Context` | Do not refer to a nonexistent `AppDbContext` |
| Service implementations | Primarily `Masarak.Infrastructure/Services/` | Follow actual implementation placement |
| Payments | `StripeService` and `SubscriptionService` | Do not assume a `PaymentService` exists |
| Stripe webhook | `POST /api/subscriptions/webhook` | Audit this route, not `/api/payment/webhook` |
| Messaging | `Program.cs` registers `UsingInMemory`; 11 consumers are registered | RabbitMQ migration is a proposed follow-up |
| SignalR | Three hubs: chat, notifications and live session | Cover all three |
| Endpoint inventory | 28 controller files; 180 HTTP attribute occurrences | Reconcile attributes into an action-level security matrix; file count is not controller-class count |
| Backend tests | No test project in the solution | Do not treat `dotnet test` success with zero tests as evidence |
| Warning baseline | Supplied build succeeded; the listed locations total **nine**, although the supplied total says ten | Reconcile the next buildâ€™s distinct diagnostics; do not invent the missing warning |

**Verification performed during planning:** source inspection, `dotnet --version`, `dotnet sln Masarak.slnx list`, Git branch/status inspection.

**Not performed:** build, application startup, database queries, integration calls or runtime tests. The current workspace is read-only; a build writes generated artifacts.

The master plan requests implemented domain test harnesses. This taskâ€™s stricter file scope excludes test projects and production changes. MAS-03 will therefore deliver executable **audit artifact checks**, compiler/analyzer evidence, and implementation-ready runtime test specifications. Domain and integration harness implementation requires a separate approval.

### 2. System analysis

#### Dependency flow

```text
Masarak.API â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â–º Masarak.Infrastructure
     â”‚                           â”‚
     â””â”€â”€â”€â”€â”€â”€â”€â”€â–º Masarak.Application
                            â”‚
                            â–¼
                     Masarak.Domain
```

Actual project references follow this direction. Additional audit points:

- `Masarak.Application.csproj` references Stripe.net, and `IStripeService.ParseWebhookEvent` exposes `Stripe.Event`. Record this vendor coupling and its impact before proposing abstraction changes.
- Controllers usually call application interfaces, but some directly query `Context`, including `TeacherDashboardController`.
- Domain entities expose public setters alongside factories and transition methods. Audit whether callers can bypass invariants.
- Do not introduce CQRS, MediatR, a unit-of-work abstraction or new dependencies during this workstream.

#### Data access and transaction boundaries

`Context` uses SQL Server. Repository mutation methods commonly call `SaveChangesAsync` themselves; some services access `Context` directly.

Trace each critical operation as:

```text
authorization â†’ reads â†’ domain mutation â†’ database commit â†’ event/cache/external effect
```

Record every commit boundary, especially payment activation, exam submission, attendance recording and performance recalculation.

Existing indexes include:

- `UX_student_exams_Exam_Student`
- `UX_student_answers_Exam_Question`
- `UX_submissions_Assignment_Student`
- `UX_attendance_Session_Student`
- `UX_student_performance_Student_Subject_Year`
- `IX_sessions_Class_ScheduledAt`
- `IX_sessions_Assignment_ScheduledAt`
- `IX_sessions_Status_ScheduledAt`
- `IX_lessons_TA_Order`
- `IX_chat_messages_Room_SentAt`

Index presence in the model does not prove deployment or query-plan effectiveness.

#### Async and cancellation

Audit:

- Cancellation propagation from controller to repository/provider.
- Synchronous EF enumeration in background jobs.
- `CancellationToken.None` in hub calls.
- Exceptions swallowed by consumers.
- Work published before its database transaction commits.
- `DateTime.Now` versus `DateTime.UtcNow` in exam timing.
- The two dashboard actions marked `async` without awaited work.

#### Integration contracts

Inspect configuration **key names and consuming code**, without reading `.env`, user secrets or credential-bearing configuration values.

Preserve these existing contracts:

- REST routes, DTO shapes and string enum serialization.
- SignalR methods, groups and event names.
- Domain event record names and fields.
- Redis prefixes and cache keys.
- Stripe webhook raw-body handling.
- Agora channel and identity conventions.

### 3. Approval and delivery units

Each numbered slice is independently approvable. Approval of one slice does not authorize another or any C# remediation.

The first approved slice may create the shared evidence register, test plan and validation script. Later slices update those shared artifacts and their own report.

Every finding must contain:

```text
ID; slice; severity; verification state;
file:line; class and method signature;
trigger/fixture; observed code path; expected invariant;
impact; proposed correction; compatibility/schema impact;
verification steps; follow-up acceptance criteria.
```

Allowed verification states:

- `CONFIRMED_STATIC`
- `CONFIRMED_RUNTIME`
- `HYPOTHESIS`
- `FALSE_POSITIVE`
- `BLOCKED`

Severity and confidence are separate. A source-confirmed missing check must not be described as a reproduced production exploit.

### 4. Modular sub-task breakdown

#### MAS-03.1 â€” EF Core Data Access, Performance and Query Optimization Audit

**Deliverable:** `docs/improvement/MAS-03.1-AUDIT-EF-v1.1.md`

**Primary read-only targets:**

- `Masarak.Infrastructure/Persistence/Context.cs`
- `Masarak.Infrastructure/Persistence/Migrations/ContextModelSnapshot.cs`
- `Masarak.Infrastructure/Persistence/Repositories/ChatRoomRepository.cs`
- `Masarak.Infrastructure/Persistence/Repositories/ChatMessageRepository.cs`
- `Masarak.Infrastructure/Persistence/Repositories/SessionRepository.cs`
- `Masarak.Infrastructure/Persistence/Repositories/StudentPerformanceRepository.cs`
- `Masarak.Infrastructure/Persistence/Repositories/SubscriptionRepository.cs`
- `Masarak.Infrastructure/Services/ChatService.cs`
- `Masarak.Infrastructure/Services/LessonService.cs`
- `Masarak.Infrastructure/Services/AI/AiAnalyticsService.cs`

| Work item | Exact target | Required analysis |
|---|---|---|
| Room-count N+1 | `Task<IEnumerable<ChatRoomDto>> ChatService.GetMyRoomsAsync(int userId, string role, CancellationToken ct = default)` | Trace role/grade queries, room loading and the per-room `GetCountAsync` loop. Derive command growth as room count increases |
| Multiple collection loading | `LessonService.GetTeacherLessonsAsync(...)`, `GetStudentLessonsAsync(...)`, `GetStudentLessonDetailAsync(...)` | Inspect three collection includes, tracking, filtered includes, DTO counts and row multiplication |
| Chat pagination | `Task<IEnumerable<ChatMessage>> ChatMessageRepository.GetRecentAsync(int chatRoomId, int count, int skip, CancellationToken ct = default)` | Inspect SQL ordering around `Skip`, `Take` and the final chronological ordering; test equal timestamps |
| Schedule conflicts | `Task<bool> SessionRepository.HasConflictAsync(int classId, int teacherId, DateTime start, DateTime end, Guid? excludeSeriesId = null, CancellationToken ct = default)` | Verify server-side `EXISTS`, overlap semantics and index suitability |
| Performance identity | `StudentPerformanceRepository.GetByStudentSubjectClassAsync(...)`, `UpsertAsync(...)` | Compare method naming, predicates and uniqueness on student/subject/year; determine whether class belongs in the business key |
| Analytics materialization | `AiAnalyticsService.BuildStudentSubjectContextAsync(...)` | Inspect collection includes, month filtering, materialization and class/year boundaries |

Document concrete alternatives without applying them.

For room counts, evaluate one grouped aggregate after authorized room IDs are established:

```csharp
var counts = await context.ChatMessages
    .AsNoTracking()
    .Where(m => authorizedRoomIds.Contains(m.ChatRoomId))
    .GroupBy(m => m.ChatRoomId)
    .Select(g => new { RoomId = g.Key, Count = g.Count() })
    .ToDictionaryAsync(x => x.RoomId, x => x.Count, ct);
```

Requirements for this proposed pattern:

- Preserve the soft-delete query filter.
- Preserve room authorization and inactive-room rules.
- Return zero for rooms absent from the aggregate.
- Make count retrieval independent of room count.
- Do not load message bodies to calculate counts.

For lesson reads, compare DTO projection with the current includes. Evaluate `AsSplitQuery` only where retaining entity graph loading is justified. Do not apply `AsNoTracking` to mutation paths indiscriminately.

Expected schedule-overlap predicate:

```sql
WHERE Status <> @cancelled
  AND (ClassId = @classId OR TeacherId = @teacherId)
  AND ScheduledAt < @end
  AND DATEADD(minute, DurationMinutes, ScheduledAt) > @start
```

Verify how the teacher condition is joined through teaching assignments. Adjacent sessions must not conflict.

**Slice acceptance:**

- Query inventory identifies tracking, bounds, terminal operation, collection loading and cancellation behavior.
- Every proposed index references existing model and migration evidence.
- Every performance claim is labeled measured or inferred.
- Database-backed SQL/log checks lacking an approved fixture remain explicitly blocked.
- No schema or query changes are applied.

#### MAS-03.2 â€” Security, Identity and Role-Based Authorization Audit

**Deliverable:** `docs/improvement/MAS-03.2-AUDIT-AUTH-v1.1.md`

**Primary read-only targets:**

- `Masarak.API/Controllers/` â€” all controller source files.
- `Masarak.API/Extensions/ServiceCollectionExtensions.cs`
- `Masarak.API/Extensions/SubscriptionAccessMiddleware.cs`
- `Masarak.API/Extensions/GlobalExceptionMiddleware.cs`
- `Masarak.API/Policies/AppPolicies.cs`
- `Masarak.Domain/Constants/AppRoles.cs`
- `Masarak.Infrastructure/Services/AuthService.cs`
- `Masarak.Infrastructure/Services/JwtService.cs`
- `Masarak.Infrastructure/Services/ProfileService.cs`
- `Masarak.Infrastructure/Services/SubscriptionAccessService.cs`

Build a security matrix with one row per routed action:

```text
HTTP verb; effective route; controller/action signature;
controller authorization; action authorization;
AllowAnonymous override; effective policy;
resource ownership/link check; subscription behavior;
validation; response/error shape; evidence.
```

Account for multiple controllers in `AttendanceController.cs`, `ContentController.cs` and `SecuredControllers.cs`. Multiple authorization attributes combine; an action-level policy does not automatically replace the controller policy.

Required investigations:

1. **JWT validation**
   - `IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)`
   - Verify issuer, audience, signature, lifetime and zero clock skew.
   - Verify `access_token` extraction is confined to `/hubs`.
   - Inspect claim parsing for missing, malformed and inconsistent `userid`, subject and role claims.
   - Inspect `JwtService.GetPrincipalFromExpiredToken(string token)` separately: lifetime bypass must remain confined to refresh processing.

2. **Registration privilege escalation**
   - `Task<AuthResponse> AuthService.RegisterAsync(RegisterRequest request)`
   - Trace anonymous `AuthController.Register` through `RegisterRequest.Role`.
   - Current service resolves the requested role directly from `Roles`.
   - Assess anonymous creation of an Admin profile/token.
   - Proposed invariant: public registration cannot mint administrative authority; the permitted public role set requires explicit product approval.

3. **Refresh rotation**
   - `Task<AuthResponse> AuthService.RefreshTokenAsync(RefreshTokenRequest request)`
   - Inspect pair binding, user binding, expiry, revocation, reuse and concurrent consumption.
   - Distinguish sequential reuse handling from atomic protection against two simultaneous refreshes.

4. **Development endpoint isolation**
   - `DevController.SeedMassive(int teachersPerCategory = 15, int daysToSeed = 180)`
   - `DevController.CleanJunk()`
   - The constructor checks Development, but the controller has no authorization attribute.
   - Record destructive operations and the distinction between constructor failure and endpoint exclusion.
   - **Do not invoke either action.**

5. **Subscription gating**
   - `Task SubscriptionAccessMiddleware.InvokeAsync(HttpContext context)`
   - `Task<bool> SubscriptionAccessService.HasActiveSubscriptionAsync(int userId, CancellationToken ct = default)`
   - Inspect anonymous handling, malformed user IDs, role bypasses and `X-Dev-Bypass-Subscription`.
   - `SubscriptionRepository.GetActiveByUserIdAsync` currently selects by status without checking the current date interval.
   - Proposed active-entitlement predicate: `Status == Active && StartDate <= now && EndDate > now`.
   - Evaluate cache expiration bounded by subscription expiry, alongside activation/cancellation invalidation.

6. **Error disclosure and API compatibility**
   - `SubscriptionController.InitiateCheckout(...)` currently returns exception details and stack trace in a catch block.
   - Inventory all controller error shapes and middleware mappings.
   - Audit `UnauthorizedAccessException` handling and Debug-build disclosure independently of hosting environment.

**Slice acceptance:**

- Every discovered HTTP action has an effective-policy row.
- Every anonymous action has an explicit justification or finding.
- Every ID-bearing protected action identifies its resource authorization check or absence.
- Policy defects and error-contract inconsistencies have separate findings and correction proposals.

#### MAS-03.3 â€” Real-Time Communication and SignalR Security Audit

**Deliverable:** `docs/improvement/MAS-03.3-AUDIT-REALTIME-v1.1.md`

**Primary read-only targets:**

- `Masarak.API/Hubs/ChatHub.cs`
- `Masarak.API/Hubs/NotificationHub.cs`
- `Masarak.API/Hubs/LiveSessionHub.cs`
- `Masarak.API/Services/SignalRNotificationPushService.cs`
- `Masarak.Infrastructure/Services/ChatService.cs`
- `Masarak.Domain/Services/ChatRoomAccessPolicy.cs`
- `MasarkFront/MasarkFront-main/src/app/core/services/signalr.ts`
- `MasarkFront/MasarkFront-main/src/app/core/services/notification-hub.service.ts`
- `MasarkFront/MasarkFront-main/src/app/features/shared/services/live-session.service.ts`

Required checks:

- `ChatHub.JoinRoom(int chatRoomId)`: confirm authorization precedes group membership.
- `ChatHub.SendMessage(int chatRoomId, string content)`: trace persistence authorization and content validation.
- `ChatHub.LeaveRoom(int chatRoomId)`: assess broadcasting `UserLeft` into a group without proving prior membership.
- `ChatService.SendMessageAsync(...)`: compare parent write behavior against the read-only parent policy documented in `ChatRoomAccessPolicy`.
- `NotificationHub.OnConnectedAsync()`: confirm groups derive only from authenticated claims.
- Inspect every public method of `LiveSessionHub`, including:
  - `JoinSession(int sessionId)`
  - `DrawWhiteboard(int sessionId, object drawData)`
  - `ClearWhiteboard(int sessionId)`
  - `ToggleWhiteboard(int sessionId, bool isActive)`
  - `GrantWhiteboardAccess(int sessionId, string targetUserId)`
  - `RevokeWhiteboardAccess(int sessionId, string targetUserId)`

The live-session hub currently lacks resource membership checks. Its teacher check verifies a role, not ownership of the specified session.

Proposed security invariants:

- A caller cannot join, read from or broadcast into another classâ€™s session.
- Whiteboard writes require server-enforced participation and permission.
- Teacher-only controls require ownership of that session.
- Payload shape and size are bounded before broadcast.
- Disconnect/reconnect cannot leave stale participants or revoke another active connection incorrectly.
- Authentication on connection is not treated as resource authorization.

Inspect the static `ConcurrentDictionary<string, List<object>>` for list access races, disconnect cleanup and multi-instance inconsistency.

All three inspected frontend token factories capture a token value. Determine reconnect/refresh behavior and document compatibility implications without editing frontend files.

**Slice acceptance:**

- All three hubs and every client-invokable method are inventoried.
- Each method has authentication, resource authorization, validation and broadcast-recipient evidence.
- Event names and payloads are mapped to frontend consumers.
- Reconnect, permission revocation and multi-instance limitations are documented.

#### MAS-03.4 â€” Asynchronous Messaging and MassTransit/RabbitMQ Contract Audit

**Deliverable:** `docs/improvement/MAS-03.4-AUDIT-MESSAGING-v1.1.md`

**Primary read-only targets:**

- `Masarak.API/Program.cs`
- `Masarak.Domain/Events/DomainEvents.cs`
- `Masarak.Infrastructure/Messaging/PerformanceRecalculationConsumer.cs`
- `Masarak.Infrastructure/Messaging/Phase5Consumers.cs`
- `Masarak.Infrastructure/Messaging/Phase6NotificationConsumers.cs`
- `Masarak.Infrastructure/Services/AssessmentService.cs`
- `Masarak.Infrastructure/Services/NotificationService.cs`
- `Masarak.Infrastructure/Services/ExamAutoExpireJob.cs`
- `Masarak.Infrastructure/Persistence/Repositories/StudentPerformanceRepository.cs`

Create a contract ledger containing every event recordâ€™s exact fields, publishers, registered consumers, commit ordering, cache effects and external effects. Events with no publisher or consumer must remain visible.

Required traces:

```csharp
Task ExamGradedConsumer.Consume(
    ConsumeContext<ExamFullyGradedEvent> context)

Task AssignmentGradedConsumer.Consume(
    ConsumeContext<AssignmentGradedEvent> context)

Task PerformanceRecalculatedAiConsumer.Consume(
    ConsumeContext<PerformanceRecalculatedEvent> context)

Task PerformanceRecalculator.RecalculateForStudentAsync(
    Context context,
    IStudentPerformanceRepository performanceRepo,
    int studentUserId,
    int subjectId,
    int classId,
    string academicYear,
    CancellationToken ct)
```

Required investigations:

- Confirm the active in-memory transport and absence/presence of explicit retry, redelivery, inbox and outbox configuration.
- Trace `AssessmentService.SubmitExamAsync(...)`, which publishes a grading event before the repository update.
- Assess duplicate notification persistence and pushes on redelivery.
- Inspect AI consumer exception handling: logged failures may complete consumption successfully.
- Compare hard-coded `"2026-2027"` and `2026` with actual academic-year contracts.
- Check whether recalculation predicates isolate class and academic year.
- Compare normal exam completion with `ExamAutoExpireJob.ProcessExpiredExamsAsync(CancellationToken ct)`, including event publication.
- Trace Redis invalidation keys:
  - `weakness:{studentUserId}:{subjectId}`
  - `recommendations:{studentUserId}:{subjectId}`

Provide a separate, unimplemented RabbitMQ transition proposal specifying:

- Required package/configuration changes.
- Queue names derived from the actual consumer inventory.
- Durability and deployment assumptions.
- Proposed bounded retries, such as 1, 5 and 15 seconds for transient failures.
- Permanent validation failures routed to faults without endless retry.
- Transactional outbox and consumer deduplication options.
- Candidate idempotency keys and limitations.
- Schema impact, rollout compatibility and rollback behavior.

Candidate business keys must be validated against legitimate repeat operations. An exam ID alone cannot safely deduplicate every future regrading event.

**Slice acceptance:**

- Every declared event and all 11 registered consumers are accounted for.
- Each side-effecting consumer has a duplicate-delivery assessment.
- Transport defaults are distinguished from explicitly configured behavior.
- RabbitMQ and schema changes remain proposals requiring separate approval.

#### MAS-03.5 â€” Third-Party Integrations Posture Audit

**Deliverable:** `docs/improvement/MAS-03.5-AUDIT-INTEGRATIONS-v1.1.md`

**Primary read-only targets:**

- `Masarak.API/Controllers/SubscriptionController.cs`
- `Masarak.API/Controllers/SessionTeacherController.cs`
- `Masarak.API/Controllers/StudentAcademicController.cs`
- `Masarak.API/Controllers/SecuredControllers.cs`
- `Masarak.Infrastructure/Services/StripeService.cs`
- `Masarak.Infrastructure/Services/SubscriptionService.cs`
- `Masarak.Infrastructure/Services/AgoraTokenService.cs`
- `Masarak.Infrastructure/Services/SessionService.cs`
- `Masarak.Infrastructure/Services/AI/AiProviders.cs`
- `Masarak.Infrastructure/Services/AI/AiAnalyticsService.cs`
- `Masarak.Infrastructure/Configurations/StripeSettings.cs`

**Stripe**

Inspect:

```csharp
Task<IActionResult> SubscriptionController.Webhook()

Task<IActionResult> SubscriptionController.VerifyCheckoutSession(
    string sessionId, CancellationToken ct)

bool StripeService.ValidateWebhookSignature(
    string payload, string signature)

Stripe.Event StripeService.ParseWebhookEvent(
    string payload, string signature)

Task SubscriptionService.HandleStripeWebhookAsync(
    string payload, string signature, CancellationToken ct = default)

Task<bool> SubscriptionService.VerifyCheckoutSessionAsync(
    string sessionId, CancellationToken ct = default)
```

Source evidence already establishes:

- Webhook verification uses `EventUtility.ConstructEvent`; do not report signature verification as missing.
- `/api/subscriptions/verify` has no authorization attribute or authorized controller.
- `VerifyCheckoutSessionAsync` treats `mock_session_` identifiers as paid without an environment check.
- Its `StripeException` catch also sets `isPaid = true` without an environment check.
- Subscription activation and payment insertion use separate repository calls.

Required invariants:

- Invalid signatures cannot reach persistence.
- API/network failures cannot establish payment success.
- Mock payments cannot activate entitlements outside explicitly controlled development behavior.
- Signed event identity, payment state, amount/currency and subscription association are validated.
- Duplicate or concurrent deliveries cannot create duplicate payments or partial activation.
- Client redirect URLs do not authorize payment or entitlement changes.

**Agora**

Inspect:

```csharp
IActionResult SessionTeacherController.GetAgoraToken(int id)

IActionResult StudentAcademicController.GetAgoraToken(int id)

string AgoraTokenService.GenerateRtcToken(
    string channelName,
    string uid,
    string role = "publisher",
    int expireTimeInSeconds = 3600)
```

The controller actions currently mint tokens without checking session ownership/enrollment. The generator accepts `uid` but does not pass it to the invoked builder overload.

Required analysis:

- Determine the binding supported by the installed package; do not assume the token is user-bound.
- Specify session existence, participation, entitlement, status and time-window checks.
- Compare teacher publisher and student privileges.
- Define bounded positive expiry and channel binding.
- Do not recommend reusing `SessionService.GetStudentSessionByIdAsync` as an authorization check without correcting its current lack of enrollment validation.

**Credentials, AI and Redis**

- Map configuration key names to their consumers; redact all values.
- Trace student data and question/answer material passed into AI context construction.
- Inspect provider timeout, cancellation, error handling and logging.
- Verify authorization occurs before cached parent-report retrieval.
- Inspect Redis absence/failure behavior and the distinction between memory fallback configuration and runtime Redis failure.

**Slice acceptance:**

- Both payment confirmation paths and all token issuance paths are traced.
- Each bypass or missing authorization check has a concrete fixture and proposed correction.
- No real payment, RTC, AI, email or cache operation is performed.

#### MAS-03.6 â€” Business Logic Invariants and Compiler Warning Remediation Plan

**Deliverable:** `docs/improvement/MAS-03.6-AUDIT-INVARIANTS-v1.1.md`

**Primary read-only targets:**

- `Masarak.Infrastructure/Services/LessonService.cs`
- `Masarak.Infrastructure/Services/AI/AiAnalyticsService.cs`
- `Masarak.API/Controllers/TeacherDashboardController.cs`
- `Masarak.Infrastructure/Services/AssessmentService.cs`
- `Masarak.Infrastructure/Services/AttendanceService.cs`
- `Masarak.Infrastructure/Services/ExamAutoExpireJob.cs`
- `Masarak.Infrastructure/Services/SubscriptionExpiryJob.cs`
- `Masarak.Domain/Entities/StudentExam.cs`
- `Masarak.Domain/Entities/StudentAnswer.cs`
- `Masarak.Domain/Entities/Submission.cs`
- `Masarak.Domain/Services/AutoGradingService.cs`
- `Masarak.Domain/Services/ExamTimerEnforcer.cs`
- `Masarak.Domain/Services/AttendanceWindowChecker.cs`
- `Masarak.Domain/Services/ScheduleConflictChecker.cs`
- `Masarak.Domain/ValueObjects/Money.cs`
- `Masarak.Domain/ValueObjects/TimeSlot.cs`
- `Masarak.Infrastructure/Persistence/Migrations/20260621105831_academiccore.cs`

**Warning analysis**

| Warning | Target | Required disposition |
|---|---|---|
| CS8602 | `LessonService.DetachContentFromLessonAsync`, `DetachExamFromLessonAsync`, `DetachAssignmentFromLessonAsync` | Distinguish nullable `ThenInclude` expressions from runtime dereferences; preserve no-op and ownership semantics |
| CS8602 | `AiAnalyticsService.BuildStudentSubjectContextAsync(...)` | Inspect nullable lesson navigation and LINQ narrowing; evaluate `OfType<Lesson>()` for the nullable lesson sequence |
| CS1998 | `Task<IActionResult> TeacherDashboardController.GetPerformanceChart(CancellationToken ct)` and `GetAttendanceChart(CancellationToken ct)` | Propose synchronous actions or compatible completed tasks; do not introduce `Task.Run` |
| CS8981 | Migration class `academiccore` | Record generated migration naming; no rename, suppression or regeneration |

Compiler warnings are diagnostic evidence, not proof of a runtime defect. No `!`, `NoWarn` or nullable-disable change is authorized.

**Business invariant analysis**

- `StudentExam.Begin(int examId, int studentId, int durationMinutes)` and `ExamTimerEnforcer.IsWithinTimeWindow(StudentExam attempt)`:
  - Compare local-time creation/checks with UTC background expiry.
  - Define exact expiry boundary and positive-duration requirements.
- `AssessmentService.StartExamAttemptAsync(...)`:
  - The exam start/end check is commented out.
  - Verify enrollment and subject authorization.
- `AssessmentService.SaveAnswerAsync(...)`:
  - Verify the supplied question belongs to the attemptâ€™s exam.
  - Assess save/submit races and post-submission immutability.
- `AssessmentService.SubmitExamAsync(...)`:
  - Compare manual submission, late submission and automatic expiry behavior.
- `AutoGradingService.Grade(Question question, StudentAnswer answer)`:
  - Test actual trim/case normalization; do not assume punctuation normalization from comments.
- `StudentAnswer.ManualGrade(decimal marks, string? feedback)` and `Submission.Grade(decimal marks, string? feedback)`:
  - Trace enforcement of `0 <= marks <= maximum`.
- `AttendanceService.RecordAttendanceAsync(...)`:
  - Sequential idempotency does not establish concurrent idempotency.
  - Inspect behavior when a pre-existing record is Absent rather than Present.
- `LessonService.ReorderLessonsAsync(...)`:
  - Verify the requested IDs form an exact permutation, including duplicates and foreign IDs.
- `SubscriptionExpiryJob`:
  - Its class exists, but no registration was found in the inspected startup/DI files.
  - Reconcile that observation with status-only entitlement checks.
- `Money` and `TimeSlot`:
  - Identify which callers enforce currency, nonnegative amounts and positive duration.

**Slice acceptance:**

- Every distinct compiler diagnostic has an evidence-backed disposition.
- Every invariant has its enforcing method or a finding identifying the missing guard.
- Proposed warning fixes and business corrections are independently approvable follow-ups.
- No C# or migration file is changed.

### Allowed Files:

Only these exact paths may be created or modified after approval:

| Path | Purpose |
|---|---|
| `docs/improvement/MAS-03.1-AUDIT-EF-v1.1.md` | Data-access audit |
| `docs/improvement/MAS-03.2-AUDIT-AUTH-v1.1.md` | Endpoint and identity audit |
| `docs/improvement/MAS-03.3-AUDIT-REALTIME-v1.1.md` | SignalR audit |
| `docs/improvement/MAS-03.4-AUDIT-MESSAGING-v1.1.md` | Event-contract audit |
| `docs/improvement/MAS-03.5-AUDIT-INTEGRATIONS-v1.1.md` | Integration audit |
| `docs/improvement/MAS-03.6-AUDIT-INVARIANTS-v1.1.md` | Business invariants and warning dispositions |
| `docs/improvement/MAS-03-TEST-PLAN-v1.1.md` | Fixtures, cases, execution results and limitations |
| `docs/improvement/MAS-03-EVIDENCE-v1.1.json` | Machine-readable evidence register |
| `scripts/audit/Test-Mas03Audit.ps1` | Read-only artifact validation and in-memory self-tests |
| `docs/improvement/MAS-03-IMPLEMENTATION-v1.0.md` | Existing runnerâ€™s generated parent-task completion report |

For a partial approval, only its slice report and the shared artifacts are writable. The final path is runner-owned; Antigravity must not overwrite it.

**Excluded:** production C#, migrations, project/solution files, frontend files, configuration, dependencies, workflow scripts, existing discovery/master documents and other documentation paths.

Build-generated `bin`/`obj` output is a validation side effect, not permission to edit generated files manually.

### 5. Inspection methodology and audit tooling

1. Read discovery/master documents first; inspect targeted source and follow actual call chains.
2. Record commit, branch, SDK, dirty baseline and inspected-file hashes.
3. Use SDK compiler diagnostics and existing .NET analyzers without adding packages.
4. Build the endpoint, query, event and invariant inventories.
5. Inspect existing sanitized EF logs only if supplied. Do not start the API to obtain logs.
6. Require approved isolated infrastructure before executing database/provider scenarios.

`Program.cs` runs `MigrateAsync` and seeders during startup. Therefore `dotnet run`, default startup-based integration hosts and migration commands are excluded from this audit.

The proposed PowerShell script must:

- Support `-Mode SelfTest` and `-Mode Validate`.
- Support `-Slice MAS-03.1` through `MAS-03.6`, or `All`.
- Read source and evidence only; never write files or invoke integrations.
- Use PowerShell 5.1-compatible built-ins; `rg` and `pwsh` are unavailable locally.
- Validate evidence IDs, required fields, source locations, hashes, report references, slice completeness and inventory reconciliation.
- Reject unresolved inventory ambiguity in a completed slice.
- Treat text searches as discovery aids; require manual reconciliation of attributes, classes and effective authorization.
- Exit nonzero for malformed/incomplete audit artifacts.
- Allow correctly documented application defects without misreporting them as application passes.

The evidence register must contain:

```text
schemaVersion; repository; approvalScope; inspectedFiles;
inventory; subtasks; findings; checks; gates; limitations.
```

Each check must record expected behavior, actual evidence, execution method, result, related finding and any blocker. Results must distinguish `PASS_STATIC`, `FAIL_CONFIRMED`, `BLOCKED_RUNTIME`, `NOT_RUN` and `NOT_APPLICABLE`.

### Gate Commands:

Run from:

```text
D:\ITI\MVC\final project\Masarak\Masarak
```

Each applicable command must exit **0**. Record the command, timestamp, SDK, exit code and sanitized output.

**Required solution gate:**

```powershell
dotnet build Masarak.slnx --no-incremental
```

**Required analyzer gate:**

```powershell
dotnet build Masarak.slnx --no-incremental -p:EnableNETAnalyzers=true -p:RunAnalyzers=true -p:AnalysisLevel=9.0
```

**Required audit-tool self-test:**

```powershell
powershell.exe -NoProfile -File scripts/audit/Test-Mas03Audit.ps1 -Mode SelfTest
```

**Required evidence gate for a partial delivery, using its approved ID:**

```powershell
powershell.exe -NoProfile -File scripts/audit/Test-Mas03Audit.ps1 -Mode Validate -EvidencePath docs/improvement/MAS-03-EVIDENCE-v1.1.json -Slice MAS-03.1
```

**Required evidence gate for complete MAS-03 delivery:**

```powershell
powershell.exe -NoProfile -File scripts/audit/Test-Mas03Audit.ps1 -Mode Validate -EvidencePath docs/improvement/MAS-03-EVIDENCE-v1.1.json -Slice All
```

**Additional production-scope guard for the currently clean production paths:**

```powershell
git diff --exit-code -- Masarak.slnx Masarak.API Masarak.Application Masarak.Domain Masarak.Infrastructure MasarkFront
```

This Git command does not detect untracked additions. Independently compare full tracked/untracked inventories and pre-existing dirty-file hashes against the pre-dispatch baseline.

The existing runnerâ€™s `Check-ScopeCompliance` broadly exempts `docs/improvement` and compares status lines. Consequently, runner success alone cannot establish compliance with this exact allowlist.

Do not use `-warnaserror` to force prohibited remediation. Reconcile normal-build warnings separately from additional analyzer findings.

### 6. Overall acceptance criteria

MAS-03 is accepted when:

1. All approved slices have their exact deliverables and evidence entries.
2. All routed actions, three hubs, declared events and registered consumers are reconciled against current source.
3. Findings contain reproducible triggers, precise locations, expected invariants and bounded correction proposals.
4. Every required static check is completed; deferred runtime checks state prerequisites and limitations.
5. Build, analyzer and artifact gates exit 0.
6. No application vulnerability is labeled fixed.
7. No unit-test coverage percentage is presented as measured without a coverage run.
8. No production source, schema, dependency, configuration or integration contract changes occur.
9. Existing dirty/untracked work is preserved.
10. Codex independently reviews evidence and scope; the developer retains approval authority.

## TEST PLAN

### Fixtures

These are synthetic specifications. They do not authorize seeding the existing database.

| Fixture | Definition |
|---|---|
| `F-IDENTITY` | Admin A; Teachers T1/T2; Students S1/S2; Parents P1/P2. Distinct user IDs and profile IDs to expose identity confusion |
| `F-ACADEMIC` | Classes C1/C2; subjects X/Y. T1 owns C1/X; T2 owns C2/X. S1 actively enrolled in C1; S2 in C2. P1 linked only to S1 |
| `F-ENTITLEMENT` | Pending, active, future-starting, expired-by-time-but-Active-status, cancelled and subject-restricted subscriptions |
| `F-TIME` | Fixed UTC instant; 60-minute session; attendance boundaries at startâˆ’15 and end+15 minutes; exam expiry at a fixed instant |
| `F-ASSESSMENT` | Published/draft/closed exams; correct/incorrect MCQ; essay; unanswered essay; foreign question; submitted and expired attempts |
| `F-LESSON` | Lesson with no optional link; published/unpublished lessons; active/inactive content; reorder lists with duplicates and foreign IDs |
| `F-QUERY` | 1/10/100 authorized rooms; zero-message rooms; deleted messages; equal timestamps; lessons with several children per collection |
| `F-PAYMENT` | Synthetic checkout event; bad/missing signature; duplicate event; unpaid checkout; mocked Stripe exception; mock session identifier |
| `F-MESSAGE` | Identical event delivered twice and concurrently; database failure before/after commit; AI failure; cancellation |
| `F-ARTIFACT` | In-memory valid/invalid evidence objects, duplicate IDs, missing references, stale hashes, omitted endpoint and ambiguous attributes |

No real student data, provider credentials, payment sessions or production tokens may be used.

### Backend inspection and test cases

â€œFuture harnessâ€ means execution requires separate harness/infrastructure approval. Static checks remain executable within this scope.

| Check ID | Target project, class and method | Scenario / fixture | Expected invariant | Risk | Verification |
|---|---|---|---|---|---|
| TC-BACK-EF-01 | Infrastructure â€” `ChatService.GetMyRoomsAsync(...)` | `F-QUERY`, increasing room count | Count retrieval should use a bounded number of queries; document current per-room growth | Medium | Inspection; future SQL command-count harness |
| TC-BACK-EF-02 | Infrastructure â€” `LessonService.GetTeacherLessonsAsync(...)` | Several children in each included collection | No unmeasured claim of acceptable row multiplication; projection/split-query tradeoff documented | Medium | Inspection; future SQL/log comparison |
| TC-BACK-EF-03 | Infrastructure â€” `ChatMessageRepository.GetRecentAsync(...)` | Equal timestamps; consecutive pages | Stable pagination without duplicates/omissions; deleted messages excluded | Medium | Inspection; future SQL Server harness |
| TC-BACK-EF-04 | Infrastructure â€” `SessionRepository.HasConflictAsync(...)` | Adjacent, overlapping, cancelled and excluded-series sessions | Server-side existence check; correct overlap boundaries | High | Inspection; future SQL translation/fixture test |
| TC-BACK-EF-05 | Infrastructure â€” `Context.OnModelCreating(...)` | Assessment/attendance uniqueness | Model and migration constraints match stated business keys | High | Model/snapshot/migration inspection |
| TC-BACK-EF-06 | Infrastructure â€” `StudentPerformanceRepository.UpsertAsync(...)` | Same student/subject across class/year changes | Identity and aggregate scope are explicit; concurrent insertion risk assessed | High | Inspection; future concurrent SQL test |
| TC-BACK-AUTH-01 | API â€” `ServiceCollectionExtensions.AddJwtAuthentication(...)` | Expired, wrong issuer/audience/key tokens | Protected endpoints reject invalid credentials | Critical | Inspection; future authentication harness |
| TC-BACK-AUTH-02 | API â€” all routed actions | Anonymous and all four roles | Effective authorization is recorded for every action | Critical | Complete endpoint matrix review |
| TC-BACK-AUTH-03 | Infrastructure â€” `AuthService.RegisterAsync(RegisterRequest)` | Anonymous request with `Role = Admin` | Public registration cannot grant administrative authority | Critical | Source trace; future isolated service test |
| TC-BACK-AUTH-04 | Infrastructure â€” `AuthService.RefreshTokenAsync(...)` | Reuse and simultaneous refresh | Pair/user checks hold; token rotation cannot issue two valid replacements unintentionally | High | Inspection; future concurrency harness |
| TC-BACK-AUTH-05 | API â€” `DevController` constructor and actions | Development versus non-Development | Destructive development tools are appropriately isolated and authorized | Critical | Static inspection only; never call destructive actions |
| TC-BACK-AUTH-06 | API â€” `SubscriptionAccessMiddleware.InvokeAsync(...)` | Missing user ID, role bypasses, dev header | Malformed identity cannot bypass protected entitlement checks | High | Branch analysis; future middleware harness |
| TC-BACK-AUTH-07 | Infrastructure â€” `SubscriptionRepository.GetActiveByUserIdAsync(...)` | Expired-by-time Active row | Entitlement follows the approved date interval | High | Predicate inspection; future SQL fixture |
| TC-BACK-AUTH-08 | Infrastructure â€” `SubscriptionAccessService.HasActiveSubscriptionAsync(...)` | Expiry/cancellation during cached period | Cache cannot extend authorization beyond its allowed validity | High | Inspection; future fake-cache test |
| TC-BACK-AUTH-09 | Infrastructure â€” `AiAnalyticsService.GetParentReportAsync(...)` | P2 requests P1â€™s cached child report | Link/entitlement authorization occurs before cache return | Critical | Source trace; future service harness |
| TC-BACK-AUTH-10 | API â€” `SubscriptionController.InitiateCheckout(...)`, `GlobalExceptionMiddleware.InvokeAsync(...)` | Internal exception | Client response excludes stack trace and sensitive internals | High | Catch-path and build-configuration inspection |
| TC-BACK-HUB-01 | API â€” all three hub classes | Anonymous connection | Authentication required on every hub | High | Attribute/mapping inspection |
| TC-BACK-HUB-02 | API â€” `ChatHub.JoinRoom(int)` | S1 joins C2 grade room | Authorization precedes group addition | High | Call-chain inspection; future hub harness |
| TC-BACK-HUB-03 | Infrastructure â€” `ChatService.SendMessageAsync(...)` | Parent writer; whitespace; 1,000/1,001 characters | Approved parent read-only policy and content limits enforced | High | Domain/service comparison; future boundary tests |
| TC-BACK-HUB-04 | API â€” `LiveSessionHub.JoinSession(int)` | S1 supplies C2 session ID | No cross-class participation or roster disclosure | Critical | Source inspection; future hub harness |
| TC-BACK-HUB-05 | API â€” whiteboard methods | Nonmember; unrelated teacher; revoked participant | Resource membership and permissions enforced before broadcast | High | Method-by-method inspection |
| TC-BACK-HUB-06 | API â€” live-session participant tracker | Concurrent joins, reconnect and disconnect | Thread-safe enumeration, correct connection accounting and cleanup | Medium | Concurrency analysis; future harness |
| TC-BACK-HUB-07 | Frontend â€” three inspected connection services | Token refresh followed by reconnect | Current token is used; stale closure behavior documented | High | Client/server contract inspection |
| TC-BACK-MSG-01 | API â€” MassTransit registration | Transport and consumer inventory | Actual transport and all registrations recorded accurately | High | Static configuration inventory |
| TC-BACK-MSG-02 | Infrastructure â€” `AssessmentService.SubmitExamAsync(...)` | Failure between publication and commit | Event delivery cannot announce uncommitted grading | High | Commit-order inspection; future fault injection |
| TC-BACK-MSG-03 | Infrastructure â€” notification consumersâ€™ `Consume(...)` | Duplicate/concurrent delivery | Duplicate side effects have an explicit prevention or limitation finding | High | Inspection; future consumer harness |
| TC-BACK-MSG-04 | Infrastructure â€” `PerformanceRecalculatedAiConsumer.Consume(...)` | AI/cache failure and cancellation | Retry/fault behavior is deliberate; cancellation is not silently converted to success | High | Exception-flow inspection |
| TC-BACK-MSG-05 | Infrastructure â€” `PerformanceRecalculator.RecalculateForStudentAsync(...)` | Historical grades in another class/year | Recalculation includes only the intended scope | High | Predicate inspection; future data fixture |
| TC-BACK-STRIPE-01 | Infrastructure â€” `ValidateWebhookSignature`, `HandleStripeWebhookAsync` | Missing/bad signature; altered payload | No mutation before successful signature validation | Critical | Source trace; future local signed-fixture harness |
| TC-BACK-STRIPE-02 | Infrastructure â€” `VerifyCheckoutSessionAsync(...)` | Stripe exception; mock ID outside Development | Verification fails closed; no paid entitlement created | Critical | Confirmed branch inspection; future mocked failure test |
| TC-BACK-STRIPE-03 | Infrastructure â€” `HandleStripeWebhookAsync(...)` | Duplicate/concurrent checkout event | One consistent activation/payment outcome | High | Transaction/constraint inspection; future concurrent SQL test |
| TC-BACK-STRIPE-04 | Infrastructure â€” checkout event handling | Unpaid/mismatched metadata or amount | Server validates authoritative payment/subscription association | High | Field-use inspection; future synthetic-event tests |
| TC-BACK-AGORA-01 | API â€” both `GetAgoraToken(int)` actions | Foreign/nonexistent/cancelled session | Token issuance requires valid resource access | Critical | Source trace; future controller harness |
| TC-BACK-AGORA-02 | Infrastructure â€” `GenerateRtcToken(...)` | Different users, channels, roles and invalid expiry | Actual SDK identity binding and bounded expiry documented | High | Installed-package/code inspection; future offline token test |
| TC-BACK-AI-01 | Infrastructure â€” `BuildStudentSubjectContextAsync(...)`, provider `CompleteAsync(...)` | Synthetic learner/question data | Data disclosure, cancellation, timeout and logging posture documented | High | Static data-flow review; no provider calls |
| TC-BACK-NULL-01 | Infrastructure â€” three lesson detach methods | Missing entity; entity without lesson | Correct not-found/no-op/ownership behavior survives proposed warning correction | Medium | Roslyn diagnostics and control-flow inspection |
| TC-BACK-NULL-02 | Infrastructure â€” `BuildStudentSubjectContextAsync(...)` | Exam with no lesson | Nullable navigation handled without suppression or invented data | Medium | Roslyn diagnostics; LINQ inspection |
| TC-BACK-ASYNC-01 | API â€” dashboard chart methods | Existing responses | Async-warning proposal preserves routes, authorization and response JSON | Low | Roslyn plus DTO inspection |
| TC-BACK-DOM-01 | Domain â€” `AutoGradingService.Grade(...)`, `StudentAnswer.AutoGrade(...)` | Correct, incorrect, missing and normalized answers | Awarded marks match actual documented normalization | High | Inspection; future pure-domain tests |
| TC-BACK-DOM-02 | Domain â€” `ManualGrade(...)`, `Submission.Grade(...)` | âˆ’1, zero, maximum, maximum+1 marks | Score bounds enforced somewhere in the complete call path | High | Domain/service/DTO trace |
| TC-BACK-DOM-03 | Infrastructure â€” `StartExamAttemptAsync(...)` | Foreign class; before/after exam window | Enrollment and approved timing rules enforced | High | Source trace; future service tests |
| TC-BACK-DOM-04 | Infrastructure â€” `SaveAnswerAsync(...)` | Foreign question; save racing submit | Only this examâ€™s questions accepted; submitted answers immutable | High | Inspection; future concurrent harness |
| TC-BACK-DOM-05 | Domain/background job â€” attempt timer and expiry | Exact expiry; local/UTC difference; unanswered essay | Consistent timing and grading transitions across both submission paths | High | Cross-path inspection; future boundary tests |
| TC-BACK-DOM-06 | Infrastructure â€” `RecordAttendanceAsync(...)` | Repeated joins; existing Absent; simultaneous requests | One valid attendance record and deliberate status transition | High | Constraint/branch review; future concurrency test |
| TC-BACK-DOM-07 | Infrastructure â€” `ReorderLessonsAsync(...)` | Duplicate, omitted and foreign IDs | Requested order is an exact permutation of owned lessons | Medium | Validation inspection |
| TC-BACK-TOOL-01 | Audit script â€” `SelfTest` mode | `F-ARTIFACT` | Valid evidence accepted; malformed/incomplete evidence rejected | Medium | Executable in-memory tests |
| TC-BACK-SCOPE-01 | Complete workspace | Baseline versus final inventory | Only exact approved paths differ; existing work preserved | High | Independent Git/status/hash review |

### Execution and acceptance rules

- Run the gate commands after the approved sliceâ€™s artifacts are ready.
- Required static cases must have evidence and a completed disposition.
- Runtime cases must be marked blocked or not run until their prerequisites are approved.
- A confirmed failed business invariant produces a finding; it does not justify changing C#.
- Audit gates validate deliverable quality. They do not certify application security.
- Future SQL tests must use SQL Server for translation, constraints and concurrency; an EF in-memory substitute cannot establish those properties.
- Runtime HTTP/hub tests require a deliberately isolated host that prevents startup migration/seeding and blocks external providers.

### Failure recovery

| Failure | Required response |
|---|---|
| Build or restore failure | Record exit code and sanitized output; identify environment versus source cause. Do not edit project files or install packages |
| Warning-count mismatch | Deduplicate by diagnostic/location and explain the supplied-nine-versus-ten discrepancy |
| Missing database, logs or harness | Continue independent static work; record the exact blocked verification and prerequisite |
| Evidence-validator failure | Correct only approved reports/evidence/script, then rerun affected gates |
| Out-of-scope change detected | Stop and report exact paths. Preserve unrelated work; do not reset, clean or discard files |
| Unexpected endpoint/event inventory | Reconcile against current source; do not silently omit or force the historical count |
| Critical finding | Report immediately with evidence; continue only authorized audit work |
| Scope expansion needed | Produce a bounded follow-up proposal identifying additional files and tests; await separate approval |
| Accidental sensitive output | Do not copy it into reports; redact retained artifacts and report the exposure without repeating the value |

## ANTIGRAVITY BRIEF

> The following is the self-contained brief for the local runner. It is a proposed dispatch artifact; Antigravity has not been invoked.

```text
TASK: MAS-03 â€” Backend Architecture and Business Logic Audit v1.1

REPOSITORY
D:\ITI\MVC\final project\Masarak\Masarak

ROLE
Act as the sole implementer of an approved documentation/read-only-tooling
audit. Codex is the read-only reviewer. Execute only the developer-approved
MAS-03 slices. Full-plan approval authorizes all six audit slices.
A named-slice approval authorizes only that slice and shared artifacts.
Stop when the approved scope is complete.

AUTHORIZATION
Do not begin file modifications without explicit developer approval.
Do not interpret this brief itself as approval.
Do not spawn another implementer or delegate repository data elsewhere.
Do not commit, push, merge, rebase, switch branches or discard existing work.

READ FIRST
AGENTS.md
docs/improvement/MAS-00-Discovery-v1.0.md
docs/improvement/MASTER_PLAN-v1.0.md, especially Phase MAS-03

VERIFIED BASELINE
- Four net9.0 projects in Masarak.slnx; no test project in the solution.
- Installed SDK during planning: 9.0.318.
- DbContext: Masarak.Infrastructure/Persistence/Context.cs, class Context.
- Concrete services primarily reside in Masarak.Infrastructure/Services.
- Stripe implementation: StripeService plus SubscriptionService.
- Webhook: POST /api/subscriptions/webhook.
- MassTransit registration uses UsingInMemory, with 11 registered consumers.
- 28 controller files and 180 HTTP attribute occurrences were observed.
  Reconcile actual routed actions; do not treat file count as class count.
- Three hubs: /hubs/chat, /hubs/notifications, /hubs/live-session.
- Supplied build succeeded, but listed warning locations total nine,
  despite a stated total of ten. Reconcile actual distinct diagnostics.
- Program.cs performs database migrations and seeding during startup.
  Do not start the API or a default startup-based integration host.
- rg and pwsh were unavailable; use PowerShell 5.1-compatible tools.

EXACT ALLOWED FILES
docs/improvement/MAS-03.1-AUDIT-EF-v1.1.md
docs/improvement/MAS-03.2-AUDIT-AUTH-v1.1.md
docs/improvement/MAS-03.3-AUDIT-REALTIME-v1.1.md
docs/improvement/MAS-03.4-AUDIT-MESSAGING-v1.1.md
docs/improvement/MAS-03.5-AUDIT-INTEGRATIONS-v1.1.md
docs/improvement/MAS-03.6-AUDIT-INVARIANTS-v1.1.md
docs/improvement/MAS-03-TEST-PLAN-v1.1.md
docs/improvement/MAS-03-EVIDENCE-v1.1.json
scripts/audit/Test-Mas03Audit.ps1
docs/improvement/MAS-03-IMPLEMENTATION-v1.0.md

The last file is runner-owned: do not overwrite it.
For partial approval, write only its slice report and shared artifacts.
No broad directory write permission is granted.

FORBIDDEN
No production C#, migration, frontend, project/solution, dependency,
configuration, workflow-script or existing discovery/master-plan edits.
No database migrations, seeders, destructive endpoints or Docker changes.
No .env, user-secret or credential-value inspection.
No actual Stripe, Agora, AI, email, RabbitMQ or Redis operations.
No runtime claim without an executed test and recorded evidence.
Build-generated bin/obj output is permitted as a gate side effect.

BASELINE AND SCOPE
Before edits, obtain the runner/reviewer's independent baseline:
commit, branch, full tracked/untracked status, existing dirty-file
fingerprints and non-secret source fingerprints.
Preserve pre-existing .gitignore changes and untracked work.

The current runner broadly exempts docs/improvement and compares status
lines. Its scope result is insufficient. Require independent comparison
against the exact allowlist, including changes to already dirty files.
Do not modify the runner to address this within MAS-03.

SHARED ARTIFACTS
Create/update the test plan and machine-readable evidence register.
Evidence keys:
schemaVersion, repository, approvalScope, inspectedFiles, inventory,
subtasks, findings, checks, gates, limitations.

Each finding:
ID, slice, severity, verification state, file:line,
class/method signature, fixture/trigger, observed path,
expected invariant, impact, proposed correction,
compatibility/schema impact, verification and follow-up acceptance.

Verification states:
CONFIRMED_STATIC, CONFIRMED_RUNTIME, HYPOTHESIS, FALSE_POSITIVE, BLOCKED.

Check results:
PASS_STATIC, FAIL_CONFIRMED, BLOCKED_RUNTIME, NOT_RUN, NOT_APPLICABLE.

Do not label code-confirmed gaps as reproduced production exploits.
Do not label the application secure because audit gates pass.

MAS-03.1 â€” EF
Inspect Context and its snapshot/migrations, ChatService,
ChatRoomRepository, ChatMessageRepository, LessonService,
SessionRepository, StudentPerformanceRepository, SubscriptionRepository
and AiAnalyticsService.

Trace:
- ChatService.GetMyRoomsAsync(int userId, string role,
  CancellationToken ct = default): per-room count N+1.
- LessonService teacher/student listing and detail: multiple collection
  includes, filtered includes, tracking and DTO counts.
- ChatMessageRepository.GetRecentAsync(int chatRoomId, int count,
  int skip, CancellationToken ct = default): stable paged ordering.
- SessionRepository.HasConflictAsync(int classId, int teacherId,
  DateTime start, DateTime end, Guid? excludeSeriesId = null,
  CancellationToken ct = default): server-side overlap EXISTS.
- StudentPerformanceRepository key predicates versus the unique
  student/subject/year model key.
- AiAnalyticsService.BuildStudentSubjectContextAsync: collection
  loading, month predicates and academic scope.

Propose grouped message counts over authorized room IDs:
Where(ids.Contains(m.ChatRoomId)).GroupBy(m => m.ChatRoomId)
.Select(g => new { RoomId = g.Key, Count = g.Count() }).
Preserve soft-delete filtering and zero-message rooms.
Compare projections, AsNoTracking on read paths and justified split queries.
Document measured versus inferred performance. Do not change queries/indexes.

MAS-03.2 â€” AUTH
Inventory every routed action in Masarak.API/Controllers.
Include effective class/action authorization, AllowAnonymous,
resource ownership/link checks, subscription behavior and error shape.
Handle multiple controller classes per file and combined policies.

Inspect:
- ServiceCollectionExtensions.AddJwtAuthentication:
  issuer/audience/signature/lifetime, zero skew, hubs-only query token.
- JwtService.GetPrincipalFromExpiredToken(string token):
  refresh-only lifetime bypass and algorithm validation.
- AuthService.RegisterAsync(RegisterRequest request):
  public requested-role resolution, including Admin escalation.
- AuthService.RefreshTokenAsync(RefreshTokenRequest request):
  pair/user binding, reuse and concurrent rotation.
- DevController constructor, SeedMassive and CleanJunk:
  environment isolation and missing authorization; never invoke them.
- SubscriptionAccessMiddleware.InvokeAsync:
  malformed IDs, role bypasses and development bypass header.
- SubscriptionRepository.GetActiveByUserIdAsync:
  status-only query versus StartDate/EndDate entitlement.
- SubscriptionAccessService:
  ten-minute cache validity and invalidation.
- SubscriptionController.InitiateCheckout:
  exception and stack-trace disclosure.
- GlobalExceptionMiddleware:
  authorization exception mappings and Debug disclosure.
Trace parent/student resource checks through services, including cache hits.

MAS-03.3 â€” SIGNALR
Inspect ChatHub, NotificationHub, LiveSessionHub, ChatService,
ChatRoomAccessPolicy and SignalRNotificationPushService.
Read frontend clients:
core/services/signalr.ts
core/services/notification-hub.service.ts
features/shared/services/live-session.service.ts
under MasarkFront/MasarkFront-main/src/app.

Inventory every public hub method.
Check authorization before group membership/broadcast, claim parsing,
message bounds, parent read-only policy, notification group identity,
whiteboard resource permissions and payload bounds.
LiveSessionHub currently accepts session IDs without membership checks;
its teacher test does not verify ownership.
Inspect static participant lists for thread safety, cleanup and scale-out.
Document captured-token reconnect behavior and preserve event contracts.

MAS-03.4 â€” MESSAGING
Inspect Program.cs, Domain/Events/DomainEvents.cs,
Infrastructure/Messaging/PerformanceRecalculationConsumer.cs,
Phase5Consumers.cs, Phase6NotificationConsumers.cs,
AssessmentService, NotificationService, StudentPerformanceRepository
and ExamAutoExpireJob.

Inventory every event's exact schema, publishers, consumers,
commit ordering, idempotency, cache and external effects.
Account for all 11 registered consumers and unhandled/unpublished events.
Trace SubmitExamAsync publication before repository update.
Inspect duplicate notification effects, swallowed AI failures,
hard-coded academic years and performance class/year predicates.
Compare normal versus automatic exam-completion events.

Provide an unimplemented RabbitMQ proposal with required package/config
scope, queue naming, durability, bounded transient retries,
permanent fault handling, outbox/inbox options, idempotency keys,
schema effects and rollback. No transport or contract changes.

MAS-03.5 â€” INTEGRATIONS
Inspect SubscriptionController, SubscriptionService, StripeService,
SessionTeacherController, StudentAcademicController, SecuredControllers,
AgoraTokenService, SessionService, AI providers and AI analytics.

Stripe:
- Trace raw webhook body through EventUtility.ConstructEvent.
  Signature validation exists; do not report it as missing.
- Trace VerifyCheckoutSessionAsync(string sessionId,
  CancellationToken ct = default).
  Mock-session handling and StripeException catch mark paid without
  an environment check; document fail-open behavior.
- Inspect anonymous verify route, authoritative payment fields,
  duplicated/concurrent events and separate activation/payment commits.

Agora:
- Inspect both GetAgoraToken(int id) actions for ownership/enrollment,
  entitlement, status and time-window checks.
- GenerateRtcToken(string channelName, string uid,
  string role = "publisher", int expireTimeInSeconds = 3600)
  accepts uid but does not pass it into the builder call.
  Determine actual installed SDK binding; do not assume user binding.
- GetStudentSessionByIdAsync currently lacks enrollment validation;
  do not propose it as a sufficient authorization check.

Map credential key names without values. Trace AI learner/question-data
egress, timeout/cancellation/logging and parent-report cache authorization.
Inspect Redis fallback/failure semantics without making network calls.

MAS-03.6 â€” INVARIANTS/WARNINGS
Reconcile actual compiler diagnostics.
Inspect three nullable lesson detach ThenInclude chains and AI nullable
lesson sequences. Propose precise fixes without applying them.
Inspect dashboard GetPerformanceChart(CancellationToken ct) and
GetAttendanceChart(CancellationToken ct) async-without-await warnings.
Do not add Task.Run, nullable suppression or NoWarn.
Record lowercase migration warning; never rename/regenerate migration.

Trace:
- StudentExam.Begin and ExamTimerEnforcer: local versus UTC time.
- StartExamAttemptAsync: disabled time-window check and enrollment.
- SaveAnswerAsync: question-to-exam association and save/submit races.
- SubmitExamAsync versus ExamAutoExpireJob: consistent grading/events.
- AutoGradingService.Grade and StudentAnswer.AutoGrade:
  actual trim/case behavior, not unsupported comment claims.
- StudentAnswer.ManualGrade and Submission.Grade: score bounds.
- RecordAttendanceAsync: repeats, existing Absent and concurrency.
- ReorderLessonsAsync: exact ID permutation.
- SubscriptionExpiryJob: reconcile missing startup registration.
- Money and TimeSlot: caller-enforced value invariants.

TEST PLAN
Specify distinct user/profile IDs; two classes, teachers and students;
linked/unlinked parents; active/future/expired/cancelled subscriptions;
fixed UTC boundaries; foreign exam questions; missing lesson links;
duplicate messages/events/payments; provider failures and races.
Cover all six slice scenarios above with expected/actual evidence,
severity, verification method and explicit execution status.
Database, provider and concurrency harness execution requires separate
approval. Do not create a test project or use zero-test dotnet test as proof.

AUDIT SCRIPT
Implement PowerShell 5.1-compatible Test-Mas03Audit.ps1:
-Mode SelfTest
-Mode Validate -EvidencePath <path> -Slice <MAS-03.1..MAS-03.6|All>

It must perform no writes or network/provider/database operations.
SelfTest uses in-memory fixtures to prove valid evidence acceptance and
rejection of duplicate IDs, omitted inventory, broken references,
stale hashes and incomplete required static checks.
Validate checks schema, source locations/hashes, report references,
approved-slice completeness and inventory reconciliation.
Text searches are candidate discovery; require manual semantic review.
Documented application defects may coexist with valid audit artifacts.
Missing/ambiguous audit evidence must cause nonzero exit.

GATES â€” RUN FROM REPOSITORY ROOT; EACH APPLICABLE COMMAND MUST EXIT 0
dotnet build Masarak.slnx --no-incremental

dotnet build Masarak.slnx --no-incremental -p:EnableNETAnalyzers=true -p:RunAnalyzers=true -p:AnalysisLevel=9.0

powershell.exe -NoProfile -File scripts/audit/Test-Mas03Audit.ps1 -Mode SelfTest

For each approved partial slice, substitute its exact approved ID:
powershell.exe -NoProfile -File scripts/audit/Test-Mas03Audit.ps1 -Mode Validate -EvidencePath docs/improvement/MAS-03-EVIDENCE-v1.1.json -Slice MAS-03.1

For complete delivery:
powershell.exe -NoProfile -File scripts/audit/Test-Mas03Audit.ps1 -Mode Validate -EvidencePath docs/improvement/MAS-03-EVIDENCE-v1.1.json -Slice All

git diff --exit-code -- Masarak.slnx Masarak.API Masarak.Application Masarak.Domain Masarak.Infrastructure MasarkFront

Also require independent full tracked/untracked baseline comparison.
Record exact commands, exit codes, timestamps and sanitized output.
Do not use warnings-as-errors to force prohibited code changes.

FAILURE RECOVERY
Correct artifact/script failures only within approved paths.
For build/environment failures, retain evidence and report the blocker.
Do not install packages, change configuration or suppress diagnostics.
For scope violations, stop and report; do not reset/clean/discard.
Keep runtime checks explicitly blocked when fixtures are unavailable.

COMPLETION
Report:
1. Approved slices completed.
2. Exact modified files.
3. Findings by severity and verification state.
4. Gate commands and actual results.
5. Runtime checks not executed and reasons.
6. Remaining risks and independently approvable remediation proposals.
7. Independent scope-review status.

Do not claim vulnerabilities fixed, runtime tests passed or coverage
measured without corresponding execution evidence.
Stop after the approved audit scope and await developer instruction.
```

## QUALITY VERDICT

**`[PLAN_QUALITY_VERIFIED: MEETS_ENGINEERING_STANDARD]`**

The plan defines six independently approvable slices, verified source targets, exact writable paths, executable artifact/build gates, concrete fixtures and measurable acceptance criteria.

**Current completion state:** planning and read-only inspection complete; no files modified. Builds, audit-tool implementation and runtime verification remain unexecuted. Approval of named slices is the next step.
