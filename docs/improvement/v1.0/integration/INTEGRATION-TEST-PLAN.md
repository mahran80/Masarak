# INT-GATE-01 Connected Integration Test Plan

**Planned / not executed.** [System-design rationale](../specialist-reports/system-design-architect.md)

Fixture readiness requires approved exact harness paths, isolated SQL and supervised loopback host startup, a controllable UTC business clock, synthetic JWT identities, approved provider doubles, explicit artifact formats and test discovery.

The PLAT-01 backend/API/Angular-unit handoff requires `T_UPL_SEC_01_LOCAL`, `T_UPL_SEC_01_AZURE`, `T_UPL_CONTENT_01` and `T_PLAT_NG_01`. Passing handoff evidence unblocks ENR-01R coding on the isolated integration branch once ENR-01R's other prerequisites are met. Run the mandatory INT Stage-1 connected case `T_PLAT_UPL_UI_01` after PLAT-01 and ENR-01R wiring, before any upload/storage cutover promotion. Require authenticated Angular downloads for assignment and exam fixtures, exact bytes, applicable Arabic and keyboard feedback, and foreign denial at all five viewports. Fixture readiness and PLAT handoff can be attested ahead of Stage-1 execution. Run the named case again with the final INT-04 matrix after all six feature handoffs. [PLAT test plan](../features/PLAT-01-SECURITY-RECONCILIATION/TEST-PLAN-v1.0.md)

### Allowed Files:

The proposed harness paths require sealed C-004-INT and C-017-INT grants and a named C writer. The new names below are proposed for the connected harness.

- `Masarak.slnx`
- `Masarak.Tests.Integration/Masarak.Tests.Integration.csproj`
- `Masarak.Tests.Integration/ConnectedIntegrationFixture.cs`
- `Masarak.Tests.Integration/ConnectedIntegrationTests.cs`
- `MasarkFront/MasarkFront-main/tests/integration/playwright.config.ts`
- `MasarkFront/MasarkFront-main/tests/integration/connected.spec.ts`

## TEST PLAN

### Fixtures

Run real API at `127.0.0.1:5052`, Angular at `127.0.0.1:4202` and Chromium in fresh contexts. Pin CORS or the loopback proxy, forward WebSocket upgrades and use `reuseExistingServer: false`. Resolve `MASARAK_INT01_TEST_SQL` to a fixture-owned `MasarakInt01_<runId>` catalog before starting the API. Apply actual migrations, verify ordered history, seed through test code and attest the resolved host/catalog. JWT validity follows authenticated fixture time; manipulate business deadlines through the injected test clock and named barriers. Bind the control interface to the local test process.

Seed Admin 101, assigned Math Teacher 201, foreign Science Teacher 202, linked Parent 301, unlinked Parent 302 and second linked non-purchaser 303. Students 401-405 have distinct domain IDs 1401-1405 and respectively hybrid Math, full class, unsubscribed, independent, and five-subject placements. Add formerly linked, expired, wrong-year and wrong-class fixtures and empty sets on each selective side. Seed pre-release/released exams, ambiguous provider events and cached reports. Use a signed synthetic Stripe fixture, Agora recording adapter, isolated broker or deterministic delivery double and Redis healthy/unavailable cases. External tenant proofs remain distinct.

