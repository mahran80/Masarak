# Ahmed Mehran implementation and acceptance handoff

Working branch `feature/b/ahmed-mehran-learning-assessment`. Starting baseline `8264cff4ae20606696de76fdbfa56b944d69b226`. Record the accepted upstream SHA for each package before work. The final integration target is `integration/masarak-shared-baseline`, per the project handoff.

Start with EXM-01A → EXM-01B. After the accepted EXM-01B handoff, stage STU-01 and the separately scoped grading-list follow-up. Lessons, content library, assignments, teacher analytics and teacher dashboard discovery can proceed as read-only inventory.

## Antigravity execution brief

Read this handoff, the [founder plan](04_AHMED_MEHRAN_PLAN.md), the selected package's implementation plan and test plan, and the [release decisions](12_DECISIONS_AND_RELEASE_BLOCKERS.md). Inspect the current Git state, the task tracker, shared-file lease records, and the actual code contracts before assigning a status. Existing local untracked data is outside task scope.

For an eligible package, implement its ordered tasks and cases within its package-specific write set. Record the base, changed files, native command exits, stable executed test IDs, DB model parity where relevant, and remaining issues. Keep work local pending review. When a dependency is missing, identify the precise missing symbol, handoff, decision or fixture and which tasks it blocks. Report any independently executable work supported by the current checkout. Keep planned test status `NOT_RUN` until native evidence is available.

### Readiness checks

| Check | Evidence |
| --- | --- |
| EXM-01A base | Accepted ENR-02 target contract including `AcademicSubjectEligibility` for non-live exams, approved migration head and model parity. The presence of `20261121000000_AddHybridEnrollment` alone supplies schema file evidence. |
| Platform handoff | Accepted protected legacy assessment attachment contract and assignment regression path. Confirm the approved injected clock registration and founder decisions on early close, release visibility, history, blanks and FileUpload. |
| Shared changes | Match the package-specific write set and relevant records in [shared-file leases](integration/shared-file-leases.csv). Record conflicts between the owner plan and the package inventory before touching the affected path. |
| Integration fixtures | Confirm INT-GATE-01 approval, disposable SQL connection supplied as `EXM_TEST_SQL_CONNECTION`, and a local supervisor for real API/Angular/Chromium. Keep secrets and untracked application data out of artifacts. |
| EXM-01B and STU-01 | B requires accepted A contracts. STU requires accepted enrollment inputs, INT fixture readiness and B’s recorded dashboard versus assessment boundary in `student.service.ts`. |
| Grading-list production release | Requires separate accepted list-to-attempt contract after B and both connected entry cases on the release SHA. |

## EXM-01A assessment lifecycle

Use the [package paths and gates](developer-b/EXM-01A-SECURITY-TIMING-CONCURRENCY/IMPLEMENTATION-PLAN-v1.0.md) and [package cases](developer-b/EXM-01A-SECURITY-TIMING-CONCURRENCY/TEST-PLAN-v1.0.md).

| Task | Work and acceptance | Cases |
| --- | --- | --- |
| A1 · Target and owner scope | Resolve authenticated user to student and teaching assignment to class, subject and year. Reuse approved eligibility across discovery, start, resume, save, submit, result and grades. Enforce teacher ownership and question/bank scope atomically. Keep account-level middleware and safe role/validation/conflict responses. | 01, 02, A_CONTRACT |
| A2 · Draft and publication | Create Draft, add teacher-owned detail with keys, validate window/duration/questions/keys at publish, make repeat publish and close idempotent, freeze definition after a first attempt. Keep eligible attempts resumable after early close. | 03, 06, SQL_01, A_CONTRACT |
| A3 · UTC and persistence | Require offset-bearing input, persist UTC, enforce half-open start and save windows. Persist `min(StartedAt + Duration, EndTime)` exactly once. Return canonical status, server time and remaining seconds including zero. Use retry-safe scoped ordered locking and keep existing unique keys. | 03, 04, 06, 09, SQL_01–03 |
| A4 · Canonical saves and receipt | Require lossless decimal-string revisions. Increment once per committed mutation; retain a canonical row after clear. Reconcile lost acknowledgement separately from stale divergence. Preserve terminal receipt and apply approved visibility rules in A. | 05, 07–12, SQL_02–03 |
| A5 · Additive migration | Deliver the single `student_answers.Revision bigint NOT NULL DEFAULT 0` column plus designer and matching snapshot. Prove fresh and upgrade parity, existing indexes, and legacy revision zero. Resolve timestamp provenance before cutover. | SQL_01, A_CONTRACT |

