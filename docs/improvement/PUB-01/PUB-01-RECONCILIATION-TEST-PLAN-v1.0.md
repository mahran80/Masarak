# PUB-01 Focused Source Reconciliation Test Plan v1.0

**Status** — Proposed. No tests were executed while authoring this plan. The 31 first-party scanner findings are prior candidate evidence. `gitleaks` and `trufflehog` are currently `BLOCKED` pending approved provisioning.

## Preconditions and evidence

Run against the approved isolated candidate assembled from detached `c5a4ad2d6d1e5c5d6ff14030b095c68fb9f8ca49`. Record its approved tree identifier and verify the same tree goes into the final parentless publication commit. Store TRX, browser artifacts, database evidence, and scanner logs in a private location outside all source and publication trees. Limit evidence to synthetic identifiers and redact headers, token bodies, credentials, and payment details.

Use the candidate’s .NET SDK, EF tool, Node/npm and browser requirements. The inspected backend targets `net9.0`. The frontend is under `MasarkFront/MasarkFront-main`. Use only approved disposable test services and synthetic identities. Verify SQL Server targets before executing tests or migrations. Infrastructure and provider prerequisites must be ready before connected tests run.

For every native process, capture the actual exit code immediately, before another command runs. In PowerShell, check `$LASTEXITCODE` after each native invocation. Record command, working directory, tool version, target tree, output location, and result. A normal command passes on exit `0` plus its assertions and required test counts. A skipped or zero-test required case fails acceptance. A missing approved tool, environment, or required automated case is `BLOCKED`. Scanner exit semantics and Git probes with expected nonzero statuses are specified below.

## Test cases

### `T_PUB_01` — Backend Release build and solution registration

**Fixture and preconditions** — Assembled candidate, approved SDK and package access or restore cache.

**Run**

```powershell
dotnet sln Masarak.slnx list
dotnet build Masarak.slnx --configuration Release
```

**Assert** — Both commands exit `0`. The solution lists the API, Application, Domain, and Infrastructure projects and exactly one entry for each of `Masarak.Tests/Masarak.Tests.csproj` and `Masarak.Tests.HybridEnrollment/Masarak.Tests.HybridEnrollment.csproj`. The solution compiles with the reconciled interfaces, DI registrations, migration metadata, and the SEC test assembly access.

### `T_PUB_02` — Angular build and unit tests

**Fixture and preconditions** — Approved frontend `package.json` and matching lockfile, candidate frontend directory as the working directory, and the supported Node/npm toolchain.

**Run**

```powershell
npm ci
npm run build -- --configuration production
npm run test -- --watch=false
```

**Assert** — Each exit is `0` and the unit run executes a nonzero number of cases. Check the subscription service, checkout success/cancel, plans, route guards, and shared SignalR fixtures. Confirm the UI consumes the reconciled DTOs and displays distinct outcomes for paid review, unpaid admin review, and failed or expired checkout. No lockfile drift is permitted during validation.

### `T_PUB_03` — SEC-01 regressions

**Fixture and preconditions** — Publication `LiveSessionAuthorizationTests.cs`, `DatabaseSeederSecurityTests.cs`, and `JwtValidationTests.cs`. Use isolated room state, mock transport failure controls, and deterministic concurrency barriers. Configure synthetic startup and signing inputs.

**Run**

```powershell
dotnet test Masarak.Tests/Masarak.Tests.csproj -c Release --no-build `
  --filter "FullyQualifiedName~.Security." `
  --logger "trx;LogFileName=pub-sec.trx" --results-directory "$pubEvidence"
```

**Assert** — Exit `0` and executed tests in each of the three classes with zero required skips. Verify assigned and unassigned teachers, wrong-class and expired students, enrollment plus qualifying subscription, and whiteboard role restrictions. Verify last-connection presence, no allocation on unknown leave, generation isolation for delayed events and grants, lease cleanup after failure, and membership rollback when group registration fails. Confirm the API denial maps to the safe 403 envelope, signing safeguards remain active, and the seeder rejects unsafe privileged defaults.

