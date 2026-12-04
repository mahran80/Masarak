# PUB-01 Focused Source Reconciliation Implementation Plan v1.0

**Status** — Proposed for developer approval. Planning was read-only. No files were modified, no tests ran, and no credentials or remote repositories were changed.

## Objective and source evidence

Assemble an isolated candidate that combines SEC-01 authorization and room-lifecycle safeguards with ENR-01 hybrid enrollment and subject restrictions. Preserve the approved planning and workflow inputs. Publish the verified tree as a new root commit after credential rotation and release approval.

| Worktree | Branch and HEAD | Working-copy evidence |
|---|---|---|
| Main, `D:\ITI\MVC\final project\Masarak\Masarak` | `ai/sequential-setup` at `9133194adcf1c19de1d92ff7fb198cca40228af4` | 57 unstaged tracked changes plus untracked ENR-01 and collaboration material. Main also has other local untracked paths, so inventory imports by exact path. |
| Publication, `D:\ITI\MVC\final project\Masarak\masarak-publish` | `publish/masarak-clean` at `c5a4ad2d6d1e5c5d6ff14030b095c68fb9f8ca49` | Six unstaged SEC-01 files. The working copies supply the SEC-01 changes. |
| Candidate, `D:\ITI\MVC\final project\Masarak\masarak-pub-candidate` | Detached at `c5a4ad2d6d1e5c5d6ff14030b095c68fb9f8ca49` | Zero dirty status lines at intake. The commit descends from `afa2991`. |

All six overlap hash pairs below were checked against working-copy bytes. The SHA-256 prefixes are intake identifiers. Capture full SHA-256 values in the approved execution inventory.

## Exact CREATE, MODIFY, COPY, and exclusion boundaries

### CREATE

The two planning deliverables are the only newly authored repository files in this packet. The developer may save them at the following paths and supply their reviewed bytes for candidate assembly.

- `docs/improvement/PUB-01/PUB-01-RECONCILIATION-IMPLEMENTATION-PLAN-v1.0.md`
- `docs/improvement/PUB-01/PUB-01-RECONCILIATION-TEST-PLAN-v1.0.md`

Paths absent from the candidate that are added from a source worktree are COPY operations. Test outputs, checkpoints, and execution inventories live in a private location outside the source and publication trees. Any new test source or change beyond the six MODIFY paths requires a separate exact-path approval.

### MODIFY

| Exact path | Main SHA-256 prefix | Publication SHA-256 prefix | Starting version |
|---|---|---|---|
| `Masarak.API/Controllers/StudentAcademicController.cs` | `61AEC334A9043757` | `B54D18BEA7FBE594` | Publication working copy |
| `Masarak.Infrastructure/Services/SessionService.cs` | `E3A96C0252A9F0FD` | `824133B37F9036F1` | Publication working copy |
| `Masarak.API/Hubs/LiveSessionHub.cs` | `8B7A01C030652775` | `30A942B7875DFA69` | Publication working copy |
| `Masarak.API/Controllers/SecuredControllers.cs` | `ABB493FB70E7FB11` | `12A2182D33A45521` | Publication working copy, importing Main caller-aware actions |
| `Masarak.slnx` | `72EC233A4EC3DC88` | `8DC6E6B599E4A028` | Candidate solution plus both test references |
| `.gitignore` | `1A64240B5A790BD6` | `476599D7337CAFF2` | Publication hygiene rules plus the targeted exclusions below |

### COPY from Publication working copies

Three of the six dirty SEC-01 files are in MODIFY. Copy the other three byte-for-byte.

| Exact path | Publication SHA-256 prefix |
|---|---|
| `Masarak.API/Extensions/GlobalExceptionMiddleware.cs` | `FDA1C394C6923007` |
| `Masarak.API/Masarak.API.csproj` | `7D3FB96C88124FBA` |
| `Masarak.Tests/IntegrationTests/Security/LiveSessionAuthorizationTests.cs` | `7278A153DA570224` |

The candidate already carries the committed `Masarak.Tests/Masarak.Tests.csproj` and its committed sources. Preserve those paths, the secure application startup and seeding from Publication, and the existing project and test contracts.

### COPY the non-overlapping reconciliation sources

