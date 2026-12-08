# EXM SQL resilience and connected browser verification

This work follows the [owner plan](04_AHMED_MEHRAN_PLAN.md) and the [previous merge audit](04_AHMED_MEHRAN_REVIEW_REPORT.md). The following sections record the staged implementation, executed cases, and remaining acceptance checks.

## Verification results

The final verification passed 149 tests across three Release test suites. The general suite passed 90, Hybrid Enrollment passed 26, and Exam Lifecycle passed 33 with the opt-in browser test enabled. The browser test ran two Chromium cases within the xUnit result. No failures or skips remained in those runs. SQL cases used disposable local SQL Server catalogs. The Angular connected build succeeded.


## Shared enrollment eligibility handoff

A student exam target is scoped through its teaching assignment to class, subject and academic year. The shared ENR-02 predicate must apply active placement and an in-date active subscription with an active plan. PerSubject placement and PerSubject subscriptions each require membership when applicable. Empty required sets deny the target. Assessment calls the ENR-02 helper with `requireLiveClass: false`. Live sessions apply the additional live-plan requirement under their own contract.

The feature branch previously used an assessment-specific predicate. The shared handoff implementation replaces that predicate and preserves in-flight service expiry behavior when entitlement lapses. Verify the remaining full-package discovery, resume, save, submit, released grades, and parent matrix alongside the accepted ENR-02 integration SHA.

The follow-up shares one SQL eligibility query between assessment, student live-session details and the SignalR room authorization entry points. The exam SQL test asserts authorization for a non-live plan and denial for empty required sets and mismatched academic year. The live suite asserts the same negative cases for details and hub join. This change covers the assessment handoff and target authorization. The broader ENR-02 schedule, roster, job and checkout deliverables retain separate acceptance.


## SQL resilience implementation

Use the EXM transaction contract from the [A implementation plan](developer-b/EXM-01A-SECURITY-TIMING-CONCURRENCY/IMPLEMENTATION-PLAN-v1.0.md). Keep EF migrations unchanged. Use a local disposable `MasarakExm01_<guid>` SQL catalog and independent connections to produce deterministic contention.

| Task | Implementation and acceptance |
| --- | --- |
| SQL-1 · Bound lock wait | Apply a bounded SQL Server session lock timeout using the same opened connection across the transaction. Read and restore the original `@@LOCK_TIMEOUT` after disposing the transaction, including after rollback, cancellation and exceptions. A connection with unknown session settings must be discarded. Preserve lock order and clock sampling after acquisition. The initial budget is 2,000 ms and should be checked against the connected performance fixture. |
| SQL-2 · Retryable HTTP result | Recognize SQL Server error `1222` in Infrastructure and translate it to an application-level retryable result. Return HTTP 503, a stable generic error and a small `Retry-After` value. Preserve 409 for revision conflicts and leave unrelated SQL failures on the normal error path. |
| SQL-3 · Reconcile a lost start result | After an expected duplicate-key race or indeterminate commit, read canonical state with a new context. Check identity, eligibility and exact exam/student key. Return the persisted attempt and original deadline when it exists. Only an authoritative no-row result permits a start retry under the normal gates. Unexpected uniqueness failures remain errors. |
| SQL-4 · Reconcile answer revision | Re-read by exact attempt/question key. For expected revision N, acknowledge only persisted N+1 with the same normalized scalar intent. For explicit clear, assert the row still exists and holds the persisted revision. A divergent revision is a conflict. A confirmed missing write may retry with the original expected revision and current time/eligibility gates. |
| SQL-5 · Reconcile terminal transition | For a proven committed submit, return the stored attempt and authoritative receipt with the release policy applied at read time. Durable scores and submission time remain stable. Expiry and grade replay also require canonical terminal state checks. Yield no second transition or duplicate publish. Durable event delivery across process failure remains a platform decision. |
| SQL-6 · Verify and record | Run real SQL timeout, pool reset, known duplicate and ambiguous-commit cases along with the existing lifecycle tests and full solution gates. Record exact automated cases and test setup in the audit. |

### SQL test cases

