# ENR-01R Test Plan v1.0

## TEST PLAN

Use `MASARAK_ENR01_TEST_SQL` and `MasarakENR01_<runId>` with verified target and teardown. Use real SQL Server and guarded `WebApplicationFactory<Program>` with real JWT. Seed two grades and years, one final seat, a linked purchaser and linked non-purchaser, a formerly linked purchaser, beneficiary, payable request, legacy unplaced rows and synthetic Stripe records. Freeze UTC and use separate SQL connections. Control provider SDK/HTTP at the test adapter. Reinitialize tracker, fixture rows and recording doubles per case.

| Executed IDs | Acceptance |
|---|---|
| `T_ENR_01_SQL`, `T_ENR_01_HTTP` | Admin class create persists exact grade/year/counts and returns `201`. Invalid capacity `400`, wrong role `403`, and occupied/held capacity or invalidating admin changes cause zero mutations. |
| `T_ENR_02_HTTP` | Beneficiary and linked checkout create one matching provider request with exact payer/beneficiary and currency. Empty/duplicate/invalid subjects, invalid child and unauthorized callers create zero sessions or rows. |
| `T_ENR_03_SQL`, `T_ENR_04_SQL` | Only active same-grade/year classes covering all subjects qualify. Deterministic occupancy then class-ID ordering, valid explicit choice and review/denial for conflicting selections. |
| `T_ENR_05_SQL`, `T_ENR_05_HTTP` | Full or uncovered selection returns `202 AdminReview`, one notice per active admin and no payment/placement. Replay reuses case; `ReadyForCheckout` holds no seat until valid resume. |
| `T_ENR_06_HTTP` | Open and unpaid returns `202`; unknown or unauthorized synthetic sessions never settle; provider outage is sanitized `503`. Preserve exact authorized verification aliases. |
| `T_ENR_07_SQL` | Payable or indeterminate due hold stays occupied. Verified terminal unpaid releases once; paid completes on the held seat. Lost creation response and restart maintain a single durable provider session. |
| `T_ENR_08_HTTP`, `T_ENR_08_SQL` | Reject bad signature and incomplete proof, race browser/webhook in both orders, retry after injected rollback and require one committed outcome with stable confirmation time. |
| `T_ENR_09_SQL`, `T_ENR_10_SQL` | At most one final-seat winner and one open case. Compatible or inactive rows preserve identity as applicable. Settlement after a stale negative hint commits correct access data; ENR-02 owns runtime target consumers. |
| `T_ENR_11_SQL`, `T_ENR_12_SQL` | Versioned queue, legacy unplaced, invalid moves with zero writes, valid move preserving attendance/placement identity; validate repair/activation, preserve broad plans, prove fresh and seeded upgrade parity. |
| `T_ENR_REM_01`, `T_ENR_REM_02` | Hold at `T+31m` while payable; due-at-equality worker, uncertain Stripe create catch, independent scopes, grade change race and authoritative provider expiry. No unsafe release. |
| `T_ENR_REM_03`, `T_ENR_REM_04_HTTP` | Missing or contradictory provider proof prevents paid review resolution. Actual adapter verifies the exact full refund and recurring cancellation; reject partial, pending and wrong-customer evidence. |
| `T_ENR_REM_05`–`07` | Terminal refund survives replay; missing status/amount/currency cannot activate; all verify aliases reject foreign, second linked and formerly linked purchaser, including confirmed replay. No caller-zero route exists. |
| `PERF-ACC-A1`, `PERF-ACC-A2` | Barrier 20 checkouts plus two admin writes for one seat, then ten settlement contenders. At most one new seat, one canonical settlement, zero unhandled uniqueness errors, deadlocks or `500`s. |
| `PERF-ACC-A3_SQL` | Use short fixture-specific lock timeout, signal a barrier only after the lock is acquired and release it after observing contention. Verify `503 PLACEMENT_BUSY`. Inject a transient pre-commit failure; inspect reloaded state and verify zero duplicates. |
| `PERF-ACC-A3_UNIT` | Force non-SQL semaphore timeout and cancellation with a barrier and bounded cancellation. Zero simultaneous critical-section entrants and exactly one available permit afterward. |
| `ENR_STRIPE_TEST_01` | Approved Stripe test tenant demonstrates settlement, replay, full refund and recurring cancellation. Record masked durable correlations. Missing proof blocks `RELEASE_READY`. |

ENR-02 owns `T_ENR_04_UI`, `T_ENR_05_UI`, `T_ENR_06_UI`, `T_ENR_10_HTTP`, `T_ENR_11_UI` and ENR-R4. Legacy InMemory IDs and legacy SQL/security ranges retain their own evidence per the [catalog](../../tests/MASTER-TEST-CATALOG.md). Execute the implementation plan gates, verify actual IDs in TRX, stop on scope or migration drift, and recreate a clean fixture after a bounded repair.