Use the 179 unique, literal file paths in the core tables of `docs/improvement/COLLAB-01/v1.0/integration/WORKTREE-RECONCILIATION-MANIFEST.md`, SHA-256 `F4F7CA50D9AF277FF28AFF820A1D7C4C6E458C87E90AB1C89EA594E67D517E8E`. The core ends at “Additional input checks outside the 179-row core.” This pinned list is the path allowlist for the source reconciliation. Apply these precedence rules when preparing the exact operation inventory:

1. Remove the six MODIFY rows and the three Publication COPY rows from core processing. Retain candidate bytes on rows whose disposition selects the Publication baseline. Preserve the Publication dependency and lockfile pair unless a separate dependency approval changes both.
2. For each remaining approved ENR-01 row that selects Main, map the literal repository-relative path to the same candidate path and pin the Main working-copy bytes. Keep the imported domain, application interfaces and DTOs, services, API wiring, Angular sources, and test slices together. Explicitly record `COPY Main` or `KEEP Candidate` for every core row.
3. Record rows proposing additional edits, sanitization, or a mixed version as pending if the source selection alone cannot satisfy the stated disposition. This includes any non-overlap DI, middleware, fixture, or payment corrections required by verification. Obtain approval of exact paths and intended edits before applying such corrections. The 179-row inventory is a comparison and import boundary, and the six-path MODIFY table is the edit boundary.
4. Treat `Masarak.Domain/Entities/HybridEnrollmentRequest.cs`, `Masarak.Domain/Enums/Phase6Enums.cs`, `Masarak.Infrastructure/Persistence/Context.cs`, `Masarak.Infrastructure/Persistence/Migrations/20261121000000_AddHybridEnrollment.cs`, `Masarak.Infrastructure/Persistence/Migrations/20261121000000_AddHybridEnrollment.Designer.cs`, and `Masarak.Infrastructure/Persistence/Migrations/ContextModelSnapshot.cs` as one compatibility unit. Verify the final model also preserves Publication’s existing schema, including ProfileFields. Copy `Masarak.Infrastructure/Services/HybridEnrollmentService.cs` and the three listed `Masarak.Tests.HybridEnrollment` files with the same source inventory.

### COPY the approved plans and workflow files

Use Main working-copy bytes for the following literal paths. Record `KEEP` if the candidate already has the same bytes.

- `00_Master_Roadmap.md`
- `IntegrationMap.md`
- `Phaseprogress.md`
- `docs/improvement/EXM-01-ARCH-TEST-PLAN-v1.0.md`
- `docs/improvement/EXM-01-DIAGNOSTICS-v1.0.md`
- `docs/improvement/EXM-01-IMPLEMENTATION-PLAN-v1.0.md`
- `docs/improvement/EXM-01-IMPLEMENTATION-TEST-PLAN-v1.0.md`
- `docs/improvement/PUB-01/PUB-01-BASELINE-PLAN-v1.0.md`
- `docs/improvement/PUB-01/PUB-01-CANDIDATE-PREP-LOG-v1.0.md`
- `docs/improvement/ROUTER-02/ROUTER-02-POC-PLAN-v1.0.md`
- `.delegate/config.json`
- `.delegate/role-routing.json`
- `scripts/ai-workflow/backup-local-tree.ps1`
- `scripts/ai-workflow/codex-orchestrate.ps1`
- `scripts/ai-workflow/run-implementation.ps1`
- `scripts/ai-workflow/run-readonly.ps1`
- `scripts/ai-workflow/test-runner-integrity.ps1`
- `scripts/ai-workflow/test-specialist-smoke.ps1`
- `scripts/ai-workflow/verify-env.mjs`
- `scripts/ai-workflow/workflow-state.ps1`

For the COLLAB-01 package, use each literal path listed in the 89-entry `docs/improvement/COLLAB-01/v1.0/integration/PACKAGE-SHA256-MANIFEST.sha256`, plus the manifest file itself. The manifest SHA-256 is `F7030984431729C0180F36AABDA3349316ECA76D42AF6F4EBF798FB1DE1C33D9`. Check that every listed path is unique and stays inside `docs/improvement/COLLAB-01/v1.0/`. Verify each byte hash. Present any drift or unlisted document to the developer for an explicit disposition.