| Test / traceability | Setup and action | Expected result |
| --- | --- | --- |
| SQL-LOCK-01 · T_EXM_A_CONTRACT_01 | Hold an exam row update lock on independent connection A. Attempt start from HTTP request B while the lock remains held. | B returns 503 and Retry-After before A is released. Zero attempts written. After release, a new request creates exactly one attempt. |
| SQL-LOCK-02 · T_EXM_A_CONTRACT_01 | Hold an attempt row lock. Send an ordinary revision-zero save. Keep the barrier held through the retry response. | 503, no answer rows or changed revision. A later save after release succeeds once. |
| SQL-LOCK-03 · T_EXM_SQL_03 | Hold the attempt lock until the fixture clock reaches its exact persisted expiry, then release it before lock timeout. | Time is sampled after lock acquisition. The save is rejected and the last answer remains unchanged. |
| SQL-POOL-01 · T_EXM_A_CONTRACT_01 | Use a one-connection pool or a dedicated same-session integration check. Capture `@@LOCK_TIMEOUT` before the operation, after success, after a deliberate rollback and after cancellation. | The original timeout returns in all paths. A new unrelated operation never inherits the temporary EXM setting. |
| SQL-RETRY-01 · T_EXM_04 / T_EXM_SQL_01 | Run independent starts and exercise expected exam/student duplicate recovery in the fixture. | One canonical attempt, one deadline and no duplicate writes. |
| SQL-RETRY-02 · T_EXM_07 / T_EXM_SQL_02 | Inject a test-only exception after the transaction actually commits. Save revision zero, then reload the canonical response. Repeat with deliberate clear. | Canonical revision is acknowledged with one increment. Clear preserves the row and increments once. |
| SQL-RETRY-03 · T_EXM_07 / T_EXM_08 | Inject a fault before commit in one scenario and a different committed intent in another. | Confirmed rollback allows a normal retry. Divergence remains 409 and leaves the winner intact. |
| SQL-RETRY-04 · T_EXM_10 / T_EXM_SQL_03 | Inject response loss after submit commit using the test fixture. Retry before and after scheduled release. | Stable receipt and timestamps, released result at the boundary, one durable transition. Count event deliveries independently. |
| SQL-RETRY-05 · T_EXM_SQL_03 | Exercise expiry and last manual grade after a transient fault. | No double grading or overwrite. Distinguish confirmed rollback, committed operation and unknown outcome. |
| SQL-RETRY-06 · T_EXM_SQL_04 | Run conflicting projection writes, preserve the assignment weighting and verify after publisher failure. | One projection key. Authorized reads use correct released inputs even when the publisher is unavailable. |

Use two separate EF contexts for reconciliation cases. Test injection is restricted to the isolated fixture. Capture state before and after any exception. Keep fresh migration upgrade smoke verification separate from `EnsureCreated` tests.

### SQL review evidence

The Release solution run passed 138 tests with zero failures and zero skips: 88 general tests, 26 hybrid enrollment tests, and 24 exam lifecycle tests, including 11 new SQL resilience cases. Both connected suites used dedicated local SQL Server test catalogs.

The SQL Server integration tests use a disposable catalog and synthetic records. The lock cases acquire update locks on independent connections. The commit tests inject a one-shot EF fault before or after a real SQL commit and verify the persisted state with a separate context.

| Executed coverage | Assertions |
| --- | --- |
| `SQL_LOCK_01`, `SQL_LOCK_02` | Held exam and attempt locks return `503` with `Retry-After: 2`. The failed request leaves no write. A retry after lock release creates one attempt or saves one revision. |
| `SQL_DEADLINE_LOCK_01` | A save waiting at the persisted expiry is rejected and creates no answer. |
| `SQL_POOL_01`, `SQL_POOL_02` | The same open SQL connection returns to its original lock timeout after success and after a retryable error. |
| `SQL_FAULT_01` through `SQL_FAULT_06` | Check canonical start, save and clear, confirmed rollback and normal retry, canonical submit receipt and release, expiry and manual grade. Replay assertions check that the durable transition happens once and no second logical event is emitted. |

