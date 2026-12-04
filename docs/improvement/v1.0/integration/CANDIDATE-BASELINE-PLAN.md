# COLLAB-01-B3 Candidate Baseline Plan

**Decision:** Synthesize on a new isolated worktree from `c5a4ad2d6d1e5c5d6ff14030b095c68fb9f8ca49`. Adopt the four existing publication commits as the local starting history. Prefer a separate private GitHub root for the final vetted tree. SEC-01 Cycle 3 and ENR-01 are both `CHANGES_REQUESTED`. PLAT-01 below is the proposed platform security work slice based on the specialist audit and requires a versioned implementation approval.

### Allowed Files:

This batch produces the eight paths below as text for extraction. The read-only authoring session has an empty on-disk change scope.

- `docs/improvement/COLLAB-01/v1.0/integration/WORKTREE-INVENTORY.md`
- `docs/improvement/COLLAB-01/v1.0/integration/WORKTREE-RECONCILIATION-MANIFEST.md`
- `docs/improvement/COLLAB-01/v1.0/integration/PUBLICATION-SECURITY-AUDIT.md`
- `docs/improvement/COLLAB-01/v1.0/integration/CANDIDATE-BASELINE-PLAN.md`
- `docs/improvement/COLLAB-01/v1.0/integration/INTEGRATION-TEST-PLAN.md`
- `docs/improvement/COLLAB-01/v1.0/integration/MIGRATION-SEQUENCING-PLAN.md`
- `docs/improvement/COLLAB-01/v1.0/integration/SHARED-CONTRACT-REGISTER.md`
- `docs/improvement/COLLAB-01/v1.0/integration/shared-file-leases.csv`

For the **first separately approved SEC repair**, the implementation allowlist is exactly `Masarak.API/Hubs/LiveSessionHub.cs` and `Masarak.Tests/IntegrationTests/Security/LiveSessionAuthorizationTests.cs`. Their approved starting bytes come from the publication overlay. The other four publication files are imported and reviewed in the input commit. Every later slice requires its own exact change/addition/deletion allowlist and approval. The manifest and CSV identify candidates and leases, without granting a global write scope.

## Synthesis sequence

1. **Freeze source inputs.** Human owner confirms the backup or records a new verified secure backup and restore sample. The older publication plan cites Restic snapshot `a4aafea0`; that ID alone cannot cover the current dirty state. Record both `HEAD` SHAs, status, index state, and hashes of every selected tracked and untracked input. Preserve both source trees, including ENR files, publication SEC overlays, AGORA-related paths, and test evidence. Resolve worktree drift before granting leases. Grant one writer and one read-only reviewer per slice.
2. **Create the isolated candidate after approval.** In PowerShell at Main, check the destination is absent, the branch name is unused, and the source SHA resolves exactly. Use the following command. All subsequent edit, staging, and commit commands run from the candidate.
   ```powershell
   git worktree add -b integration/masarak-next ../masarak-collab01-candidate c5a4ad2d6d1e5c5d6ff14030b095c68fb9f8ca49
   git -C ../masarak-collab01-candidate rev-parse HEAD
   git -C ../masarak-collab01-candidate status --porcelain=v1 --untracked-files=all
   ```