The existing mocked browser sources are outside the 179 core rows. If needed for a candidate-local mocked run, obtain individual QA import approval for `MasarkFront/MasarkFront-main/tests/e2e/.gitignore`, `MasarkFront/MasarkFront-main/tests/e2e/fixtures/auth.fixture.ts`, `MasarkFront/MasarkFront-main/tests/e2e/helpers/mock-api.ts`, `MasarkFront/MasarkFront-main/tests/e2e/specs/auth.spec.ts`, `MasarkFront/MasarkFront-main/tests/e2e/specs/enr-01.spec.ts`, and `MasarkFront/MasarkFront-main/tests/e2e/specs/role-access.spec.ts`. Otherwise use these exact, hash-pinned inputs in a disposable QA checkout of the candidate tree. Use the Main scanner as a pinned local tool outside the published tree.

### Exclude from the staged and published trees

Add targeted ignore rules for `masarak_seed_data.sql`, `ApplicationLayer_AllCode.txt`, `Postman/generate_phase*.js`, `report.json`, `1-trace.network`, `node-v22.14.0-win-x64/`, and `.angular/cache/`. Preserve visibility for EF migrations and snapshots. Exclude generated browser auth state, reports, traces, local workflow state, scratch outputs, and build caches from the release inventory.

The candidate baseline currently tracks six files in the requested exclusion set. Approve and record their removal from the candidate index and the clean export as exact-path exclusions. Ignore rules alone leave tracked files in the tree.

- `ApplicationLayer_AllCode.txt`
- `masarak_seed_data.sql`
- `Postman/generate_phase3.js`
- `Postman/generate_phase4.js`
- `Postman/generate_phase5.js`
- `Postman/generate_phase6.js`

If another excluded tracked file appears at execution, record its exact path and obtain approval before changing the index. Keep source worktree files intact.

## Corrections and invariants

| File and symbols | Required reconciliation |
|---|---|
| `StudentAcademicController.cs` — `GetCourses`, `GetMySchedule`, `GetSession`, `GetAgoraToken` | Import entitlement-aware course projection for the requested academic year, scoped to the student’s active placement. Keep schedule and session detail delegated to the reconciled service. Preserve Publication token issuance through `GetStudentSessionByIdAsync` and the live-status gate. Invoke the token provider only after both gates succeed. Keep expected response envelopes and safe denial handling. |
| `SessionService.cs` — `GetStudentScheduleAsync`, `GetStudentSessionByIdAsync` | Filter schedule subjects before mapping the response. For session detail require a valid teaching assignment and active exact-class placement. For `PerSubject` placement require the assigned subject to be present in placement subjects. Keep Publication’s `AnyAsync` entitlement check across all qualifying subscriptions for live access, including active status, date window, active `HasLiveClass` plan, and an exact purchased subject for `PerSubject` subscriptions. Empty subject sets grant no PerSubject access. Preserve qualifying FullCurriculum and Monthly behavior and teacher ownership guards. |
| `LiveSessionHub.cs` — `IsStudentAuthorizedForSessionAsync`, `JoinSession`, `LeaveSession`, `OnDisconnectedAsync`, and whiteboard operations | Apply the same live eligibility as session detail while preserving Publication’s `RoomState` lifecycle, leases, generation-specific transport groups, authorization during whiteboard use, and cleanup after incomplete joins. A stale operation must leave the replacement generation’s membership, events, and grants intact. A multi-tab user emits the final departure only when the last active connection leaves. Keep assigned-teacher checks and the existing role policy. |
| `SecuredControllers.cs` — `ParentController.VerifyCheckoutSession`, `SubscribeForChild`, `GetChildSubscription`, `ChangeChildSubscription`, `GetChildGrades`, `LinkStudent`, and `AdminController` error paths | Pass the authenticated caller to `VerifyCheckoutSessionAsync`. Verify that the imported service ties checkout verification to the recorded purchaser and current parent-child link before exposing a result or mutating state. Retain role and ownership checks on child operations and the grade boundary. Replace direct exception-message responses and the `Forbid(ex.Message)` usage with the established safe error envelopes or middleware mapping. Preserve successful response contracts and HTTP denial semantics. |
| `Masarak.slnx` — project entries | Preserve the four production entries. Register `Masarak.Tests/Masarak.Tests.csproj` and `Masarak.Tests.HybridEnrollment/Masarak.Tests.HybridEnrollment.csproj` exactly once each. |
| `.gitignore` — artifact rules | Preserve existing applicable hygiene rules. Check the exclusions against tracked paths and representative ignore probes. Verify that current and future migration source files remain visible. |