### A cases

Use fixed UTC `2027-10-04T08:00:00Z`. Teacher 501 owns Math 11, class 101, year 2027. Teacher 502 owns a separate Science class. Seed overlapping and mismatched placement and purchase selections, a legacy Monthly account, inactive and expired states, wrong-year data, and distinct user/student IDs. E-AUTO is open 08:00–08:30 with a 20-minute duration. Q1 MCQ B = 2, Q2 True = 1 and Q3 Cairo = 2. Use independent scopes and named barriers for real SQL contention.

| ID | Exercise | Pass criteria |
| --- | --- | --- |
| T_EXM_01 | Compare eligible and ineligible fixture identities through the public contracts and test mixed bank selection validation. | Correct denial/validation status, no protected data, atomic zero writes on rejected batch. |
| T_EXM_02 | Check student ownership and exam-question membership against synthetic foreign records. | No cross-record disclosure or mutation. |
| T_EXM_03 | Start before open, exactly at open, at 08:25 and exactly at end. Exercise equivalent offsets, offset-free input and invalid/empty publish. | Start only in window; valid deadlines 08:20 and 08:30; invalid create/publish rejected. |
| T_EXM_04 | Release 20 eligible starts together. | One attempt, one immutable deadline and canonical results; terminal state survives repeat requests. |
| T_EXM_05 | Save each supported scalar type and clear Q3 from a legacy revision-zero state. | Valid saves increment once; clear keeps one row; canonical reload agrees; invalid shape writes nothing. |
| T_EXM_06 | Reopen the attempt after reload and teacher early close. | Same ID, times and acknowledged answers; eligible continuation; new start rejected. |
| T_EXM_07 | Model both missing request and committed response loss. | Canonical reconciliation selects the correct revision; acknowledged intent adds no extra write; next edit saves. |
| T_EXM_08 | Send stale revisions before and after content cycles back to the original value. | Content equality alone cannot override revision history; divergent local intent stays available. |
| T_EXM_09 | Freeze sweep and exercise before and exactly at persisted deadline. | Late voluntary writes denied; stored deadline unchanged while expiry is pending. |
| T_EXM_10 | Retry after a committed submit whose response was lost, before release. | Same safe receipt, state and timestamps, one logical transition. |
| T_EXM_11 | Race two submits, then retry after release when B is present. | One terminal attempt; pre-release safe receipt; canonical released result under B. |
| T_EXM_12 | Force save-first and finalize-first for submit and expiry. | Score derives from the committed snapshot; losing write leaves state unchanged. |
| T_EXM_SQL_01 | Upgrade a legacy fixture and exercise both definition/first-start lock orders. | Revision zero, existing indexes and migration parity; winning order obeys definition freeze. |
| T_EXM_SQL_02 | Race first save and concurrent submit; retry a stale clear. | One row and one winner per revision; stable score and no stale mutation. |
| T_EXM_SQL_03 | Hold a lock through deadline and exercise competing finalization paths. | Authoritative time sampled under lock, one committed transition and one healthy-path logical event where applicable. |
| T_EXM_A_CONTRACT_01 | Exercise owner draft detail, idempotent lifecycle, upload-disabled rules, protected legacy/assignment behavior and lock-timeout retry. | Safe response, zero new exam file writes, assignment contract preserved and retry reconciles durable state. |

## EXM-01B grading, release and browser flow

Use the [package paths and gates](developer-b/EXM-01B-GRADING-RELEASE-UI/IMPLEMENTATION-PLAN-v1.0.md) and [package cases](developer-b/EXM-01B-GRADING-RELEASE-UI/TEST-PLAN-v1.0.md).