Follow-up SQL verification passed all 29 exam lifecycle cases. `SQL_POOL_03` observes cancellation of a blocked save, same-session `@@LOCK_TIMEOUT` restoration, and zero saved answers. `SQL_FAULT_07` commits a superseding answer before reconciliation and observes `409` with revision 2 intact. `SQL_DUP_01` forces a stale pre-insert read in the isolated fixture and observes a real SQL error for `UX_student_exams_Exam_Student`, followed by canonical attempt recovery. Four concurrent projection consumers leave one SQL row with the expected released exam score. Its recalculation holds a bounded student-row lock from input reads through the upsert.

The publisher-outage case passed on an independent SQL catalog. A publisher error after submit left the durable attempt intact. The released performance read returned 100% for the exam and a weighted assignment result of 60% from 60 awarded marks out of 100, while the persisted projection was absent. Durable event delivery across API process loss and migration upgrade parity remain separate acceptance checks.


## Connected Angular, JWT and SQL plan

Use the actual Angular UI against a loopback API with application JWT validation and a dedicated SQL fixture. Keep the current TestServer suite as a fast HTTP/SQL lane. Browser acceptance follows the [B package](developer-b/EXM-01B-GRADING-RELEASE-UI/TEST-PLAN-v1.0.md) and [STU package](developer-b/STU-01-PERSUBJECT-DASHBOARD/TEST-PLAN-v1.0.md).

| Task | Implementation and acceptance |
| --- | --- |
| WEB-1 · Isolate hosts | Start Angular and the API on dynamically allocated loopback ports. Use a dedicated run-owned database with the intended migrations. Give the fixture synthetic teacher, student and parent identities, an ephemeral signing secret and isolated private attachment storage. Authenticate with the real flow and pass actual JWTs through the browser. Remove the run-owned catalog and stop child processes at teardown. |
| WEB-2 · Control time and interruptions | Provide a fixture-owned injectable clock and deterministic barriers for waiting requests. Use browser offline mode only for the targeted retry scenarios. Use an isolated publisher where needed and record events. Avoid wall-clock sleeps and external account/provider use. |
| WEB-3 · Require real integration | Assessment, grading, entitlement and authorization requests must reach the local API and SQL fixture. The network ledger verifies method, route, expected result and selected identity. Exclude token values, file bytes and backend secrets from retained traces. Require any intentionally expected HTTP errors to be scoped. |
| WEB-4 · Cover layouts | Run at 1440×900, 1280×800, 768×1024, 767×800 and 390×844 where required by the package. Check RTL, visible focus, keyboard input, contained layouts, modal focus return and expected request/error behavior. Keep the mocked STU suite for fast feedback. |
| WEB-5 · Record gates | Execute named cases in the package plans. Include native results, widths, skipped/failed cases, sanitized trace paths, exact candidate SHA and SQL fixture teardown evidence. Keep connected lanes open until they pass. |

| Test case | Flow and measurable result |
| --- | --- |
| E2E_EXM_01 | Teacher creates one draft, navigates Back/Next, reloads, edits a FillInBlank key and publishes. One draft record; correct owner-only key data; eligible student discovery. |
| E2E_EXM_02 | Student starts and enters a text answer with the keyboard, reloads, experiences an offline edit and reconnects. Same attempt, dirty edit and question index; canonical revision reconciles; clear is persisted. |
| E2E_EXM_03 | Hold a save at the deadline, advance the controlled clock and release. Timer stays at 00:00 and terminal state is consistent. Separately double-click submit before deadline and assert a single durable transition and receipt. |
| E2E_EXM_04 | Owning teacher opens a known attempt, downloads synthetic private bytes and enters a grade. The completion link returns to grading. Student and linked parent see released data at the defined boundary, with safe status beforehand. |
| EXM-GRD-ENTRY-01/02 | On one exam with two attempt IDs, select each from the grading list. Grader URL, request and display bind the selected attempt. Exercise ordinary wrong-owner and unrecognized-target cases using synthetic data. |
| INT-01 and INT-03 | Verify role-specific browser navigation and real PerSubject filtering against accepted ENR data. Assert all five purchased subject cards, list/schedule/performance scope, placement states and recovery. |

### Running the connected smoke

