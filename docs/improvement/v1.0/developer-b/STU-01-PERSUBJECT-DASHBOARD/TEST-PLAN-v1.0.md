# STU-01 Test Plan v1.0

## TEST PLAN

Use the existing authenticated mock fixture, distinct pending/placed/full accounts, five authorized subjects, one unpurchased subject, separate teacher names, and unsorted future, live, past and cancelled rows. Use `HttpTestingController` with recording router and toast doubles for the service suite.

| ID | Assertions |
|---|---|
| `T_STU_01` | Exactly five Arabic subject cards, including the fifth. Unpurchased subject never renders or contributes to performance. Preserve the full-plan preview baseline. |
| `T_STU_02` | Assigned class/year and exact separate teacher names from class/course/schedule payloads. |
| `T_STU_03` | Correct first three time-ordered eligible rows, no unpurchased/past/cancelled row, live-only join action. |
| `T_STU_04` | Active unplaced `404`, inactive unplaced `404`, and `402` show correct Arabic context, zero protected academic requests or cards, and zero duplicate notices/redirect. Follow with successful placement after refresh. |
| `T_STU_05` | Loading skeleton and busy/disabled behavior, persistent `500` retry, success clears error, placed-empty and absent-description RTL fallbacks. |
| `T_STU_UNIT_01` | Assert exact HTTP, both refresh prerequisites, handled `404`/`402`, unrelated `404`, transport and `500`, default unflagged UI behavior, ENR scoped `401` continuation preserved, no extra calls and zero unmatched HTTP. |
| `INT-01`, `INT-03` references | Browser role controls redirect anonymous to `/auth/login`, deny wrong role and show zero target DOM. INT-03 verifies server-side PerSubject data under real API and SQL. |

Run `T_STU_01`–`05` at `1440x900`, `1280x800`, `768x1024`, `767x800`, `390x844`. Assert root and computed RTL, no overflow in populated and 402/404 views, visible focus, expected sticky/off-canvas shell breakpoint, and three-badge/768px squeeze controls. Fail on unexpected network, any `console.error`, `pageerror` or serious/critical axe finding. Keep applicable rules enabled. Record `playwright-report/index.html`, JSON and redacted traces and screenshots per the [browser gate](../../08_TESTING_AND_ACCEPTANCE_GATES.md#browser-gate). Use the [exact commands](IMPLEMENTATION-PLAN-v1.0.md#gate-commands). Replace failed fixture state and rerun within the repair boundary.