3. **Import only the reviewed publication overlay.** Extract the six exact files in the inventory from the approved publication working-copy hashes. Verify candidate hashes match those source inputs, compare each diff to `c5a4ad2`, and verify neither original worktree changed. Stage only those six reviewed paths. Record provenance for earlier repairs separately from the two Cycle 3 paths. Commit `fix(security): carry reviewed SEC-01 repair inputs` as an integration checkpoint with the outstanding verdict still attached.
4. **Close SEC-01 Cycle 3.** Bind draw, grant and revoke to the authorized live room generation through delivery. Preserve valid join/leave, the assigned teacher, the internal reset hook and constant 403. Grant/revoke against nonexistent rooms may never create a room for delivery. Require deterministic barriers for replacement during draw, during grant, and during revoke, plus overlapping departures and an exception while lease and gate are held. Run direct general tests and preserve the AGORA-01 dynamic token and RTC behavior. Commit the reviewed two-file fix independently.
5. **Carry reconciled ENR and close its blockers.** Compare by symbol against the manifest and independently renew the exact-path allowlist. Integrate the ENR model, migration pair, snapshot, target entitlement consumers, DTOs, enrollment, settlement and approved test sources as a coherent feature. Preserve JWT startup validation, hardening in the four other SEC input paths, shared lock order, and existing Agora behavior. Repair the hold/gateway expiry gap, strict provider status/amount/currency and correlation requirements, current-link plus purchaser identity, terminal refunds, and denial for empty selected subjects. Keep Plan C’s schema lease through SQL evidence and review, then record the integrated ENR SHA and migration head. Use a separate ENR commit that builds and passes its direct suites. Use separate approved commits for Angular checkout defects and mocked QA import when either can be reviewed and validated independently.
6. **Close PLAT and affected assessment release blockers.** Approve minimal named paths per blocker from the security audit and contracts. Sequence public registration and error handling, authenticated development operations, safe uploads, and deployment boundary checks under C. Hand the accepted ENR schema to B before any EXM migration. EXM’s assessment authorization and answer-release changes require their own approved scope and verification before an integrated release containing those flows. Keep PLAT fixes, EXM, and shared QA wiring reviewable and independently traceable. Do not add unrelated token styling or later indexes to these commits.
7. **Prepare the release tree.** Audit every tracked path and every inherited artifact class. For files present at `c5a4ad2`, target `ApplicationLayer_AllCode.txt`, `masarak_seed_data.sql`, `Postman/generate_phase3.js`, `Postman/generate_phase4.js`, `Postman/generate_phase5.js`, `Postman/generate_phase6.js` in the approved hygiene deletion scope. Extend `.gitignore` only for identified runtime paths and avoid hiding legitimate EF SQL source. Check actual tracked state before staging, because ignore rules do not remove tracked objects. Preserve AGORA and SEC commits and attach per-path disposition for every ENR or shell source input.
8. **Seal the candidate.** Run applicable gates on the exact revision and retain redacted results, command exits, discovered test IDs, path/hash inventory, parent histories, schema head, and before/after checks of both original trees. Require peer review and a fresh independent Codex verdict after the last change. Stale hashes, unapproved paths, an incomplete scan, or a missed gate block promotion. On failure, quarantine the isolated candidate and repair within the approved scope. Resume from a reviewed checkpoint or create a new isolated candidate after approval.

### Gate Commands:

Use the repository root unless the block changes directories. Assert each applicable command exits `0`. Run EF/tooling and API-hosted tests only with verified disposable SQL settings. Record restore/tool versions. General and ENR suites require nonzero discovery with the expected cases executed. Select phase-specific commands after the corresponding approved project and harness are present.

```powershell
git diff --check c5a4ad2..HEAD
git --no-optional-locks status --porcelain=v1 --untracked-files=all
dotnet build Masarak.slnx --configuration Release
dotnet test Masarak.Tests/Masarak.Tests.csproj --configuration Release --logger trx
dotnet test Masarak.Tests.HybridEnrollment/Masarak.Tests.HybridEnrollment.csproj --configuration Release --logger trx
dotnet ef migrations has-pending-model-changes --project Masarak.Infrastructure/Masarak.Infrastructure.csproj --startup-project Masarak.API/Masarak.API.csproj --context Context --configuration Release --no-build
```

```powershell
Push-Location MasarkFront/MasarkFront-main
npm ci
npm run build
npm run test -- --watch=false
node tests/acceptance/verify_app_shell.js
npx --no-install playwright test --config=playwright.config.ts --retries=0
npx --no-install playwright test --config=tests/integration/playwright.config.ts --list
npx --no-install playwright test --config=tests/integration/playwright.config.ts --retries=0 --workers=1
Pop-Location
```

The shell runner exists on Publish and has no script alias in the inspected `package.json`. Validate its local prerequisites before execution. The mocked Playwright command applies after the approved mocked suite import. The connected config is proposed and must discover all six scenario IDs after its implementation. The EXM phase also requires `dotnet test Masarak.Tests.ExamLifecycle/Masarak.Tests.ExamLifecycle.csproj --configuration Release --logger trx` once implemented. Record clean status as **empty output**. `dotnet test` and Playwright exit codes alone cannot certify complete discovery.

With `$scannerPath` set to the absolute, hash-checked path of the local supplementary scanner, use the following in the approved candidate environment. Pin the approved Gitleaks release and policy before running these planned commands. Use an exact validated exception for any accepted legacy finding in Option A. Verify history scope against the upload ref manifest and repeat for every additional intended tip.

```powershell
node $scannerPath --repo .
gitleaks dir --redact=100 .
gitleaks git --redact=100 --log-opts=HEAD .
```

For excluded paths require empty output from `git ls-files -- Masarak.API/wwwroot/uploads scratch 1-trace.network report.json masarak_seed_data.sql ApplicationLayer_AllCode.txt 'Postman/generate_phase*.js' 'MasarkFront/MasarkFront-main/node-v*'`. Inspect the entire tracked-path inventory for other binary, data, auth and trace artifacts. Confirm both Agora ancestor predicates are false using `git merge-base --is-ancestor 6e8ff60 HEAD` and `git merge-base --is-ancestor a57d6da HEAD` in the source clone. These are explicit **exit `1`** negative ancestry predicates. Exit `128` is a failed precondition. In the separate root, independently determine reachable refs and verify the legacy commits are absent from the reachable graph and the tree matches the approved manifest.