Build the fixture bundle with `npm run build -- --configuration connected` from `MasarkFront/MasarkFront-main`. Set `EXM_BROWSER_DIST` to the resulting `browser` directory containing `index.html` and set `EXM_TEST_SQL_CONNECTION` to the usual test SQL Server connection. Run `dotnet test Masarak.Tests.ExamLifecycle --filter FullyQualifiedName~ExmBrowserConnectedSmokeTests` from the repository root. The test starts a loopback-only Kestrel host, serves Angular and actual API controllers from one origin, and uses JWT sign-in with generated fixture passwords and a run-owned SQL catalog. Playwright records status and bearer presence without traces, videos, or screenshots. The smoke is opt-in and uses the 1280×800 profile.


Both Chromium smoke cases passed. The student signed in with a JWT, opened the exam list, started a Math exam and received 403 for a Physics exam outside the purchased set. The teacher signed in, graded an essay through the API, received 204, and returned to the grading dashboard. This run covered one viewport and two roles. The remaining viewport matrix, parent release and offline or interrupted browser cases were not run.


## Legacy exam attachment disposition

The protected route identifies an answer through its owning attempt and streams a known `FileBlobName` from the configured storage provider. A historical `FileUrl` is text from older storage flows. It may refer to an existing local file, an Azure object, an expired signed link or an unrecognized address. The route never fetches a stored URL.

1. Inventory counts of key-only, URL-only, both, and missing references. Work from an approved read-only inventory and use opaque record IDs. Avoid logging full URLs, signed query values and file contents.
2. Map URL-only records to an object key only when the original trusted origin and exam attachment directory or container are verified, the resulting key follows the storage contract, and the object exists through that provider. Put missing, external and ambiguous records into review. Keep protected retrieval disabled for those records.
3. Verify local static exam paths are blocked and each affected Azure container policy is private. Apply any required permission repair through the storage owner's approved process. Do not change assignment or avatar handling.
4. Dry-run the mapping on synthetic fixtures and record before/after counts. Once approved, backfill only the verified keys with idempotent updates and retain the audit. Test owner download, unlinked and unrelated identities, missing objects and ambiguous history on synthetic data before rollout.

### Backfill implementation

`LegacyExamAttachmentBackfill.ReconcileAsync` accepts an explicit historical origin, expected local or Azure URL layout, and an answer-ID cursor with a batch limit. Advance the cursor to the last returned `AnswerId` to review successive batches. Dry-run is the default. The operation opens only verified object keys through the configured provider and reports answer IDs and statuses without returning URLs, query strings, or file contents. Explicit apply uses a conditional update against the original URL and missing blob key. Keep uncertain or missing objects out of apply. The service is called from an offline maintenance scope, with no startup hook or HTTP route. An operational run still requires the storage owner to establish the trusted historical origin, the matching provider, and private Azure container settings.

The SQL backfill cases passed with a fixture storage provider. The dry run preserved URL-only rows and reported missing files, external origins, and a normalized-path ambiguity. Explicit apply restored the protected owner download for one verified object, anonymous access returned 401, and an identical rerun updated zero rows. Production rows and Azure policies are pending an operational run.

## Remaining work and acceptance

The 149 passing tests and the two connected Chromium cases are the regression baseline. Use the existing connected Angular configuration, real JWT validation, and fresh disposable SQL catalogs. Record results against the exact candidate SHA. Earlier smoke evidence counts only for the scenarios and viewport it exercised. See the [release decisions](12_DECISIONS_AND_RELEASE_BLOCKERS.md), [EXM acceptance](developer-b/EXM-01B-GRADING-RELEASE-UI/TEST-PLAN-v1.0.md), and [STU acceptance](developer-b/STU-01-PERSUBJECT-DASHBOARD/TEST-PLAN-v1.0.md).

### Tasks in execution order