### `T_PUB_04` — ENR-01 functional and security regressions

**Fixture and preconditions** — Main ENR test imports, isolated test host and provider doubles for payment, linked and unrelated parents, children, distinct sections and subjects, and controllable payment and hold state.

**Run**

```powershell
dotnet test Masarak.Tests.HybridEnrollment/Masarak.Tests.HybridEnrollment.csproj `
  -c Release --no-build --filter "FullyQualifiedName!~T_ENR_SQL_" `
  --logger "trx;LogFileName=pub-enr.trx" --results-directory "$pubEvidence"
```

**Assert** — Exit `0` and execute the required `T_ENR_01` through `T_ENR_13` and `T_ENR_SEC_01` through `T_ENR_SEC_03` cases. Verify reservation, rollback, conflicting requests, review outcomes, expiry, subject filtering, payment-signature verification, and webhook/browser return convergence. Rejected checkout or verification attempts produce no seat, subscription, payment, or enrollment mutation. Replay produces one logical settlement. Full curriculum remains compatible. Capture any payment or HTTP invariant absent from the existing suite as required supplemental evidence under `T_PUB_07`.

### `T_PUB_05` — SQL Server integration and transactional consistency

**Fixture and preconditions** — The imported SQL fixture targets `.\SQLEXPRESS`. Before launch, verify the resolved server is the approved disposable SQL Server instance, that the runner can create its isolated per-run databases, and that teardown is authorized for those exact databases. Use separate DbContexts for competing operations and a fresh read for final state. If the available instance differs, the gate stays `BLOCKED` pending an approved fixture adjustment.

**Run**

```powershell
dotnet test Masarak.Tests.HybridEnrollment/Masarak.Tests.HybridEnrollment.csproj `
  -c Release --no-build --filter "FullyQualifiedName~T_ENR_SQL_" `
  --logger "trx;LogFileName=pub-sql.trx" --results-directory "$pubEvidence"
```

**Assert** — Exit `0`, all ten `T_ENR_SQL_01` through `T_ENR_SQL_10` cases execute, and SQL Server was actually used. Verify schema/index creation, committed holds, rollback, expiry and retry, duplicate callbacks, paid review, final payment/subscription/class consistency, parent-versus-admin concurrency, and rowversion conflicts. For last-seat races, verify only one placement consumes the seat and capacity remains valid. Verify that the fixture database inventory after teardown matches the approved lifecycle. Record cleanup failures and fail the gate even when the test process exited `0`.

### `T_PUB_06` — Mocked and connected browser verification

**Mocked run** — Use the approved, hash-pinned mock sources from the implementation plan, either in the candidate or in a disposable QA checkout of the same tree. From the frontend working directory, with the locked browser executable available, run:

```powershell
npx --no-install playwright test tests/e2e/specs/auth.spec.ts `
  tests/e2e/specs/role-access.spec.ts tests/e2e/specs/enr-01.spec.ts