## Private GitHub options

- **Option A — legacy-compatible history.** Keep the candidate parentage from `c5a4ad2` and confirm `afa2991` is an ancestor. Verify the selected private destination and exact approved push ref. Owner signs the residual-history disposition after reviewing SMTP revocation, possible PII in the seed dump, and all other history findings. If the destination holds the legacy main ancestry, use a standard reviewed PR into the integration branch and then a release PR into protected `main`. This option is blocked while inherited sensitive data remains unresolved. No change to existing remote history is required.
- **Option B — recommended for a new private founder repository.** Create a new standalone directory and initialize it with `git init --initial-branch=main` after approval. Copy only the reviewed candidate’s tracked, allowlisted bytes into it, excluding Git metadata, generated outputs and local settings. Validate exact file hashes, staging inventory, line-ending policy and build gates, then create a single approved root commit. Verify `git rev-list --count HEAD` returns `1`, record both SHAs and provenance, and repeat the tree/history security gates in the new repository. Confirm private visibility, minimal membership and planned protections. After human authorization, push only explicitly approved `main` and integration refspecs to the verified destination. Branch `integration/masarak-next` from clean `main`, require green checks and peer review, and use `feature/a/<task-id>`, `feature/b/<task-id>` and `integration/c/<task-id>` for future slices. Use an approved clone of the new private repository for ordinary PR collaboration.

## Acceptance criteria

- Zero writes to the source worktrees, and identical pre/post source refs, status and hash ledgers.
- Every candidate diff path matches the approved slice and every carried input has source provenance. AGORA-01, SEC-01 and ENR-01 behavior is verified on the candidate.
- Both historical `CHANGES_REQUESTED` verdicts have a later exact-SHA closure. PLAT and EXM release blockers are resolved on the proposed release surface.
- Approved migration order, SQL upgrade evidence and unsuppressed model parity. Every required test ID runs, with zero failures and zero skipped cases.
- Zero unapproved tracked artifacts, unresolved scanner findings or refs in the upload. Private destination, credentials and publication approval are recorded.

## ANTIGRAVITY BRIEF

> **Task:** COLLAB-01 candidate synthesis, first SEC-01 Cycle 3 closure slice. Work only after explicit human implementation approval and one Plan C lease. This brief does not initiate publication or issue a schema lease. B3 document authoring was read-only.
>
> **Working directory:** `D:\ITI\MVC\final project\Masarak\masarak-collab01-candidate`. The human or release custodian creates it from `c5a4ad2d6d1e5c5d6ff14030b095c68fb9f8ca49`, imports the reviewed six-file publication overlay, and supplies the resulting checkpoint SHA and pre-edit hashes. Verify those values, clean candidate status, the absence of another writer, and the existence of `Masarak.Tests/Masarak.Tests.csproj` before editing. Abort on mismatch. Read `AGENTS.md` if present, `docs/improvement/PERMANENT_AGENT_RULES-v1.0.md`, and `docs/improvement/SEC-01-v1.6-CODEX-FINAL-REVIEW.md` from the approved local reference tree when absent in the candidate. Treat the dirty trees as reference inputs only.
>
> **Change allowlist:** `Masarak.API/Hubs/LiveSessionHub.cs` and `Masarak.Tests/IntegrationTests/Security/LiveSessionAuthorizationTests.cs`. No additions or deletions. Preserve class-specific checks, student grant eligibility, assigned-teacher policy, release ordering, internal test-reset access and existing client event names and payloads, including the string `UserLeft`. Keep authorized draw, grant and revoke bound to the originating room generation through delivery. Ensure that a permission action against an inactive room has no observable effect and cannot allocate a new room. Do not broaden authorization or alter Agora, SQL, frontend, dependencies, routes or provider configuration.
>
> **Verification:** Add deterministic tests with explicit barriers for an in-flight draw and grant/revoke across room retirement and replacement, overlapping departure leases, and a failure while holding a room lease and gate. Validate old-generation events cannot reach the replacement, valid members still receive expected events, and room synchronization remains usable. Run `git diff --check`, `dotnet build Masarak.API/Masarak.API.csproj --configuration Release`, and `dotnet test Masarak.Tests/Masarak.Tests.csproj --configuration Release --logger trx`. Use a verified disposable fixture for any API-hosted case. Require exit `0`, nonzero named cases, no skipped required tests and no unexpected diffs. Run the supplementary scanner against the candidate only when the approved Node and scanner are available. Classify and redact evidence.
>
> **Handoff:** Return the input SHA, exact paths, per-path before/after hashes, gate commands and native exits, named test results, unresolved blockers and independent review inputs. Stop for Plan C review. The human controls commitments, subsequent ENR and PLAT slices, database migrations and private publication. Keep logs and fixtures local and redact credentials from handoff material.