| Task | Implementation and exit criteria | Dependency |
| --- | --- | --- |
| WEB-R1 · Isolate the connected matrix | Extend the current fixture with teacher A, foreign teacher B, two students, linked/unlinked parents, exact placement and subscription states, and a controlled UTC clock. Give each mutating case and viewport isolated data. Publish a sanitized request ledger and native Playwright results. Test at 1440×900, 1280×800, 768×1024, 767×800, and 390×844. | Can start on the current branch. |
| WEB-R2 · Complete the exam and grading flows | Write the browser cases below against the real API and SQL. Go through the grading list to prove attempt selection. Keep the direct grader test as regression coverage. Fix discrepancies found by the new cases within the approved feature scope, with focused tests first. | WEB-R1. The production `EXM-GRD-ENTRY` gate requires its own scope approval and review on the release SHA. |
| ENR-R · Verify remaining shared eligibility consumers | Map course, schedule, token, room/draw, attendance, roster, absence and notification query paths to the shared predicate or to a documented equivalent. Prove the same class/year, subject intersection, and active plan across those targets. Keep checkout and room-security changes in their owning packages. | Test fixtures and the call-site inventory can start now. Changes to Developer A paths depend on the accepted ENR-02 handoff or an agreed owner. |
| EXM-R · Verify release and database gates | Run the remaining release-boundary, projection-reset and expiry-sweep cases. Test fresh migrations and an upgrade from the supported pre-revision schema on disposable catalogs. Verify EF pending-model state and retain the migration diff, query counts, and sweep timing. | Can start now. Use the plan’s performance thresholds where specified. |
| EVT-R · Make committed events survive a restart | Identify assessment event writers, consumers and release policy. If the platform design is approved, persist an event record atomically with each terminal write, use a deterministic message identity, recover pending dispatch after restart, and make consumer effects idempotent. The current in-memory transport must be accounted for in the design. A dispatcher handoff alone must not count as durable consumption. Keep student and parent payloads gated by the established release rule. | Define ownership and approve the delivery and restart design first. Fault tests and contract review can start now. |
| FILE-R · Inventory and roll out legacy recovery | Establish each approved historical origin, provider layout and target environment. Inventory key-only, URL-only, both and missing rows, verify storage privacy, run dry-run by batches, and review counts and unresolved rows. Apply verified changes in bounded batches after approval. Keep answer IDs, status and batch counts in the audit. | Synthetic tests can run now. Actual inventory/probes need the correct target and trusted source. Apply follows the reviewed dry-run. |

### Connected browser and eligibility cases

| Case | Setup and action | Pass criteria |
| --- | --- | --- |
| `E2E_EXM_01` | Assigned teacher creates a draft, changes question and FillInBlank key, reloads, reopens and publishes. Check saved metadata behavior against the accepted editor contract. | One draft persists. Correct key available only to the owning teacher. Eligible student sees the published exam. Foreign teacher sees no draft data. |
| `E2E_EXM_02` | Student enters a FillInBlank answer by keyboard, reloads at question two, changes the answer offline, reconnects and explicitly clears it. Run separate lost-request and lost-ack cases. | Same attempt and question index. Only one save in flight. Latest dirty edit and canonical revision recover correctly. Explicit clear survives reload. SQL shows the expected single row and final revision. |
| `E2E_EXM_03` | Hold a save at a test barrier, advance to exact expiry and release. In a fresh attempt, trigger double-submit before expiry. | Timer reaches zero without bouncing back. Late save changes no row. One durable submission and stable receipt. No score leaks before release. |
| `E2E_EXM_04` | Teacher uses the direct grader route, downloads private synthetic file bytes, grades, and returns to the grading dashboard. Student and linked parent revisit immediately before and at scheduled release. | Correct bytes, expected grade, and working return navigation. Graded result appears at equality only for authorized recipients. Unlinked or revoked parent sees no attempt or score. |
| `EXM-GRD-ENTRY-01/02` | One exam and two pending attempts have three distinct IDs. Select each attempt through the list. Repeat as a foreign teacher and as the owner using an exam ID that matches no attempt. | URL, review request and rendered student match the selected attempt both times. Denied requests expose no answer data and produce zero grade writes. Evidence covers all five viewports. |
| `INT-01` / `INT-03` | Seed five purchased subjects and one unpurchased subject, one session of each status, and pending, placed, and full-plan identities. Navigate dashboard, courses, schedule and performance with real sign-in. Repeat after a safe placement transition. | Exactly five authorized cards, exact class/year and teacher labels, correct ordered schedule, and no unauthorized subject in performance. Anonymous and wrong-role routes show no protected data. Pending-to-placed recovery loads only scoped data. |
| `ENR-R4` / `T_EXM_18` | Run identical fixtures for full, monthly, selective placement plus selective plan, empty or mismatched sets, non-live plans, and revoked placement/subscription against target consumers. Revoke entitlement on an already-started exam. | Every required set intersects on the target. Non-live plan can cover EXM and denies Live. Revocation refuses voluntary writes and the expiry worker finalizes the already-accepted work. Keep authorization and DB write assertions independent. |