| Task | Work and acceptance | Cases |
| --- | --- | --- |
| B1 · Finalization | Share scoring across submit and expiry; use committed answers, exact expiry deadline, deterministic due batching of at most 100, fresh scopes, and independent exam auto-close. Blank manual answers score zero without creating review work. | 09, 12–14, SQL_03, PERF |
| B2 · Teacher review | Only authorized eligible submitted/expired attempts are reviewable. Enforce mark bounds, stable replay and atomic totals. Reuse approved protected legacy attachment handling. | 14, SQL_03, E2E_04 |
| B3 · Release and projections | Share receipt/result mapping. Release only when graded and at or beyond scheduled end. Recheck entitlement/parent link; canonicalize the academic year, retain weighted assignments, and use released sources for aggregates and analytics regardless of bus health. | 10, 11, 15–18, SQL_04 |
| B4 · Teacher UX | Preserve exam routes, reuse draft ID and rehydrate metadata and keys, allow FillInBlank key editing and return to grading dashboard after a review. | E2E_01, E2E_04 |
| B5 · Student UX | Use text input, serialized dirty saves, stable pending-scalar session keys, canonical reload/reconnect, queued edit retention and deliberate clear. Derive timer from deadline and monotonic elapsed time, keep zero and disable writes on expiry. Await successful saves and submit once. | B_UI_01, E2E_02–04 |

### B cases

Extend A with E-MIX (five auto points, essay five, blank manual two), E-ONE, a protected legacy attachment, multi-year assignment contributions, and linked/unlinked identities. Use fixed clock/barriers and real loopback API + SQL for connected evidence.

| ID | Exercise | Pass criteria |
| --- | --- | --- |
| T_EXM_13 | Submit and expire all-correct, blank Q3 and legacy-key fixtures. | Both paths agree: 5/5, 3/5, and zero for the invalid item with sanitized diagnostics. |
| T_EXM_14 | Review nonblank essay, blank manual answer and authorized legacy attachment. Exercise active, foreign, out-of-range and replay variants. | Essay 3/5 results in 8/12. Blank creates no queue item. Exact replay stable and changed replay conflicts. |
| T_EXM_15 | Inspect pre-release raw results and released-data consumers including a one-question exam. | Student attempts omit keys. Before release, scores, marked rows, correctness, feedback and aggregate contribution are absent. |
| T_EXM_16 | Query at scheduled end minus one tick and at equality with worker and publisher unavailable. | Graded result appears at equality; ungraded stays receipt-only; early close keeps scheduled release. |
| T_EXM_17 | Vary current parent link, user/domain IDs, legacy year string, UTC academic-year rollover and assignment input. | Exact authorization and correct canonical aggregate, with assignment contribution retained. |
| T_EXM_18 | Compare broad/Monthly and eligible selective plans with missing/mismatched selections and revocation after admission. | Eligible fixture succeeds; later student writes are denied after revocation; worker finalizes admitted state. |
| T_EXM_SQL_04 | Overlap projection updates, replay events, drop publisher and transition inputs from nonempty to empty. | One canonical key; no stale released average; assignment weighting and authoritative read path preserved. |
| PERF-ACC-EXM-SWEEP | Seed 200 due attempts and future rows, then execute consecutive sweeps. | At most 100 due IDs per sweep, zero future IDs, one terminal transition per attempt, p95 and query evidence recorded. |
| T_EXM_B_UI_01 | Name QUEUE, ACK, LOST_REQUEST, LOST_ACK, CONFLICT, RELOAD_INDEX, IDENTITY, CLEAR, ZERO and SUBMIT_ONCE cases. | Independent assertions for one in-flight write, latest intent, acknowledged revision, reconciliation, isolated storage, stable zero and one guarded submit. |
| E2E_EXM_01 | Authorized teacher creates, reopens and edits one draft then publishes. Exercise role controls. | One persisted draft, correct key edit, working route, eligible discovery and protected owner-only payload. |
| E2E_EXM_02 | Keyboard FillInBlank, reload same attempt, go offline, reconnect, retry and clear. | Correct current question, scoped pending edits, one attempt and server-confirmed clear. |
| E2E_EXM_03 | Cross exact deadline with a save in flight; separately double-click before deadline. | Timer remains 00:00, stable terminal state, one receipt and no premature disclosure. |
| E2E_EXM_04 | Enter grader with authorized attempt, exercise legacy attachment and grade, follow completion link and exercise student/parent reads across release. | Correct 8/12 when released, safe pre-release output, correct linked access, return navigation and safe unauthorized responses. |

Run connected IDs at 1440×900, 1280×800, 768×1024, 767×800 and 390×844. Check RTL direction, no overflow, keyboard/focus behavior, supported modal Escape/focus return, expected network and no browser errors or serious/critical axe findings. Keep native traces sanitized. The grading-list follow-up has its own test gate.

## EXM-GRD-ENTRY grading-list follow-up