Preserve ENR-01 payment authority, idempotent settlement and webhook handling, seat-hold and capacity rules, separation of paid review from unpaid admin review, and terminal refund behavior. Preserve SEC-01’s constant forbidden envelope, internal-only test hooks, JWT startup safeguards, and secure seeding. Verify that API contracts and the Angular client agree on the enrollment states. Carry forward existing ENR, SEC-WB, platform, EXM, and brand items with their recorded status. A baseline import provides no closure evidence by itself.

## Execution order, rollback, and release

1. **Approve and fingerprint.** Confirm the developer’s approval and the single active writer. Capture each worktree’s HEAD, index status, tracked diff fingerprint, and approved untracked source fingerprints. Prepare a private recovery checkpoint covering unstaged and approved untracked bytes. Verify that it can restore sampled inputs. Record an approved exact inventory with operation, source worktree, source SHA-256, candidate preimage SHA-256 or `ABSENT`, and target path. Pause on any drift.
2. **Assemble the isolated candidate.** Start at the verified detached Publication commit. Import the SEC-01 copies and securely selected ENR-01 contract, domain, service, migration, test, and frontend files in dependency order. Apply the six reconciliations. Import approved documents and tooling and apply the staged exclusions. Capture the resulting hashes and diff. If a required change falls outside the inventory, raise its exact path and prerequisite for approval.
3. **Validate and review.** Execute the companion test plan. Require passing Release build, Angular, SEC-01, ENR-01, SQL Server, connected browser, entitlement, migration, scanner, and Git gates. Record the independent review verdict and developer approval. On failure, retain evidence and return the isolated candidate to its verified checkpoint or assemble a fresh isolated candidate from the pinned inputs. Apply only approved bounded repairs. Recheck the original worktrees against intake evidence. A SQL failure is handled in the disposable test database under its approved lifecycle.
4. **Rotate provider credentials before any push.** The credential owners rotate and revoke the exposed SMTP credential from `origin/main@f261b2d` and the Agora credentials identified at `origin/TestingMahran@6e8ff60` and `origin/Fixes@a57d6da`. Update authorized consumers through the approved secret store, verify service operation and revocation, and record provider, owner, date, and verification outcome without credential material. Provision `gitleaks` and `trufflehog` only with explicit approval. Rerun scanning on the final publication tree and history after rotation.
5. **Prepare the private GitHub destination.** Obtain approval for the repository owner, name, visibility, and intended collaborators. Use a new empty private GitHub repository and verify the remote owner, private visibility, and empty initialization. Export the exact approved candidate tree into a fresh local repository and create one root commit with no parents. Compare its tree to the approved staged tree. Verify only intended refs exist and scan the exact root and reachable history. The detached candidate at `c5a4ad2` is the assembly base. Its ancestry stays outside the export.
6. **Publish the approved commit.** After authorization, push only the verified root to `main` in the private destination. Verify the remote branch tip against the approved commit. Configure the approved protection for `main` and create `integration/masarak-next` from the verified root. If remote verification fails, pause further writes and escalate to the repository owner. Any remote repair requires separate approval.

## Risk and acceptance

| Risk | Control and evidence |
|---|---|
| Whole-file replacement drops SEC-01 or ENR-01 behavior | Verified working-copy provenance, hunk review, `T_PUB_03`, `T_PUB_04`, and `T_PUB_07` |
| Divergent entitlements or stale room events | Shared eligibility outcomes across API, token and hub, plus deterministic concurrency tests in `T_PUB_03` and `T_PUB_07` |
| Schema drift or payment and seat regressions | Atomic EF import, disposable SQL Server tests and migration checks in `T_PUB_05` and `T_PUB_08` |
| Dirty-source drift or accidental publication of local artifacts | Exact path inventory, preimage/postimage hashes, excluded tracked-file checks and original-worktree evidence in `T_PUB_10` |
| Credential exposure through contents or ancestry | Provider rotation, private-limited destination, scanned parentless commit and `T_PUB_09` |
| Mocked browser evidence mistaken for deployment evidence | Separate mocked and connected results in `T_PUB_06` |

Current release blockers include credential rotation and scanner provisioning. Complete the inventory and approve it before implementation. Release acceptance requires completed test evidence for the exact publication tree, a recorded independent `READY` verdict, and the developer’s publication approval.
