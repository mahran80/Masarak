# COLLAB-01 Testing and Acceptance Gates

All consolidated gates are proposed and `NOT_RUN`. The nine review files were read for this planning pass. No repository files were written, no tests were executed, and no implementation or release approval is implied. The grading-list link is assigned to a separate follow-up. The content-document cutover is assigned to PLAT-01 so private uploads can close as one release gate. The tracked favicon exists; `BrandLogoComponent` and the SVG favicon are proposed frozen destinations.

## Evidence and fixture rules

| Category | Required proof |
|---|---|
| Static | Approved SHA and exact path manifest, pre/post SHA-256, diff checks and schema/scan evidence where applicable. |
| Unit | Independently named cases with synthetic data and controllable UTC. Reset shared/static fixtures, including hub `ResetTrackerForTesting` before and after applicable cases under serialized fixture ownership. |
| Hosted HTTP | Real MVC/JWT/policy pipeline with recording provider doubles as appropriate. Record status, response shape and denied DB or provider side effects. |
| Real SQL | Actual SQL Server with migrations and independent scopes for concurrent actors. Keep `PendingModelChangesWarning` enabled and assert exact history, keys, row counts and cleanup. |
| Mocked Chromium | Angular with the existing mock harness. Require semantic assertions, requests and documented fixture responses. |
| Connected Chromium | Real loopback Angular, Masarak API, SQL and WebSocket traffic. Provider doubles sit outside the Masarak HTTP boundary. |
| External provider | Approved Stripe test tenant, Agora test project and private Azure fixture as applicable. Record correlation and durable state. Missing mandatory provider proof leaves `RELEASE_READY` blocked. |

Pin disposable SQL by lane.

| Lane | Environment variable | Owned catalog |
|---|---|---|
| PLAT | `MASARAK_PLAT01_TEST_SQL` | `MasarakPlat01_<runId>` |
| ENR | `MASARAK_ENR01_TEST_SQL` | `MasarakENR01_<runId>` |
| EXM | `EXM_TEST_SQL_CONNECTION` | `MasarakExm01_<runId>` |
| INT | `MASARAK_INT01_TEST_SQL` | `MasarakInt01_<runId>` |

The runner verifies host, database name, login restrictions, fixture run ID and teardown ownership before API startup. Use a fresh catalog per scenario where state could carry over. Quarantine ambiguous cleanup. Keep `MasarakDB` outside these lanes.

## Browser gate

Run every affected UI scenario at `1440x900`, `1280x800`, `768x1024`, `767x800` and `390x844`. Assert `document.documentElement.dir === 'rtl'`, computed RTL for Arabic prose, logical alignment and `scrollWidth <= clientWidth`. Assert sticky navigation at 768px and off-canvas navigation at 767px where the shell applies. Verify visible keyboard focus, reachable controls, labels linked by `for`/`id`, named icon actions, and alert/status roles. Modal drawers and dialogs need `role="dialog"`, `aria-modal="true"`, `aria-labelledby`, focus entry and trap, Escape close and focus restoration. Verify Arabic reading order manually.

Run `@axe-core/playwright` through the selected Playwright specs on affected states, including open modals. Require zero serious or critical WCAG 2.1 AA findings. Keep applicable WCAG 2.1 AA tags and rules enabled. Never suppress findings with rule disabling, selectors that hide changed UI, skipped cases or late audit hooks. Require zero `console.error` and zero `pageerror`; predeclare exact expected negative **network** responses separately. Fail unexpected traffic, unexpected API errors, silent missing-element assertions and empty discovery.

Retain `playwright-report/index.html`, JSON results and redacted evidence keyed to SHA, ID, viewport and run. Use synthetic identities. Restrict raw traces and attachments. Inspect trace archives, screenshots, HTML attachments, network logs and metadata for tokens, cookies, authorization headers, identifiers, response bodies and PII. Export sanitized replacements or withhold unsafe individual artifacts with their disposition recorded. Preserve gate counts and assertion results in the sanitized report.

Run from the candidate root after fixture attestation. Execute direct projects at their applicable milestone and require exit 0 and nonzero evaluated tests.

### Gate Commands:

- `git diff --check`
- `dotnet build Masarak.slnx --configuration Release`
- `dotnet test Masarak.slnx --configuration Release --no-build --logger trx`
- `dotnet test Masarak.Tests/Masarak.Tests.csproj --configuration Release --no-build --logger trx`
- `dotnet test Masarak.Tests.HybridEnrollment/Masarak.Tests.HybridEnrollment.csproj --configuration Release --no-build --logger trx`
- `dotnet test Masarak.Tests.ExamLifecycle/Masarak.Tests.ExamLifecycle.csproj --configuration Release --no-build --logger trx`
- `npm --prefix MasarkFront/MasarkFront-main run build`
- `npm --prefix MasarkFront/MasarkFront-main run test -- --watch=false`

### Browser execution

Run the exact browser commands from the affected package and connected test plans. Configure or stage Playwright reports under the run's evidence root with the canonical `playwright-report/index.html` relative path. Keep existing baseline browser projects configured for their original suites. The changed specs can parameterize their five required sizes inside the selected Chromium project.

## TEST PLAN