```

Require exit `0` and nonzero cases for all three specs. Verify role routes, parent child selection, plan and subject/section selection, review and failure rendering, and the ENR mobile/RTL journey. Label all results from mock auth and response interception **mocked**.

**Connected run** — Start the reconciled frontend, API, SignalR endpoint, and approved disposable SQL Server fixtures. Use real test-account sign-in and an approved Stripe test-mode path for the payment-return scenario. Use approved nonproduction live-session integration settings. Run the pinned connected browser suite through a native Playwright invocation that names its exact config, spec files and projects. Record that command in the execution inventory before running. The checked ENR spec uses mocked auth. If a connected suite is unavailable, record this leg as `BLOCKED` until the developer approves a connected harness and its exact paths.

Require Playwright exit `0`, nonzero connected cases, and observed API/SignalR requests and persisted state. An admin resolves a review, an assigned teacher starts the session, an entitled student opens the correct live session, and a linked parent verifies only their own checkout. Confirm an ineligible student receives denial and the parent view updates from server state. Capture request statuses and state transitions with credentials and tokens omitted. Both legs must pass.

### `T_PUB_07` — Authorization and entitlement consistency

**Fixture and preconditions** — Use two classes in the same grade, two subjects, separate teacher assignments, an active PerSubject placement, a FullCurriculum placement, and synthetic Student, Teacher, Parent, and Admin identities. Include valid and invalid subscriptions in both orders. Drive HTTP and SignalR against the same fixture via the existing integration tests and the approved connected runner.

**Run and assert** — Require native exit `0` for the mapped test commands from `T_PUB_03`, `T_PUB_04`, and `T_PUB_06`. Record case-to-result mappings for the following matrix. If existing tests and the approved runner omit a required row, keep the gate `BLOCKED` until a bounded test addition is approved and run.

| Case | Required outcome |
|---|---|
| Active exact class, correct placement subject and qualifying live subscription | Course and schedule expose only permitted subjects. Session detail, live token and hub join allow the same permitted live session. |
| Same grade but wrong class, inactive placement, missing teaching assignment, or absent placement | Deny session, token, and join. No token-provider call and no room membership on denial. |
| Empty or mismatched placement subject list, or empty or mismatched purchased PerSubject list | No unauthorized subject in course/schedule results. Deny session, token, and hub join for that subject. |
| Expired, future, inactive, or non-live plan, and multiple subscriptions in either order | Live access requires some active qualifying subscription. A qualifying Monthly or FullCurriculum plan preserves eligible access. A PerSubject placement still limits its subjects. |
| Authorized user, session outside live state | Agora token issuance is denied with the established response. Existing schedule and detail behavior is preserved. |
| Missing or invalid caller, wrong purchaser, revoked or unrelated parent link | Existing unauthenticated/forbidden behavior is enforced. Return verification, child operations, and child grades confer no unauthorized data or state changes. |
| Lost enrollment or entitlement after whiteboard permission was granted | Student whiteboard use is denied. The denial yields no broadcast and does not alter an unrelated room or generation. |
| Expected denial and injected service or provider failure | Check status and client-safe envelope. Response bodies contain no exception type, raw exception message, credential material, or provider payload. |

### `T_PUB_08` — EF migration and runtime model consistency

**Fixture and preconditions** — An approved EF Core 9 CLI, candidate Infrastructure project and API startup project, the `Context` DbContext, and two disposable SQL Server databases. One starts empty. The other represents the Publication migration level immediately before ENR-01 with synthetic retained data. Resolve the predecessor migration from the actual candidate list. Supply test-only connection and startup configuration without logging it. The imported SQL fixture suppresses `PendingModelChangesWarning`, so require a separate unsuppressed model check.

**Run from the candidate root**

```powershell
dotnet ef migrations list --project Masarak.Infrastructure `
  --startup-project Masarak.API --context Context --configuration Release

dotnet ef migrations has-pending-model-changes --project Masarak.Infrastructure `
  --startup-project Masarak.API --context Context --configuration Release

dotnet ef migrations script --idempotent --project Masarak.Infrastructure `
  --startup-project Masarak.API --context Context --configuration Release `
  --output "$pubEvidence/pub-migrations.sql"