For each required viewport, verify RTL, keyboard focus, focus restoration, containment, expected network responses, and the project accessibility gate. Report intentionally expected `402`, `403`, `404`, `409` or `503` per case. Keep error logs and artifacts free of credentials and attachment contents.

### SQL, delivery and attachment cases

| Case | Setup and action | Pass criteria |
| --- | --- | --- |
| `T_EXM_15–17` release matrix | Seed one graded exam whose score is inferable from summaries, a still-reviewing exam and assignment grades. Query student/parent results, performance, release-sensitive caches and downstream notification payloads at `EndTime − 1 tick`, equality and after. Disable worker/publisher in the isolated failure variant. | No score, key, feedback or derived result before release. At equality only graded attempts release. Assignment contribution stays correct, and revoked linkage denies results even after a cache was populated. |
| `T_EXM_SQL_04` reset and `PERF-ACC-EXM-SWEEP` | Recalculate after released exam inputs change from nonempty to empty while assignment scores remain. For the sweep, seed 200 expired attempts and future attempts, then run consecutive worker sweeps. | One canonical projection, cleared stale exam score and unchanged assignment contribution. At most 100 due IDs per sweep, no future attempts touched, one terminal transition each, stable deadlines. Record p95 and SQL query evidence. |
| `SQL-MIG-01/02` | Run the migration chain into a fresh SQL catalog and separately upgrade a catalog at the supported pre-revision schema with legacy attempts, answers and placement data. | No pending EF model changes on the migration SHA. Existing and new answers have initial revision zero, the intended unique indexes are present, and representative upgraded legacy and new rows pass the lifecycle smoke. Both test catalogs are removed. |
| `EVT-R01` commit and restart | On real test SQL, terminate the owned API after final commit before event dispatch. Include submit, automatic expiry, and last manual grade. Separately abort before commit. | After restart, one terminal transition and one durable delivery effect per authorized recipient. Pre-commit rollback persists neither transition nor event. Validate state and event records using an independent SQL connection. |
| `EVT-R02` outage and replay | Hold the event destination unavailable, restart the dispatcher, recover it and replay a single event concurrently. Include crash after publish before acknowledgement and a scheduled release boundary. | Pending work survives the outage. Duplicate deliveries produce one notification and one logical projection effect. Pre-release recipients get no grade payload. Failed delivery remains diagnosable without message secrets. |
| `FILE-R01` inventory and privacy | Run a read-only inventory of the approved environment, grouped by reference and provider. Check Azure container access settings and protected versus unauthenticated access using a controlled storage sample. | All rows are accounted for by category. Azure privacy and blocked static delivery have independent evidence. Audit contains no signed links, keys or file bytes. |
| `FILE-R02` dry-run and apply | Test both approved layouts and mixed historical rows. Include verified, missing, external, malformed and no-longer-linked access cases. Change one row between verification and update. Apply approved matches, then rerun the same range. | Dry-run writes zero. Only verified unchanged records gain a key. Changed, missing and ambiguous records are reported. Teacher owner gets exact bytes, unrelated teacher and anonymous client are denied, and repeat apply updates zero additional rows. |

### Decisions before rollout

1. Confirm the delivery owner and whether to implement durable exam events in the Ahmed branch or consume a platform-owned delivery design. Confirm whether notification recovery across restart is a release gate for this candidate.
2. Identify the target environment and trusted historical origin or origins for legacy exam files, with the configured provider for each. Provide the storage-owner contact or approval route for the read-only privacy check and dry-run. Review actual apply after seeing the inventory. Credentials are unnecessary in the chat.
3. Confirm the accepted Developer A ENR-02 SHA or the owner of the remaining course, schedule, roster, and job work. Confirm release approval scope for `EXM-GRD-ENTRY` separately from direct grader proof.