Use the [release gate](developer-b/EXM-01B-GRADING-RELEASE-UI/TEST-PLAN-v1.0.md#grading-list-release-gate). Agree the pending-list contract and allowed files after EXM-01B. Implement selection of the authorized attempt and preserve the grader route consuming `studentExamId`.

| ID | Exercise | Pass criteria |
| --- | --- | --- |
| EXM-GRD-ENTRY-01 | Seed one exam with two pending attempts, distinct exam/attempt IDs and distinct student labels. Select each through the grading dashboard. | URL, review request and rendered result target the corresponding attempt exactly. |
| EXM-GRD-ENTRY-02 | Exercise foreign-teacher list and review access and a nonexistent review target. | No protected rows, attempt payload or grade changes. Safe failure for nonexistent target. |

## STU-01 PerSubject dashboard

Use the [package paths and gates](developer-b/STU-01-PERSUBJECT-DASHBOARD/IMPLEMENTATION-PLAN-v1.0.md) and [package cases](developer-b/STU-01-PERSUBJECT-DASHBOARD/TEST-PLAN-v1.0.md).

| Task | Work and acceptance |
| --- | --- |
| S1 · Placement states | Resolve subscription and placement before loading academic cards. Consume recognized missing-placement and subscription-required states with narrowly scoped error context. Preserve unrelated error and checkout paths. Use Arabic active-pending and neutral inactive states; retry both prerequisites. |
| S2 · Course and schedule data | Render all authorized PerSubject course cards and real Arabic course/teacher labels. Keep full-plan preview and filter performance by authorized subjects. Show first three upcoming Scheduled/active Live entries in time order, with a join action for currently Live entries. |
| S3 · UI and checks | Correct five direction overrides, preserve existing theme and routes, and support loading, retry, empty, keyboard and narrow viewport behavior. Validate mocks and real INT-03 inputs. |

| ID | Exercise | Pass criteria |
| --- | --- | --- |
| T_STU_01 | Supply five purchased and one unpurchased subjects. | Five Arabic course cards including fifth, no unpurchased contribution, full-plan preview preserved. |
| T_STU_02 | Distinguish class/year and individual teacher names in fixture data. | Dashboard shows source class/year and exact separate teacher labels. |
| T_STU_03 | Supply unsorted future, live, past and cancelled sessions. | Correct first three eligible rows, join only on currently live. |
| T_STU_04 | Exercise active and inactive missing-placement, flagged 402 and later placement. | Correct Arabic states, no protected calls or duplicate notice/redirect, refresh recovers. |
| T_STU_05 | Exercise skeleton, persistent 500, retry success, placed-empty and missing description across all five widths. | Correct controls and focus, error clears, usable RTL, no overflow or unexpected requests. |
| T_STU_UNIT_01 | Use recording router/toast doubles and HTTP verification for recognized and ordinary errors and refresh. | Both prerequisites reload, exact request/context match, normal defaults and checkout continuation intact. |
| INT-01 / INT-03 | Exercise dashboard role controls and connected PerSubject API/SQL behavior. | Correct redirects/access and exact entitled records. |

## Read-only discovery

| Area | Deliverable and acceptance |
| --- | --- |
| Lessons | Trace list/detail/resources to assignment, academic year and eligibility. Return entry points, current predicate, legacy coverage and candidate contract tests. |
| Content | Trace metadata and download paths with Plan C. Return owner/authorization inventory, private-file handoff and pre-existing content disposition owner. |
| Assignments | Trace create/list/submit/grade and due-date, identity, attachment and weighting contracts. Return separate work items and assignment regression cases. |
| Teacher analytics | Trace assignment scope before cache, provider and projection inputs. Return dependency map and authorized-data acceptance cases. |
| Teacher dashboard | Inventory hardcoded metrics and data sources. Record product decisions needed for reporting windows and denominators before fixture-based implementation. |

## Review evidence

Run the exact gates in each package's implementation plan and record native output. Include diff hygiene, Release build, EXM unit/API/SQL and EF model parity where applicable, Angular build/unit, required browser IDs and viewports, and connected role/entitlement tests. Report each ID as PASS, FAIL, BLOCKED or NOT_RUN with evidence references. The acceptance reviewer checks changed paths, edge cases, authorization and confidentiality, database compatibility, timing and retry consistency, frontend behavior and actual test coverage. Findings should include severity, file/line, impact and proposed correction.