| ID | Journey and pass criteria |
|---|---|
| `INT-01` | Anonymous dashboard visit reaches `/auth/login`. Each role logs in, receives its proper profile and menu, renews with refresh rotation, and logs out with local and server revocation. Visit another role's route as an authenticated user and expire access mid-session. Assert safe redirect or denial, zero protected DOM and correct API `401`/`403`. Test public signup allowlist, cumulative auth throttling and ordinary login control. |
| `INT-02` | Linked parent selects eligible Math class, checkout options and one payable request. Signed webhook and browser verification converge to one payment, subscription, placement and subjects. Exercise `202 AdminReview`, paid review, version conflicts, resume and last-seat races. Second linked/nonlinked/former purchaser, missing or contradictory proof and late paid replay after refund produce zero unauthorized writes. |
| `INT-03` | Exercise `402`, missing placement `404`, five-subject and authorized upcoming cards. Preserve default interceptor behavior for unflagged calls. Query foreign detail/token/hub/assessment with stale positive cache or Redis outage. Assert no unentitled course, grade, token, join or attendance. |
| `INT-04` | Authorized teacher edits and publishes a validated draft and restores a FillInBlank key. Student restores attempt and revision after reload and both lost-save outcomes. Race save/submit/expiry using explicit barriers. Verify withheld JSON and UI, released `8/12` mixed result and linked parent aggregates at the exact clock boundary. Include foreign actor, protected legacy attachment and assignment download cases, with a distinct required evidence key for `T_PLAT_UPL_UI_01`. |
| `INT-05` | Teacher starts room. Drive browser grant, student join, draw, revoke and reconnect. Verify HTTP negotiation, actual WebSocket `101`, token fields and one attendance row. Wrong class/subject, expired, empty sets and foreign teacher produce zero denied effects. Check replacement generation and durable notice delivery. This owns connected Teacher live, Student live-join and room controls deferred from mocked ENR. |
| `INT-06` | Admin changes assignments and capacity, rejects capacity below occupied/held seats and verifies current version. Parent switches children with delayed responses and checks exact user-ID route binding, no data flash, former-link/cache denial, Sept 1 UTC normalization and Arabic layout. |

At all five sizes (`1440x900`, `1280x800`, `768x1024`, `767x800`, `390x844`), apply the [browser gate](../08_TESTING_AND_ACCEPTANCE_GATES.md#browser-gate), including real role guards, modal ARIA, keyboard focus, RTL, zero `console.error`/`pageerror`, axe with applicable rules enabled, and a strict negative-network ledger. The Stage-1 upload case uses the named commands in the PLAT test plan and a Stage-1 evidence ledger. The final run requires all six IDs (`INT-01`–`INT-06`), `T_PLAT_UPL_UI_01`, and both grading release hold cases (`EXM-GRD-ENTRY-01`, `EXM-GRD-ENTRY-02`) at each viewport, bound to the exact candidate SHA, no skips, and JSON plus `playwright-report/index.html`. Export redacted trace and screenshot evidence only.

Run the full-matrix commands from the candidate root after approved harness wiring. Use the direct Playwright commands with the fixture host supervised.

### Gate Commands:

- `dotnet build Masarak.slnx --configuration Release`
- `dotnet test Masarak.Tests.Integration/Masarak.Tests.Integration.csproj --configuration Release --no-build --logger trx`
- `npm --prefix MasarkFront/MasarkFront-main ci`
- `cd /d MasarkFront\MasarkFront-main && npx --no-install playwright test --config=tests/integration/playwright.config.ts --list`
- `cd /d MasarkFront\MasarkFront-main && npx --no-install playwright test --config=tests/integration/playwright.config.ts --retries=0 --workers=1`

### Evidence and recovery

Require exit 0 and the [evidence ID gate](../08_TESTING_AND_ACCEPTANCE_GATES.md#evidence-id-command). Stop promotion on failure. Capture safe status and DB evidence, close browser and SQL connections, stop run-owned processes, delete run-owned auth state and verify teardown authority before removing the owned SQL fixture. Quarantine ambiguous fixtures and rerun from fresh setup after a bounded repair.

## ANTIGRAVITY BRIEF

Implement the proposed INT-GATE-01 harness on the approved SHA within the exact paths above after founder and QA lease approval. Wire one disposable SQL fixture and supervise loopback processes. Execute the named Stage-1 upload case on the combined PLAT-01 and ENR-01R candidate before any cutover promotion. Execute the six journeys and complete case/viewport manifest at final acceptance. Use actual authenticated HTTP and WebSocket product traffic. Record provider boundaries and keep external test-tenant evidence separate. Guard catalog ownership before initialization and teardown. Return actual discovery, exit codes, structured evidence, sanitized report paths and any blocked cases. Preserve existing mocked discovery and snapshots.