```

Also run `dotnet ef database update --project Masarak.Infrastructure --startup-project Masarak.API --context Context --configuration Release` separately with the approved startup configuration for each isolated database. Verify and record the resolved target before each invocation.

**Assert** — Every process exits `0`. The pending-model check reports no difference with warning handling intact. The migration list contains exactly one `20261121000000_AddHybridEnrollment`. Review its designer, snapshot, and generated SQL against the current model. Verify clean install and predecessor upgrade, existing ProfileFields mappings and fixture rows, expected keys and FKs, rowversion, and uniqueness for open enrollment requests without losing retained data. Keep generated SQL and database state evidence outside Git.

### `T_PUB_09` — Secret scanning, rotation, and clean history

**Fixture and preconditions** — Privately exported exact publication tree and local parentless repository, pinned `scan-secrets.mjs`, and approved installations of `gitleaks` and `trufflehog`. Require evidence that the SMTP credential from `origin/main@f261b2d` and the Agora credentials from `origin/TestingMahran@6e8ff60` and `origin/Fixes@a57d6da` were rotated and revoked before publication. Record tool versions and validate their configured finding and error exits using synthetic fixtures.

**Run from the intended scan roots**

```powershell
node "$pubPinnedScanner" "$pubExportDir"
gitleaks dir --redact=100 --exit-code 1 "$pubExportDir"
gitleaks git --redact=100 --exit-code 1 --log-opts=--all "$pubRootRepo"
```

From the parentless repository root, run:

```powershell
trufflehog git file://. --no-verification --fail --results=verified,unknown,unverified
```

Verify the provisioned TruffleHog version accepts the result modes before running and protect its output as sensitive. Scan the same tree and refs that will be published. Keep the first-party scanner outside the export.

**Assert** — The Node scanner’s `0` means zero findings, `1` means findings requiring disposition, and `2` means scan failure. Reconcile all prior 31 hits by redacted location and rule and record whether each remains, was excluded, or is an independently verified false positive. Prior categories included UI `showPassword`, a runtime generator, synthetic seeder tests, and test payloads. Review each current finding individually. A raw exit `1` may earn a reviewed pass only when every remaining finding is documented as a false positive and explicitly accepted by the reviewer. Keep the raw code unchanged in evidence.

Require successful Gitleaks directory and history scans and the TruffleHog history scan with zero unresolved findings. A findings or execution-error code blocks acceptance until resolved and rerun. `gitleaks` and `trufflehog` stay `BLOCKED` until provisioned. A clean scanner result and private visibility do not replace provider rotation or ancestry verification.

### `T_PUB_10` — Git diff hygiene, source preservation, and publication identity

**Fixture and preconditions** — Approved operation inventory, worktree fingerprints at intake, candidate preimage and postimage hashes, staged tree, and approved parentless publication repository.

**Run and assert**

- Run `git status --porcelain=v1 --untracked-files=all`, `git diff --check`, `git diff --cached --check`, `git diff --name-status`, `git diff --cached --name-status`, and `git ls-files` in the candidate. Require exit `0` and compare the outputs to the approved inventory. Check no unexpected untracked source, file deletion, rename, staged change, whitespace error, or conflict marker. Recheck original branches, HEADs, dirty status, index fingerprints and source SHA-256 values against intake.
- Run `git check-ignore --no-index -q -- <path>` per probe. Require `0` for each excluded artifact and representative build, browser and cache paths. Require `1` for the ENR migration source, designer, snapshot, and a representative future migration path. Treat any other code as a tooling failure. Separately inspect `git ls-files` to prove that tracked exclusions are absent. Confirm the required docs, workflow files and migration sources are present in the intended index.
- In the approved local publication repo, require exit `0` from `git rev-list --count HEAD`, `git rev-list --parents -n 1 HEAD`, `git for-each-ref`, and `git rev-parse 'HEAD^{tree}'`. Require a commit count of one, no parent hash on the root line, only intended refs, and equality with the candidate’s approved staged tree ID. Confirm the release root has no inherited source history.
- After authorized publication, verify private visibility and use `git ls-remote <approved-private-remote> refs/heads/main` to verify that `main` matches the approved root commit. Record the exit code, remote identity, and matching SHA.

## Release decision

Run `T_PUB_01` first, then the independent frontend and backend suites. Run SQL and EF checks before connected validation. Repeat the gates affected by any change, and rerun secret scanning and Git hygiene against the exact root before push. Any change to the approved tree invalidates its release approval until the affected evidence has been refreshed.

Require `T_PUB_01` through `T_PUB_09` and the pre-push portion of `T_PUB_10` to pass before push. Require the post-push check to pass before declaring publication complete. The evidence packet records fixture identities, native exits, test counts, findings and dispositions, original-worktree verification, the final commit/tree IDs, credential rotation confirmation, and the independent review verdict.
