# ENR-02 Test Plan v1.0

## TEST PLAN

Use `MASARAK_ENR01_TEST_SQL`, `MasarakENR01_<runId>`, real JWT and scoped provider doubles. Seed two subjects, classes, years and teachers, full and selective variants including empty sets, linked/unlinked parents and ended and future sessions. Freeze UTC. Reset hub tracker before and after each applicable serialized room case with `ResetTrackerForTesting`. Use bounded `TaskCompletionSource` barriers, verify each is reached and release blocked tasks in `finally`.

| ID | Acceptance |
|---|---|
| `T_ENR_10_HTTP`, `T_ENR_REM_08_HTTP`, `T_ENR_REM_08_SQL` | Confirm current purchased and placed intersection on courses, schedule, detail, Agora, join/draw and attendance. Wrong target, expiry or either empty required set produces zero protected results and side effects. Live flag requires live entitlement; `false` returns an entitled non-live exam subject. |
| `T_ENR_REM_09` | Exercise real `401`, `403`, `402`, checkout exceptions, invalid signature, typed hybrid plan-swap conflict and owned pending return. Verify ProfileFields upgrade and no pending EF model changes. |
| `T_SEC_ROOM_10` | Pause draw authorization at generation N; replace room and resume. Zero stale draws and one valid draw on stable generation. |
| `T_SEC_ROOM_11` | Pause grant/revoke at generation N; replace and resume. Zero effects in N+1, no room allocation on grant/revoke, and one appropriate delivery in stable generation. |
| `T_SEC_ROOM_12` | Overlap departure leases and inject failure with the gate acquired. Assert both cleanup paths, one retirement, balanced leases and subsequent join within a bounded wait. Preserve `UserLeft` string. |
| `T_ENR_CACHE_01_UNIT`, `T_ENR_CACHE_01_SQL`, `PERF-ACC-Q2` | Test independent read/write Redis failure, miss, malformed and legacy false. Require `min(10m, EndDate - UtcNow)` cap, no negative writes, zero account SQL on valid warm hit, zero Redis-only `500`s and authoritative fail-closed target checks. Compare warm/fallback latency and SQL counts at fixed cardinalities. |
| `T_ENR_ROSTER_01`, `PERF-ACC-Q3` | Authorize only intersected attendance and notification roster. Re-run both paths and require zero duplicate records or notifications. Assert zero future sessions loaded and constant query count as roster size grows. |
| `UI_ENR_PARENT`, `T_ENR_04_UI`, `T_ENR_05_UI` | Child and plan checkout selects valid subjects, shows teachers/times and exact payload, drops stale results, displays local `AdminReview` reference and explicit resume, and keeps Arabic error/retry and no-capacity distinct. |
| `UI_ENR_SCHEDULE`, `T_ENR_11_UI` | Placed, empty placed, unplaced, forbidden and failure/retry render distinctly. Empty placed retains class and teachers. Check Cairo midnight and rapid switching. Verify student schedule response shape separately in HTTP tests. |
| `UI_ENR_RETURN`, `T_ENR_06_UI`, `UI_ENR_RETURN_UNIT` | Student returns to student schedule and Parent stays in its portal. Check awaiting payment, paid review, expiry/refund, one scoped 401 continuation and no duplicate redirect/toast. Ordinary requests keep their original behavior. |
| `UI_ENR_ADMIN`, `UI_ENR_RTL` | Seat skeleton and exact active/held/available counts, paginated queue, keyboard drawer with version and reason, conflict refresh without resubmit, visible Arabic status, focus and RTL. Verify role route guards or link to the executed INT-01 control. |
| `ENR_CONNECTED_01` | INT-02/05/06 prove connected checkout, schedule, Teacher room/grant, Student live join, admin capacity and persisted DB results. INT-01 covers anonymous and wrong-role browser routes. |
| `ENR_AGORA_TEST_01` | Approved isolated Agora project demonstrates authorized RTC token/media and reviewed denial evidence. Record masked project and test details. Release remains blocked if mandatory proof is unavailable. |

All mocked UI cases run at `1440x900`, `1280x800`, `768x1024`, `767x800`, `390x844`. Apply root/computed RTL, modal/radio keyboard, zero overflow, zero `console.error`/`pageerror`, strict network and unsuppressed axe checks. Require `playwright-report/index.html`, JSON and sanitized trace/screenshot evidence. Run the [implementation gates](IMPLEMENTATION-PLAN-v1.0.md#gate-commands) and [common evidence gate](../../08_TESTING_AND_ACCEPTANCE_GATES.md). On failure preserve the redacted ledger and rerun with fresh per-case fixture data after bounded repair.
