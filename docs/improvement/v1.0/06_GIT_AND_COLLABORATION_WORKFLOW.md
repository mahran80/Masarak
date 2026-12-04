# Git and collaboration workflow

**Proposed operating policy.** The inspected refs are local evidence. Branch protections and private repository settings require founder verification on GitHub before publication.

## Branches, commits and approvals

| Branch | Purpose and required approval |
|---|---|
| `main` | Protected released baseline. Promote via reviewed release PR from `integration/masarak-next`. No direct pushes or deletion |
| `integration/masarak-next` | Protected candidate. Require relevant CI checks, refreshed approval after a head change, peer founder approval and resolved review threads |
| `feature/a/<task-id>` | A-owned operations/commercial branch from the accepted integration SHA |
| `feature/b/<task-id>` | B-owned learning/assessment branch from the accepted integration SHA |
| `integration/c/<task-id>` | Custodian’s reconciliation, schema, contract or platform task |

Commit convention: `type(scope): concise change [TASK-ID]`, for example `fix(enrollment): preserve payable seat holds [ENR-01R-PAYMENT-SEATS]`. Keep feature, schema and tests reviewable together when required for integrity. Record the versioned plan and source provenance in the PR. A task is approved for Git writes only by explicit human action. Obtain an independent Codex review with recorded verdict and the other founder’s human approval. Code owners sign off on schema and shared-contract semantics. Green CI and peer approval must apply to the SHA promoted.

## Required PR body

```markdown
## Task and approvals
- Task ID, owner, peer founder, plan and test plan versions
- Approved base SHA, final SHA, schema head and lease record
- Human approval and independent Codex verdict with reviewed SHA

## Change and compatibility
- Exact allowed/changed paths and provenance
- API, event, role and migration effects
- Security/payment/entitlement acceptance and remaining blockers

## Evidence
- Gate commands, exit codes, executed IDs, skips and failures
- SQL history and model parity where applicable
- Unit, mocked browser, connected browser and provider test-mode classification
- Pre/post manifest references and sanitized reports

## Release and recovery
- Upstream/downstream PRs and merge order
- Approved rollout, recovery and migration posture
```

## Reconciliation and merge order

1. Inventory both worktrees and protect existing dirty work. Verify an owner-approved backup. Use the committed publish tip as the input to a new approved isolated candidate. For every imported path or hunk record source SHA/worktree, destination, reason, owner, reviewer and disposition. Review individual overlaps in DI, hub, session, student access, error handling and tests.
2. Carry forward reviewed SEC and Agora behavior and resolve PLAT-01 identity, dev-route, error, private-file and notification concerns. Integrate A’s repaired ENR package, carry whiteboard generation fixes across the entitlement changes, and validate the schema and relevant feature tests. Release may require the full A gate even when staged integration occurs earlier.
3. Confirm accepted ENR head and unsuppressed model parity before B scaffolds EXM. Under one schema lease integrate the revision migration, designer, model and feature changes. C checks exact forward DDL. Merge downstream parent UI after B’s released grade contract. Preserve prior applied migration IDs and avoid unrelated schema changes.
4. Exercise connected INT-01 through INT-06, relevant EXM and ENR suites, four-role navigation and RTL, plus provider test-mode evidence where applicable. A baseline exception cannot make a promotion green. An unresolved Critical/High authorization, payment, data integrity or security issue blocks release.
5. For publication use a jointly approved private repository and provenance manifest. The clean-root option is an architecture proposal that limits carried history. The earlier publication plan retains ancestry and supports legacy PR compatibility. Inspect reachable history for the exact upload and verify credential remediation before either option. `6e8ff60` is already reachable through some local remote-tracking refs, including `origin/TestingMahran`. Do not assume its exposure was local-only. `f261b2d` is reachable from the publish tip. GitHub state and active credential status require separate evidence. Exclude local traces, scratch, generated output, copied runtimes, user data and secrets from the publication candidate. [Publication plan](../../GIT_PUBLICATION_PLAN-v1.1.md) · [Security risk register](../../SEC-01-PUBLICATION-RISK-REGISTER-v1.0.md) · [Architecture recommendation](specialist-reports/system-design-architect.md)

### Gate Commands:

Run in the approved candidate, with `$env:MASARAK_APPROVED_BASE_SHA` set to the task base and an approved SQL fixture bound before the EF or API gates. Each applicable command must exit `0`, and the native result must include required nonzero test execution.

```powershell
git diff --check "$env:MASARAK_APPROVED_BASE_SHA..HEAD"
dotnet build Masarak.slnx --configuration Release
dotnet test Masarak.Tests/Masarak.Tests.csproj --configuration Release --logger trx
dotnet test Masarak.Tests.HybridEnrollment/Masarak.Tests.HybridEnrollment.csproj --configuration Release --logger trx
dotnet ef migrations has-pending-model-changes --project Masarak.Infrastructure/Masarak.Infrastructure.csproj --startup-project Masarak.API/Masarak.API.csproj --context Context --configuration Release --no-build
npm --prefix MasarkFront/MasarkFront-main run build
npm --prefix MasarkFront/MasarkFront-main run test -- --watch=false
```

From EXM integration, add `dotnet test Masarak.Tests.ExamLifecycle/Masarak.Tests.ExamLifecycle.csproj --configuration Release --logger trx`. This project is proposed and its connected test class must propagate the browser result. `INT-GATE-01` must pin the connected config/runner command and provider fixture command before promotion. Separate publication gates require a pinned tree and reachable-history scanner invocation in the approved publication runbook, verified repository privacy, zero unresolved secret findings and checked backup/restore evidence. Approval for a scan or migration rehearsal does not authorize a push or deployment.

## Release, rollback and hotfix

C records the exact release SHA, expected previous/current migration IDs, test evidence, configuration compatibility and approved restore procedure. After approval and green main checks, create an annotated release tag following the agreed `vMAJOR.MINOR.PATCH` convention and attach the release record. Promote only the reviewed immutable SHA.

If release fails, stop promotion. Revert through a reviewed PR or redeploy the last approved compatible build under authorized recovery. Keep the additive EXM column and preserve ENR payment records. If rollback would restore disclosure or incorrect access, pause the affected workflow with owner approval before restoring code. A database restore, destructive migration or forward repair needs its own approval and verified backup.

For an urgent production issue, the owners approve a narrow fix from the released SHA in a C integration task, apply targeted security/regression and compatibility gates, obtain peer and independent Codex review, merge through a reviewed release PR, then forward the fix to integration through review. Record any emergency evidence that remains pending and gate subsequent promotion on it.

`git reset --hard`, `git clean -fd` and force-push are banned. Commits, pushes, merges, rebases and branch switches require explicit approval. Never discard teammate changes. [Git delivery policy](../../GIT_DELIVERY_POLICY-v1.0.md) · [Permanent rules](../../PERMANENT_AGENT_RULES-v1.0.md)