| Gate | Acceptance |
|---|---|
| `B2-DOC-01` | Parse literal file delimiters. Require one closed block per approved path, no duplicates, no paths outside scope and no content outside blocks. Negative controls cover missing/duplicate blocks and an out-of-scope path. |
| `B2-DOC-02` | Parse the 15-column tracker with ten unique task IDs for the historical B2 fixture, align owners, branches and prerequisites, and resolve all non-pending package links. Save the CSV with CRLF. Validate unique lease IDs, concrete paths, singular roles and the serial graph. Current tracker and lease counts are specified in the [FIX3 test plan](00_README_START_HERE.md#test-plan). |
| `B2-DOC-03` | Check routing and manifest claims against the local runner. Test unapproved additions, a missing sealed manifest and the two-repair limit. |
| `B2-DOC-04` | Map every Critical and High review row to a clause, test or explicit permitted deferral and blocker. Simulate an unresolved secret finding and unauthorized path. Both fail promotion. |
| `B2-DOC-05` | Check source links, existing templates and package requirement identifiers against their trace references. Preserve legacy evidence IDs and register current gate aliases explicitly. |
| `COLLAB-ENR` | Require the layer-specific ENR-01R release IDs, `T_ENR_REM_01`-`09` evidence at the layers specified in the catalog, `PERF-ACC-A1`, `A2`, `A3_SQL`, `A3_UNIT` and ENR connected/provider proof. One seat winner at most, zero unauthorized writes, terminal refund. |
| `COLLAB-SEC` | Require PLAT boundary cases, ENR-02 `T_SEC_ROOM_10`-`12` and INT-01/05. Zero protected leakage, unauthorized token/group/writes or cross-generation messages. |
| `COLLAB-EXM` | Require `T_EXM_01`-`18`, `T_EXM_SQL_01`-`04`, `T_EXM_A_CONTRACT_01`, all `T_EXM_B_UI_01` subcases and `E2E_EXM_01`-`04` at all five sizes. Exactly one canonical attempt, ordered finalization and zero early result data. |
| `COLLAB-WEB` | Require ENR `UI_ENR_*`, `T_STU_01`-`05`, `T_STU_UNIT_01`, EXM browser cases, `T_PLAT_UPL_UI_01` and INT-01-06. Apply the browser gate to each affected state. |
| `COLLAB-REL` | Require passes on the exact outgoing candidate, verified backup, closed blockers, scan/credential evidence, approved refs and independent `READY`. |

### Evidence ID command

The runner creates `required-cases.csv` (`CandidateSha,RunId,Key`) with unique `Key` values from the approved test catalog. `observed-cases.csv` (`CandidateSha,RunId,Key,Outcome`) is a normalized ledger from native TRX XML and Playwright/Vitest JSON for that exact run. Both files MUST match the non-empty trusted execution metadata (`$expectedSha` and `$expectedRunId`)—empty, stale, missing, or mismatched ledgers are rejected. After producing those two run-scoped files, execute the following as a PowerShell gate from the evidence root (passing `$expectedSha` and `$expectedRunId`):

```powershell
if ([string]::IsNullOrWhiteSpace($expectedSha) -or [string]::IsNullOrWhiteSpace($expectedRunId)) { exit 1 }
$requiredCases = @(Import-Csv -LiteralPath required-cases.csv)
$observedCases = @(Import-Csv -LiteralPath observed-cases.csv)
if (!$requiredCases.Count -or !$observedCases.Count) { exit 1 }
if (@($requiredCases | Where-Object { [string]::IsNullOrWhiteSpace($_.CandidateSha) -or [string]::IsNullOrWhiteSpace($_.RunId) -or $_.CandidateSha -cne $expectedSha -or $_.RunId -cne $expectedRunId }).Count) { exit 1 }
if (@($observedCases | Where-Object { [string]::IsNullOrWhiteSpace($_.CandidateSha) -or [string]::IsNullOrWhiteSpace($_.RunId) -or $_.CandidateSha -cne $expectedSha -or $_.RunId -cne $expectedRunId }).Count) { exit 1 }
if (@($requiredCases | Group-Object Key | Where-Object Count -ne 1).Count) { exit 1 }
if (@($observedCases | Where-Object { !$_.Key -or $_.Outcome -ne 'Passed' }).Count) { exit 1 }
foreach ($requiredCase in $requiredCases) {
    if (!$requiredCase.Key -or @($observedCases | Where-Object Key -CEQ $requiredCase.Key).Count -ne 1) { exit 1 }
}
exit 0
```

Use missing, duplicate, wrong-layer, wrong-viewport and failed-result fixtures to validate the gate. Preserve native outputs for independent comparison. A missing harness or unbuilt normalization remains a blocked gate.

## Promotion and recovery

`PLANNED → APPROVED → IN_PROGRESS → IMPLEMENTED → TEST_VERIFIED → REVIEW_VERIFIED → RELEASE_READY`. Record `BLOCKED` with the last verified milestone when a mandatory gate remains open. Retain genuine test failures, repair within the approved lease at most three times (unless a task specifies fewer), rerun on a fresh fixture and report any continuing issue with exact evidence. Human approval, custodial review and independent Codex `READY` apply to the same candidate SHA.