Run focused cases after each change. Then rerun the general, Hybrid Enrollment, and Exam Lifecycle Release suites on the candidate, build Angular, and run the named browser matrix. Record passed, failed and skipped cases, exact SHA, fixture teardown and open approvals in the audit before requesting merge or deployment.

### Execution evidence for the VPS release candidate

`SQL-MIG-01/02` passed on two disposable local SQL Server catalogs. The full migration chain ran from zero and the upgrade advanced from `20261121000000_AddHybridEnrollment` to `20261203000000_AddExamAnswerRevision`. Both catalogs stored an existing fixture answer and a new insert at revision zero, with an eight-byte `bigint`, the two named unique indexes, and the final migration history entry. The EF pending-model check passed. Both catalogs were dropped and zero named fixtures remained. This check used generated migration SQL, and the runtime lifecycle suite is separate.

The VPS deployment configuration, external storage inventory and durable event restart rollout are deferred. Local SQL, browser and release-boundary acceptance use fixture data and the existing in-memory transport.

The follow-up Release browser run exercised twelve Chromium cases on the loopback API using real JWTs. `EXM-GRD-ENTRY-01/02` ran at all five specified viewports. It found that the grader loaded the selected answer but displayed `Unknown` for the student. The review query now loads the student's user record. On the passing rerun both list targets displayed the selected student's name and answer, and the foreign or invalid requests exposed no data and changed no grades. The student case also saved a FillInBlank answer, simulated a browser network outage, resumed the same attempt and question with the recovered draft, edited it after reconnection, and verified a clear through the real API.

SQL cases covered 200 due attempts in exactly two 100-attempt sweeps, nonempty-to-empty projection recalculation with assignment weighting unchanged, the linked-parent release boundary and removal of authorization after unlinking. Course and live schedule SQL cases proved that a FullClass placement still requires a purchased subject on a selective plan. A purchased course remains readable on a non-live plan and the live schedule excludes it. The shared SQL predicate serves course, live schedule, live detail, hub and assessment access. Room jobs, attendance, and checkout retain their own package checks.

### Independent browser review

Antigravity exercised the disposable loopback application using browser tools in report-only mode. It passed teacher and student sign-in, draft creation and listing, selecting both grading attempts and showing the associated student and answer, direct grader rendering, authorized exam discovery and start, saving and reopening an answer, courses, schedule rendering, foreign-teacher list exclusion, and the grading dashboard at 390×844. The authorized grade write was verified separately by the connected automated run. The independent review did not exercise the parent browser flow, production storage, or process restart.

| Finding | Independent recheck and correction |
| --- | --- |
| Teacher dashboard returned `400` and exposed an EF translation error. | Codex reproduced it in the browser. The dashboard computes a SQL-translatable nullable average and uses zero for an empty set. The connected test covers a real graded attempt and an unassigned teacher with no results. |
| Clearing a FillInBlank left the answered-question count and map selection unchanged. | Codex confirmed the blank field and stale `2 / 2` count. The counter and map now look at answer content. The stored cleared row remains available to preserve revision tracking. The browser case checks both the updated count and the canonical saved row. |
| The foreign grader was denied but the UI did not provide a clear persistent state. | Codex verified the `403` toast with no answer disclosure. The grader now renders an inline alert for forbidden and missing attempts, with both states covered in the five connected viewports. |

The post-review Release verification passed 90 general, 26 Hybrid Enrollment, and 36 SQL/domain exam cases. The opt-in browser wrapper then passed separately against the rebuilt connected Angular bundle, exercising twelve Chromium cases. The dashboard reported 50% for the seeded graded teacher and 0% for an unassigned teacher, the cleared answer left 0 of 2 answered, and forbidden and missing reviews kept an inline message on all five viewports. VPS deployment, external storage changes, durable restart delivery, and the remaining full production acceptance scenarios remain separate gates.
