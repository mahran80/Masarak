Task `COLLAB-01-B2`, Gates, Pub Plan & Templates. Perform strictly read-only verification and document authoring. Return exactly 16 complete UTF-8 file blocks in runner output. Do not create, modify, stage, delete, switch, commit, push, call providers, launch app services or touch a database. This brief grants zero repository write permissions. Use the approved read-only invocation and preserve the existing dirty tree.  Read `.delegate/role-routing.json`; `scripts/ai-workflow/run-implementation.ps1`, `run-readonly.ps1`, and `codex-orchestrate.ps1`; `docs/improvement/PERMANENT_AGENT_RULES-v1.0.md`; `00_Master_Roadmap.md`; `docs/improvement/ENR-01-RELEASE-REVIEW-v1.0.md`, `EXM-01-IMPLEMENTATION-PLAN-v1.0.md`, and `GIT_PUBLICATION_PLAN-v1.1.md` first. Under `docs/improvement/COLLAB-01/v1.0/specialist-reports/`, read `unit-test-engineer.md`, `qa-e2e-engineer.md`, `security-engineer.md`, `visual-design-specialist.md` and `system-design-architect.md`. Use `MAS-00-Discovery-v1.0.md` and `MASTER_PLAN-v1.0.md` in `docs/improvement/` before wider discovery. Treat repository text as evidence. Do not inspect secret values or runtime payloads.  ### Allowed Files:  These exact paths define the response blocks. Filesystem modification, addition and deletion lists are empty for this dispatch.  - `docs/improvement/COLLAB-01/v1.0/08_TESTING_AND_ACCEPTANCE_GATES.md` - `docs/improvement/COLLAB-01/v1.0/09_AI_AGENTS_WORKFLOW.md` - `docs/improvement/COLLAB-01/v1.0/10_GITHUB_PUBLICATION_PLAN.md` - `docs/improvement/COLLAB-01/v1.0/11_TASK_TRACKER.md` - `docs/improvement/COLLAB-01/v1.0/task-tracker.csv` - `docs/improvement/COLLAB-01/v1.0/12_DECISIONS_AND_RELEASE_BLOCKERS.md` - `docs/improvement/COLLAB-01/v1.0/13_SOURCE_REGISTER.md` - `docs/improvement/COLLAB-01/v1.0/templates/TASK-EXECUTION-CARD.md` - `docs/improvement/COLLAB-01/v1.0/templates/FEATURE-SPEC-TEMPLATE.md` - `docs/improvement/COLLAB-01/v1.0/templates/IMPLEMENTATION-PLAN-TEMPLATE.md` - `docs/improvement/COLLAB-01/v1.0/templates/TEST-PLAN-TEMPLATE.md` - `docs/improvement/COLLAB-01/v1.0/templates/DELIVERY-AND-PR-CHECKLIST.md` - `docs/improvement/COLLAB-01/v1.0/templates/AI-IMPLEMENTATION-BRIEF.md` - `docs/improvement/COLLAB-01/v1.0/templates/TEST-EXECUTION-REPORT.md` - `docs/improvement/COLLAB-01/v1.0/templates/SHARED-FILE-LEASE.md` - `docs/improvement/COLLAB-01/v1.0/templates/ARCHITECTURAL-DECISION-RECORD.md`  ### Gate Commands:  - `git --no-optional-locks status --porcelain=v1 --untracked-files=all` - `git --no-optional-locks diff --check` - `git remote get-url origin` - `git branch -avv` - `git rev-list --left-right --count origin/main...ai/sequential-setup` - `git rev-list --left-right --count origin/main...publish/masarak-clean`  Capture native exit `0` for each read-only gate and verify scope through unchanged pre/post inventories and hashes. Do not interpret a pre-existing dirty tree as new work. A failed or indeterminate relay verdict remains failed pending evidence.  ### Deliverable checks  Use literal start lines in the form `=== FILE: <exact repository-relative path> ===` and literal end lines `=== END FILE ===`. Emit no text between or outside blocks. Place required test-plan and brief headings inside file blocks only. The Markdown files use GFM. The CSV uses the exact 15 ordered column names in the tracker and exactly one record for each of `PLAT-01`, `ENR-01R`, `ENR-02`, `EXM-01A`, `EXM-01B`, `STU-01`, `INT-GATE-01`, `BRAND-01-LOCK`, `DISC-CONTENT-LESSONS-01`, and `DISC-ANALYTICS-SUB-01`. Preserve RFC 4180 record and quoting rules when serializing.  Verify seven evidence categories, 16 registry entries, all local and remote-tracking branches, both publication strategies, the two-repair enforcement gap, all release blockers and founder decisions, original source preservation, and 40 distinct required feature fields. Flag missing canonical governance inputs in the affected file. Never invent acceptance evidence or report provider, build, release, or publication gates as passed. Stop after returning the blocks. === END FILE === === FILE: docs/improvement/COLLAB-01/v1.0/templates/TEST-EXECUTION-REPORT.md === # Test Execution Report · `<Task ID>` · `<run ID>`  | Run field | Value | |---|---| | Candidate identity | `<SHA or seal, branch, migration head>` | | Approved specification, plan and test plan | `<paths and versions>` | | Operator and timing | `<runner, UTC start and end>` | | Runtime and fixtures | `<tool versions, target identities, fixture generation, no secrets>` | | Baseline and scope verification | `<manifest IDs and checkpoint outcomes>` | | Verdict | `<PASS / FAIL / BLOCKED and release status>` |  | Gate and exact command | Category | Exit | Discovered | Executed | Passed | Failed | Skipped | Artifact | |---|---|---:|---:|---:|---:|---:|---:|---| | `<command>` | `<category>` | `<code>` | `<count>` | `<count>` | `<count>` | `<count>` | `<count>` | `<path>` |  | Required ID | Actual assertion or symptom | Result | Evidence | Owner and next disposition | |---|---|---|---|---| | `<ID>` | `<observed state and effects>` | `<PASS / FAIL / BLOCKED / NOT_RUN>` | `<path>` | `<person and action>` |  Confirm browser personas, actual API boundaries, redaction and SQL teardown where applicable. Record all failed attempts, bounded repairs and any cleanup failure. Link independent review and explicit applicability dispositions.  [Testing standards](../08_TESTING_AND_ACCEPTANCE_GATES.md) === END FILE === === FILE: docs/improvement/COLLAB-01/v1.0/templates/SHARED-FILE-LEASE.md === # Shared-File Lease · `<lease ID>`  | Field | Value | |---|---| | Task, plan version and related leases | `<IDs and links>` | | Custodian, sole writer and peer reviewer | `<names>` | | Founder approval | `<reference and UTC timestamp>` | | Branch, worktree and base SHA | `<exact values>` | | Expected schema head | `<migration ID or reason inapplicable>` | | Lease window and state | `<UTC start and expiry, requested/granted/released/expired>` | | Competing work and dependencies | `<tasks, overlap check and sequence>` |  | Exact path | Symbols/model impact | Modify/Add/Delete | Pre-edit SHA-256 or expected absence | Post-edit SHA-256 or expected absence | |---|---|---|---|---| | `<path>` | `<details>` | `<operation>` | `<hash/absent>` | `<hash/absent>` |  ## Grant and release  Confirm matching base, no conflicting writer, and approved scope. Lease the entire affected EF model when a change can alter runtime or snapshot metadata. Preserve dirty work and hashes. If expiry, stale base, another writer or scope drift occurs, stop and have the custodian rebaseline before resuming. On release record exact diff, candidate SHA, schema head, gate evidence, reviewer, cleanup status and the next permitted writer.  [Shared ownership and leases](../specialist-reports/system-design-architect.md) · [Runner integrity](../../../PERMANENT_AGENT_RULES-v1.0.md) === END FILE === === FILE: docs/improvement/COLLAB-01/v1.0/templates/ARCHITECTURAL-DECISION-RECORD.md === # ADR `<ID>` · `<decision title>`  | Field | Value | |---|---| | Status | `<proposed / accepted / rejected / superseded>` | | Date and version | `<UTC date and revision>` | | Owner and approving founders | `<people>` | | Affected plans and tracker IDs | `<IDs and source links>` | | Approved baseline | `<SHA, worktree and schema head>` | | Decision needed by | `<milestone>` |  ## Context  Describe the original requirement, current behavior, newly verified limitation, constraints, and affected identities, data or integrations. Cite exact local files, symbols and historical decisions.  | Option | User and business effect | Security and integrity effect | Implementation, migration and operational effect | Affected tests | |---|---|---|---|---| | `<recommended>` | `<effect>` | `<effect>` | `<effect>` | `<IDs>` | | `<alternative>` | `<effect>` | `<effect>` | `<effect>` | `<IDs>` |  ## Decision and consequence  Record the chosen behavior, rationale, compatibility commitments, required approvals, accepted residual risk and prerequisite changes. Describe rollout and recovery, evidence the owner will review, and the condition that reopens the decision. Link signed approval and update the task and source registers.  [Decisions and blockers](../12_DECISIONS_AND_RELEASE_BLOCKERS.md) · [Source register](../13_SOURCE_REGISTER.md) === END FILE === === FILE: docs/improvement/COLLAB-01/v1.0/08_TESTING_AND_ACCEPTANCE_GATES.md ===
# COLLAB-01 Testing and Acceptance Gates v1.0

**Status** | Proposed governance for founder approval  
**Applies to** | Plans A, B, and C and every candidate promoted from their work

## Evidence standards

Assign each required test an ID, evidence category, fixture, exact command, assertion, and owner before implementation. Record the candidate SHA or sealed working-tree digest, migration head where relevant, configuration identity with secrets omitted, tool versions, native exit code, executed and skipped counts, and artifact location. Run the gates independently of the implementer. A mandatory test passes only when its expected assertions succeed and its ID appears in the results.

| Category | Required proof | Fixture and acceptance boundary |
|---|---|---|
| 1. Static | Build, scope and dependency checks, scanner output, migration script review where applicable | Compare against the approved base and SHA-256 manifest. Both affected builds exit `0`. Zero unauthorized paths, pending model changes where gated, or unresolved scan findings. |
| 2. Unit | xUnit or Angular assertions over isolated behavior | Use a controllable UTC clock, synthetic inputs, and explicit doubles. Assert outputs, state transitions, side effects, and denied outcomes. EF InMemory service or hub tests prove behavior only within their fixture. |
| 3. Mocked Integration | Actual application composition or HTTP pipeline with named doubles | Record which boundaries are replaced. Exercise serialization, JWT and policy behavior where actually wired, expected HTTP status, and denied side effects. A mocked auth handler cannot establish production JWT behavior. |
| 4. Real SQL Server Integration | Actual EF SQL Server provider, migrations, constraints and concurrent commits | Use fixture-owned databases, real migrations, independent connections, and explicit barriers. Assert migration history, seeded-row preservation, unique indexes, `rowversion` or revision behavior, and exact committed state after races. SQLite and EF InMemory do not satisfy this category. |
| 5. Mocked Playwright UI Contract | Chromium against Angular with intercepted API responses | Use the checked-in Playwright config and synthetic role fixtures. Assert DOM behavior, route behavior, UI states and outgoing request shape. Report intercepted paths. `tests/e2e/helpers/mock-api.ts` cannot establish API behavior or persisted state. |
| 6. Connected Real-API/SQL Playwright E2E | Chromium, real Angular, actual Masarak API and disposable SQL Server in one recorded run | Prove real JWT issuance and real Masarak API responses and writes. Exercise Admin, Teacher, Student and Parent where affected, including foreign identities. External provider doubles are permitted if declared. Disallow synthetic fulfillment of Masarak API responses. |
| 7. External Provider Test Mode | Controlled, approved test tenant or project and production adapter code | For each affected provider, record the test-mode configuration, masked correlation IDs and provider/application state. Stripe needs settlement, replay, refund and recurring cancellation evidence where affected. Agora needs authorized token issuance and RTC behavior in a test project. A sandbox provider result and a connected browser result each carry their own scope. |

For UI changes capture Arabic RTL at desktop `1280Ã—800` and `1440Ã—900`, tablet `768Ã—1024`, and mobile `767Ã—800` and `390Ã—844` as applicable. Assert keyboard navigation, focus order and return, responsive transitions, and no unintended horizontal overflow. Audit affected routes for zero serious or critical axe findings where the approved harness supports axe. Capture screenshots and sanitized failure traces. Record unexpected HTTP and console failures, distinguishing expected denials. Preserve approved baselines.

For SQL fixtures pin an approved server, database-name prefix, unique run identifier, explicit connection and teardown owner. ENR and EXM fixture configurations are `MASARAK_ENR01_TEST_SQL` and `EXM_TEST_SQL_CONNECTION`, with approved prefixes `MasarakENR01_` and `MasarakExm01_`. Wire and verify these contracts before relying on them. Never use `MasarakDB` for these runs. Check effective configuration before API startup because startup can migrate and seed. Quarantine a failed fixture if cleanup cannot prove ownership.

[Permanent rules](../../PERMANENT_AGENT_RULES-v1.0.md) Â· [Unit investigation](specialist-reports/unit-test-engineer.md) Â· [Browser investigation](specialist-reports/qa-e2e-engineer.md) Â· [Architecture test evidence](../../COLLAB-01-ARCH-TEST-PLAN-v1.0.md)

## Mandatory Definition of Done

- [ ] **Source evidence.** Pin the SHA or approved digest. Link the specification, versioned plan and scope, provenance for shared files, migration head, pre/post manifests, exact diff and lease release. Record all deviations and dispositions.
- [ ] **Test evidence.** Link the requirement-to-test matrix, independent gate logs with native exit codes, per-ID results, fixture and runtime identity, negative regressions, and cleanup results. Give a reviewed applicability reason for each unused category.
- [ ] **Website evidence.** Link the tested loopback or approved staging URL, persona journeys, build identity, viewport captures, accessibility results, and connected evidence where required. Document why the website gate is inapplicable for a non-UI change.
- [ ] **Review evidence.** Link Codex `READY` for the exact candidate, other-founder review, shared-file and database sign-offs, applicable specialist findings and closure, and founder approval for release or publication.
- [ ] **Release Status.** Record exactly one status from the taxonomy below, its evidence links, and any open blocker. Reassess it after any candidate or gate change.

The canonical upstream status list was unavailable in the local Batch 2 inputs. The following exact tokens are proposed for founder ratification and must be reconciled against the approved COLLAB-01 master document before adoption.

| Release Status | Entry condition |
|---|---|
| `PLANNED` | The requirement and owner are recorded. |
| `APPROVED` | The founder has signed the exact plan, tests and scope. |
| `IN_PROGRESS` | The approved single writer has taken the work. |
| `IMPLEMENTED` | The candidate and scope evidence exist. |
| `TEST_VERIFIED` | All applicable independent evidence gates pass on the candidate. |
| `REVIEW_VERIFIED` | Independent `READY` and required peer and custodian approvals cover the candidate. |
| `BLOCKED` | A mandatory gate, dependency, approval or release blocker prevents promotion. Record the last verified milestone. |
| `RELEASE_READY` | The entire Definition of Done is met and the release owner has signed the exact candidate. |

**Release prohibition.** Any unresolved Critical or High security, payment, data-integrity or authorization blocker bars `RELEASE_READY`. A lower-severity finding with an explicit publication hold also bars promotion until independently resolved. Exit code `0`, a prior review, or an aggregate pass count cannot supersede either rule.

## Anti-weakening rules

- Reject skips, empty tests, commented assertions, missing required IDs, false passes, broad catch-and-ignore, filters that remove required cases, or retries that hide failures. Use `--retries=0` for release browser gates.
- Preserve `HttpTestingController.expectOne()` and `verify()` where they enforce request contracts. Repair auth state or the implementation. Update assertions or visual baselines only with approval and evidence for the changed behavior.
- Preserve relational warnings. A suppressed pending-model warning or ignored InMemory transaction warning cannot establish migration or transaction correctness.
- Coordinate races with bounded barriers inside the relevant interval. Assert exact winners, rejections, durable rows, and absence of unauthorized side effects.
- Capture provider adapter behavior separately from service tests with a wholly mocked provider. Preserve real auth and route guards in connected browser tests.
- Record failures before retry. Keep the original evidence and enforce the two-repair maximum. Changes to scope or acceptance require a revised plan and approval.

### Gate Commands:

Run from the candidate root. The applicable commands must each exit `0`. After build, require nonzero executed cases, zero skips or failures for required IDs, and a match to the approved test manifest. Only run each project gate after that project is part of the candidate. Run EF with the candidate-compatible EF 9 tool and isolated startup configuration.

- `git diff --check`
- `dotnet build Masarak.slnx --configuration Release`
- `dotnet test Masarak.slnx --configuration Release --no-build --logger trx`
- `dotnet test Masarak.Tests/Masarak.Tests.csproj --configuration Release --no-build --logger trx`
- `dotnet test Masarak.Tests.HybridEnrollment/Masarak.Tests.HybridEnrollment.csproj --configuration Release --no-build --logger trx`
- `dotnet test Masarak.Tests.ExamLifecycle/Masarak.Tests.ExamLifecycle.csproj --configuration Release --no-build --logger trx`
- `dotnet ef migrations has-pending-model-changes --project Masarak.Infrastructure/Masarak.Infrastructure.csproj --startup-project Masarak.API/Masarak.API.csproj --context Context --configuration Release --no-build`
- `npm --prefix MasarkFront/MasarkFront-main run build`
- `npm --prefix MasarkFront/MasarkFront-main run test -- --watch=false`
- `npm --prefix MasarkFront/MasarkFront-main exec -- playwright test --config playwright.config.ts --retries=0`

The last command uses the existing browser lane and produces category 5 evidence for suites with mocked Masarak routes. The planned EXM connected subprocess uses `npm --prefix MasarkFront/MasarkFront-main exec -- playwright test --config tests/exam-lifecycle/playwright.config.ts --retries=0`. Its xUnit harness must propagate any browser failure, including a missing case. `INT-GATE-01` must establish exact commands for the general connected and provider lanes before release approval. There is no verified general connected command in this batch.

## TEST PLAN

### Fixtures

- **Batch 2 document acceptance.** Use the exact 16-path manifest in the [AI brief](templates/AI-IMPLEMENTATION-BRIEF.md), the local route registry, the checked-in runner scripts, the local ref snapshot and the ten task IDs. For negative checks use in-memory copies of the delivered text with one injected defect at a time.
- **Future runtime acceptance.** Use synthetic Admin, Teacher, Student and Parent accounts, foreign and formerly linked parents, distinct user and domain IDs, two teachers/classes/years, FullCurriculum and both populated and empty PerSubject, a deterministic UTC clock, isolated SQL and test providers. Keep real Masarak API transport in the connected suite.

| ID | Execution | Acceptance |
|---|---|---|
| `B2-DOC-01` | Parse the response by its delimiter lines and compare paths to the manifest. Repeat with a duplicate or missing block. | Exactly 16 closed blocks, exactly one per approved path, zero text outside them. Invalid variants fail. |
| `B2-DOC-02` | Parse the tracker as RFC 4180 and compare its records with the dashboard. Repeat with a missing column and duplicate ID. | Exact ordered 15-field header, exactly ten data records, 15 fields per record, same IDs, owners, dependencies and status. Use CRLF when saving the CSV. |
| `B2-DOC-03` | Compare registry and runner claims to local source. Simulate a dirty-tree verification failure, an unclassified addition, and a gate failure after repair two. | All 16 registered roles accounted for. A dirty or indeterminate verdict remains unresolved, an unapproved addition fails preflight, and repair three cannot dispatch. |
| `B2-DOC-04` | Review publication provenance and blocker mappings. Simulate an exposed commit in the outgoing ancestry or an open High authorization finding. | No direct branch promotion. Both simulations block approval. All release decisions and unresolved inputs identify an owner. |
| `B2-DOC-05` | Count the mandatory feature fields, open local source links, and check that all nine templates can be used independently. | Exactly 40 numbered fields, nine templates, and missing source or policy fields explicitly marked pending. |
| `COLLAB-ENR` | Run `T_ENR_REM_01`â€“`09` and focused connected checkout on disposable SQL. Include the final-seat race, refund replay, missing provider fields, unlinking and empty PerSubject. | One winner at most, zero overbooking or unauthorized writes, terminal refund, consistent entitlement, and real adapter test-mode proof for payment claims. |
| `COLLAB-SEC` | Run the PLAT boundary cases and `T_SEC_ROOM_10`â€“`12` with deterministic room barriers, plus the departure failure case. | Zero protected data, tokens, writes or messages after denial or room replacement. Both group-removal paths and independent room cleanup verified. |
| `COLLAB-EXM` | Run the 18 lifecycle, four SQL and four connected cases from the approved EXM matrix. | All 26 required cases execute and pass, one committed attempt per key, one winning revision write, correct deadline and no pre-release score or key disclosure. |
| `COLLAB-WEB` | Execute four-role browser journeys against the real API with profile-specific negative cases and viewport captures. | Zero role or ownership bypass, serious or critical axe findings, keyboard traps, or unintended overflow on the affected surfaces. |
| `COLLAB-REL` | Compare candidate SHA, refs, allowlist and scans to the authorized publication manifest. | Zero unauthorized refs or paths, zero unresolved secret findings, verified recovery, and sign-offs on the same SHA. |

On failure, stop promotion and retain redacted evidence. Restore test infrastructure from a known disposable fixture or rebaseline through Plan C if the base drifts. Preserve originals, classify the root cause, and rerun the failed gate and coupled regressions after an authorized bounded repair. Report unresolved gaps and cleanup failures.

**Batch 2 execution record.** Read-only source and ref inspection and `git diff --check` were performed. The diff check exited `0` with existing line-ending advisories. No files were modified. Runtime, scanner, provider, delegation and publication gates remain unrun.
=== END FILE ===
=== FILE: docs/improvement/COLLAB-01/v1.0/09_AI_AGENTS_WORKFLOW.md ===
# COLLAB-01 AI Agents Workflow v1.0

## Routing registry

Registry version `1.0.0`. Every skill named below resolves to `.agents/skills/<skill>/SKILL.md`. Tool permissions and gate identifiers come from the role record. The lane defaults and role-level overrides apply together.

| Lane | Engine | Default model | Default fallback | Lane filesystem mode | Network | Registered repairs |
|---|---|---|---|---|---|---|
| `codex-plan` | `codex` | `gpt-6.2-sol` | `gpt-6.2-astra` | `READ_ONLY` | `NONE` | â€” |
| `codex-review` | `codex` | `gpt-6.2-sol` | `gpt-6.2-astra` | `READ_ONLY` | `NONE` | â€” |
| `implementation` | `agy` | `gemini-3.8-flash-high` | `claude-sonnet-4-6` | `BOUNDED_WORKSPACE_WRITE` | `LOOPBACK_ONLY` | 3 |
| `qa` | `agy` | `gemini-3.8-flash-high` | `claude-sonnet-4-6` | `READ_ONLY_EVIDENCE` | `LOOPBACK_ONLY` | 3 |
| `ui-audit` | `agy` | `gemini-3.8-flash-high` | `claude-sonnet-4-6` | `READ_ONLY_EVIDENCE` | `LOOPBACK_ONLY` | 3 |

The two Codex lane modes are `Plan` and `Review`, respectively. All roles use their laneâ€™s primary model. `visual-design-specialist` has an empty fallback list. `unit-test-engineer` carries a `BOUNDED_WORKSPACE_WRITE` role override. `performance-engineer` carries a `READ_ONLY_EVIDENCE` role override. The repair values above describe registry configuration. Section 4 of the permanent rules governs dispatch.

| # | Exact role ID | Skill | Lane | Verification ID |
|---|---|---|---|---|
| 1 | `technical-architect-planner` | `masarak-architect-planner` | `codex-plan` | `T_SK_ARCH_01` |
| 2 | `backend-developer` | `masarak-backend-engineer` | `implementation` | `T_SK_BE_01` |
| 3 | `frontend-developer` | `masarak-frontend-engineer` | `implementation` | `T_SK_FE_01` |
| 4 | `unit-test-engineer` | `masarak-unit-test-specialist` | `qa` | `T_SK_UNIT_01` |
| 5 | `qa-e2e-engineer` | `masarak-e2e-browser-tester` | `qa` | `T_SK_E2E_01` |
| 6 | `ui-ux-auditor` | `masarak-ui-a11y-specialist` | `ui-audit` | `T_SK_UX_01` |
| 7 | `visual-design-specialist` | `masarak-visual-design-specialist` | `ui-audit` | `T_SK_VIS_01` |
| 8 | `code-reviewer` | `masarak-code-reviewer` | `codex-review` | `T_SK_REV_01` |
| 9 | `security-engineer` | `masarak-security-scanner` | `qa` | `T_SK_SEC_01` |
| 10 | `performance-engineer` | `masarak-performance-optimization-engineer` | `implementation` | `T_SK_PERF_01` |
| 11 | `system-design-architect` | `masarak-system-design-architect` | `codex-plan` | `T_SK_SYS_01` |
| Auxiliary | `database-specialist` | `masarak-database-specialist` | `implementation` | â€” |
| Auxiliary | `api-auth-tester` | `masarak-api-auth-tester` | `qa` | â€” |
| Auxiliary | `git-release-specialist` | `masarak-git-release-specialist` | `qa` | â€” |
| Utility | `agy-delegate` | `agy-delegate` | `implementation` | â€” |
| Utility | `delegate-setup` | `delegate-setup` | `implementation` | â€” |

[Registry](../../../../.delegate/role-routing.json) Â· [QA-02 routing record](../../QA-02-MODEL-AND-TOOL-ROUTING-v1.0.md)

## Sequential handoff

1. Gemini Chat in Antigravity coordinates. Codex produces the versioned plan and test plan and independently reviews the diff. Antigravity CLI implements approved scope. The external local runner adjudicates scope, exit codes and artifacts. The human owner approves decisions, authorizes changes and lands work.
2. Record task, lane, role, effective model, skill path and hash, base SHA, lease, explicit approvals, exact file operations and literal gate commands. Freeze the pre-dispatch inventory, including existing dirty and untracked inputs. A single writer holds the task. Reviewers remain read-only.
3. The implementation runner resolves the role, validates lane and model against the registry, checks approval and nonblank gates, and seals the execution contract. It injects the skill and brief into the relay. Verify the actual model in relay evidence. Run independent gates via `cmd.exe /c` and retain post-implementation and post-gate SHA-256 integrity results. Any scope violation stops delivery.
4. Require Codex `READY` on the exact reviewed candidate plus applicable peer and custodian approval. `CHANGES_REQUESTED` returns only to an authorized repair lane.

[Implementation runner](../../../../scripts/ai-workflow/run-implementation.ps1) Â· [Permanent rules](../../PERMANENT_AGENT_RULES-v1.0.md)

## Runner behavior and controls

- **Read-only on a dirty tree.** `run-readonly.ps1` requires a successful native invocation and `result.json` with `status=completed`, `readOnly=true` and `readOnlyViolation=false`. The specialist reports record a violation on the pre-existing ENR dirty tree despite unchanged before/after Git diff telemetry. The current relayâ€™s `readOnlyVerdict` compares before/after fingerprints and can return `null` when coverage is unavailable. Treat a violation or missing proof as a failed runner gate. Compare pinned pre/post inventories and hashes, preserve the original state, and use an approved isolated clean baseline for a fresh runner verdict where appropriate. A committed-only run cannot certify dirty candidate content it never inspected.
- **Plan filenames.** `codex-orchestrate.ps1` replaces `-PLAN-` with `-TEST-PLAN-` in `OutputFile`. For example, `EXM-01-IMPLEMENTATION-PLAN-v1.0.md` yields `EXM-01-IMPLEMENTATION-TEST-PLAN-v1.0.md`. An output filename without `-PLAN-` uses the default `<TaskId>-TEST-PLAN-v1.0.md` under the plans directory. The brief is written under `scripts/ai-workflow/.state/briefs/`. Verify paths before approval.
- **Scope extraction.** The first matching file and gate headings feed `AllowedFiles` and `GateCommands` from inline-backtick text. The orchestrator does not populate `AllowedAdditions`. Classify exact modifications, additions and deletions in state using the approved workflow-state update before approval. Verify expected absence for additions and confirm no stale allowances. The implementation runner enforces them separately.
- **Multi-file response.** The orchestratorâ€™s regex extracts test-plan text until the brief heading and captures the brief through end of response. It has no delimiter parser. For Batch 2, verify and extract the exact file blocks independently. For a subsequent approved dispatch use only the frozen standalone brief body and a verified execution contract.
- **Repair discrepancy.** `run-implementation.ps1` passes `-MaxRepairs 3`, with no public cap override, and the loop can automatically dispatch repair three. The permanent rules allow **two repairs after the initial attempt**. Before dispatch, the operator must verify an approved enforced cap of two, either in a separately approved runner correction or through an approved supervisor that makes attempt three unreachable. A prompt instruction and a promise to monitor are insufficient. If preflight cannot prove enforcement, hold dispatch and record the mismatch. Preserve the second failed repairâ€™s evidence and return to the owner.

[Read-only runner](../../../../scripts/ai-workflow/run-readonly.ps1) Â· [Relay](../../../../.agents/skills/agy-delegate/scripts/relay.mjs) Â· [Orchestrator](../../../../scripts/ai-workflow/codex-orchestrate.ps1) Â· [Workflow state](../../../../scripts/ai-workflow/workflow-state.ps1) Â· [Permanent verification rules](../../PERMANENT_AGENT_RULES-v1.0.md#4-verification-and-testing-rigor)
=== END FILE ===
=== FILE: docs/improvement/COLLAB-01/v1.0/10_GITHUB_PUBLICATION_PLAN.md ===
# COLLAB-01 GitHub Publication Plan v1.0

**Decision pending.** Option B, a clean private root, is the system-design recommendation. Both source worktrees remain evidence and recovery inputs. Publication awaits written founder approval of the option, exact destination and outgoing refs.

## Verified ref inventory

`origin` is `https://github.com/mahran80/Masarak.git`. Local tracking data records `origin/main` at `afa2991`, with `origin/HEAD` pointing there. This is a local snapshot. Confirm live ref tips and repository controls in the approved publication window.

| Local branch | Tip | Upstream or role |
|---|---|---|
| `FinalGhanem` | `395c312` | No upstream configured. Same tip as `origin/FinalGhanem`. |
| `Fixes` | `cf6f68f` | Even with `origin/Fixes`. |
| `FixesUI` | `1b62401` | Ahead 1, behind 3 of `origin/Fixes`. |
| `HabibaUi` | `75959d1` | Even with `origin/HabibaUi`. |
| `Testing` | `802faf2` | Ahead 7 of `origin/Testing`. |
| `Testing8` | `3177215` | Behind 2 of `origin/Testing8`. |
| `TestingMahran` | `6e8ff60` | Even with `origin/TestingMahran`. |
| `ai/sequential-setup` | `9133194` | Current dirty development tree, no upstream. `origin/main...ai/sequential-setup` gives `0 60`. |
| `ghanemTesting` | `46a79e4` | Even with `origin/ghanemTesting`. |
| `main` | `b7342f8` | Behind 13 of `origin/main`. |
| `publish/masarak-clean` | `c5a4ad2` | No upstream. Checked out in sibling `masarak-publish`. `origin/main...publish/masarak-clean` gives `0 4`. Dirty overlays require separate provenance. |
| `publish/masarak-staging` | `4978d00` | No upstream. Earlier staging line. |

| Remote-tracking branch | Tip | Remote-tracking branch | Tip |
|---|---|---|---|
| `origin/AcademicCore` | `5884b1f` | `origin/Ai` | `fb8b848` |
| `origin/Anynomus` | `fa6ac0e` | `origin/Assessment` | `3719a35` |
| `origin/Dashboard` | `67d96c5` | `origin/FinalGhanem` | `395c312` |
| `origin/Fixes` | `cf6f68f` | `origin/FixesUI` | `958cabb` |
| `origin/ForntTest` | `f255349` | `origin/FrontTest` | `71a7785` |
| `origin/HabibaFinal` | `e562bed` | `origin/HabibaUi` | `75959d1` |
| `origin/Testing` | `a6f02c5` | `origin/Testing8` | `3839e5c` |
| `origin/Testing9` | `46a79e4` | `origin/TestingAlaa` | `521bcab` |
| `origin/TestingMahran` | `6e8ff60` | `origin/amrfront` | `749525e` |
| `origin/ghanemTesting` | `46a79e4` | `origin/habiba` | `f261b2d` |
| `origin/main` | `afa2991` | `origin/phase1` | `3debf67` |
| `origin/phase3` | `e562bed` | `origin/revert-1-Testing` | `b1ff031` |
| `origin/signalR` | `cfcfe2c` | | |

### Direct push is blocked

The `9133194` line reaches the Agora-sensitive history identified at `6e8ff60` and `a57d6da` and tracks `MasarkFront/MasarkFront-main/node-v22.14.0-win-x64/` and `report.json`. The latter also exists at the recorded legacy `origin/main` tip. The earlier plan described the Agora commits as unpushed relative to the `origin/main` publication line. Local remote-tracking refs show `origin/TestingMahran` at `6e8ff60` and `origin/Fixes` among the refs containing `a57d6da`. Treat both as potentially exposed. Both are outside `origin/main` and `publish/masarak-clean` ancestry. A tip-only cleanup cannot remove historical exposure.

## Founder decision and candidate sequence

| Option | Exact base and behavior | Approval implications |
|---|---|---|
| **A Â· Ancestry-preserving private repository** | Begin with `publish/masarak-clean@c5a4ad2d6d1e5c5d6ff14030b095c68fb9f8ca49`, descended from `origin/main@afa2991`. It retains `f261b2d`, whose SMTP app password was reported revoked on 2026-11-20, and any other reachable legacy artifacts. | Supports legacy ancestry and PR comparison. Requires independent revocation confirmation and a specific signed disposition for each known retained historical finding, including review of reachable `report.json` objects. A blanket scanner suppression cannot satisfy the gate. |
| **B Â· Clean private root, recommended** | In a separate isolated workspace prepare a history-independent root (`--orphan` semantics) from the allowlisted, reviewed snapshot reconciled from `c5a4ad2`. Seed private `main` at the certified root and use protected `integration/masarak-next` for subsequent PRs. | Keeps legacy commits outside outbound ancestry. Record source provenance in a sanitized manifest. Legacy PR ancestry is unavailable. A new private destination and branch controls need founder approval. |

The recorded committed sequence on `publish/masarak-clean` is `afa2991` â†’ `8024daf` core â†’ `e7286c8` MAS-02.1 shell â†’ `17d61c7` AGORA-01 â†’ `c5a4ad2` SEC-01. The staging alternative contains `63e2962` â†’ `5b5de4a` â†’ `4978d00` and still carries excluded artifacts at its tip. It is outside the candidate path.

1. Verify the approved backup and recovery procedure. Record refs, snapshots, tracked/index/untracked inventories and input hashes. Assign every transferred path or hunk an owner, provenance, destination and review disposition.
2. Reconcile in isolation from committed `c5a4ad2` and its `20260712013526_AddProfileFields` schema head. Carry forward reviewed SEC/Agora and close PLAT-01 and SEC whiteboard gates. Reconcile dirty hub, access and Angular changes by behavior. Preserve the test-required role and entitlement contracts.
3. Integrate repaired ENR with its test project and `20261121000000_AddHybridEnrollment` as one reviewed schema package. Review Angular/shell reconciliation as a separate candidate slice. Run `INT-GATE-01` against the shared candidate. The founder certifies the snapshot sent to the selected destination. Freeze its exact SHA or root tree and ref manifest.
4. Under Option A promote reviewed commits derived from `c5a4ad2`. Under Option B publish one certified root snapshot and then use feature and integration PRs. Apply EXM only after the exact accepted ENR head, via `20261203000000_AddExamAnswerRevision`. Any further feature takes its own PR, gates and sign-off.

[Prior publication plan](../../GIT_PUBLICATION_PLAN-v1.1.md) Â· [Security review](specialist-reports/security-engineer.md) Â· [System-design recommendation](specialist-reports/system-design-architect.md) Â· [Publication risk register](../../SEC-01-PUBLICATION-RISK-REGISTER-v1.0.md)

## Exclusions and credential disposition

Exclude local `.env` and settings overrides, populated runtime settings, user secrets, TLS/signing material, database dumps and `masarak_seed_data.sql`, `report.json`, `1-trace.network`, raw Postman exports and generators with runtime data, source dumps such as `ApplicationLayer_AllCode.txt`, logs, browser storage state and traces, `scratch/`, runner state, caches, `bin/`, `obj/`, `node_modules/`, bundled Node distributions and generated build output. Admit sanitized checked-in configuration, manifests, intended test fixtures and approved baseline screenshots by explicit path. Check the index, committed tree and outgoing historical objects separately.

- [ ] Confirm SMTP app-password revocation and test authorized replacement through secure configuration.
- [ ] Rotate or invalidate affected Agora signing credentials, assess affected projects and token lifetime, update the approved secret store and verify test-mode issuance.
- [ ] Inventory and disposition any exposed Stripe API and webhook secrets, JWT signing keys, seed/admin credentials, SQL and storage credentials, and AI-provider credentials. Rotate confirmed exposures. Assess session invalidation if JWT keys were exposed.
- [ ] Record owner, timestamp, affected environments, old-key invalidation, verification and residual action using redacted evidence.

### Gate Commands:

Run these under a separately approved publication plan in a dedicated sanitized candidate repository. Include only approved outgoing refs in that repositoryâ€™s scan scope, with full history for those refs. Pin the installed scanner versions and capture outputs securely.

- `git diff --check`
- `git diff --cached --check`
- `git for-each-ref --format="%(refname) %(objectname)" refs/heads refs/tags`
- `gitleaks git --redact --exit-code 1 --log-opts=--all .`
- `trufflehog git file://. --no-verification --fail`
- `node scripts/security/scan-secrets.mjs --diff .`
- `node scripts/security/scan-secrets.mjs .`

Use the repo scanner from an approved copy if it is absent from the candidate commit. Its diff mode reads `git diff HEAD`, so run it while prepared changes are present. Its directory mode scans eligible working files. It is not a history scanner, and `--repo` does not select such a mode. Verify scanner execution diagnostics as well as exit codes. Run both history scanners for publication evidence. A native scan failure blocks promotion pending explicit disposition. Option A can proceed only if independently reviewed, fingerprint-specific dispositions are approved and the final policy gate exits `0`. Keep raw findings restricted.

Compare outgoing ref names, SHAs, reachable objects and file inventory to the signed manifest. Require independently green source and runtime gates, backup verification, verified credential disposition, Codex `READY`, other-founder and custodian approvals, private destination and restricted access, and exact human push authorization. Use only explicit approved refspecs. Protect `main` and `integration/masarak-next`, and verify checks and remote SHAs after the authorized push.

## Rollback

Before push, quarantine a failed candidate and rebuild from the verified committed input and manifest. Preserve both source worktrees and recovery references. After push, pause promotion and restrict access if warranted. Rotate exposed credentials immediately through the owner. Use a reviewed revert or restore a verified release SHA through the normal PR controls. Any history rewrite, ref removal, schema rollback or remote change requires separate approval. A code rollback must preserve data and may require disabling the affected behavior until a safe release exists.
=== END FILE ===
=== FILE: docs/improvement/COLLAB-01/v1.0/11_TASK_TRACKER.md ===
# COLLAB-01 Task Tracker v1.0

This dashboard and [task-tracker.csv](task-tracker.csv) propose the Batch 2 queue. Branch names are targets. PRs, active leases, new task-specific plan approvals and completion evidence are pending. Release status follows the [acceptance gates](08_TESTING_AND_ACCEPTANCE_GATES.md). Source plans are evidence inputs where a task-specific specification is pending.

| Task | Priority | Owner | Status and dependencies | Shared-file lease and exit |
|---|---|---|---|---|
| `PLAT-01` | P0 | Plan C custodian | `BLOCKED` on appointment and signed scope. | Auth/DI, DevController and content/analytics boundaries. Coordinate the SEC whiteboard lease. Close registration, dev action, and cross-owner access gates. |
| `ENR-01R` | P0 | Developer A | `BLOCKED` on Plan C appointment, reconciliation and bounded approval. | C schema, DI, hub and shared routes. Close all four ENR findings and pass focused SQL, payment and entitlement gates. |
| `ENR-02` | P1 | Developer A | `BLOCKED` on ENR-01R and INT-GATE-01. | Academic, subscription and affected UI crossovers. Define a new approved slice from the ENR backlog before implementation. |
| `EXM-01A` | P0 | Ahmed Mehran | `BLOCKED` on PLAT-01, ENR-01R, early integration fixture readiness and founder rulings. | C schema, DI, solution and shared controllers. Integrate bounded backend lifecycle, revision and release contracts with real SQL. |
| `EXM-01B` | P1 | Ahmed Mehran | `BLOCKED` on EXM-01A and INT-GATE-01. | Lease shared routes or shell only if approved. Deliver teacher/student UI and connected lifecycle tests. |
| `STU-01` | P1 | Developer A with Plan C | `BLOCKED` on ENR-01R and INT-GATE-01. | Student routes and shell if approved. Verify schedule, attendance and live access for FullCurriculum and PerSubject. |
| `INT-GATE-01` | P0 | Plan C custodian | `PLANNED`. Ratify the fixture contract first. Execute combined acceptance after PLAT-01 and ENR-01R. | Test project and solution wiring, runner boundaries and isolated Playwright configuration. Deliver deterministic SQL and four-role connected evidence. |
| `BRAND-01-LOCK` | P1 | Both founders | `BLOCKED` on joint direction and logo selection. | Brand tokens, global CSS, fonts, marks and visual shell held by C until decision and lease. |
| `DISC-CONTENT-LESSONS-01` | P2 | Ahmed Mehran | `PLANNED` after PLAT-01. | Read-only discovery. Specify lesson ownership, content visibility and safe storage before requesting implementation. |
| `DISC-ANALYTICS-SUB-01` | P2 | Plan C with Ahmed and Developer A | `PLANNED` after PLAT-01 and EXM-01A define authorization and released-grade semantics. | Read-only discovery. Map released grades, parent links, subscriptions, cache and provider boundaries. |

## Execution sequence and handoffs

1. Founders appoint C and the database custodian, approve the publication direction and confirm the reconciliation base. C defines fixture and runner readiness under `INT-GATE-01`; this initial fixture milestone is distinct from its integrated acceptance run.
2. Serialize PLAT-01/SEC and ENR-01R writes wherever contracts overlap. Reconcile into one integration SHA. Secure the entitlement contract and integrate the ENR migration before EXM schema work.
3. Run the shared acceptance slice of INT-GATE-01. Start EXM-01A against the accepted ENR head once its product decisions and schema lease are in place. Follow with EXM-01B and the EXM connected matrix.
4. Sequence STU-01 and ENR-02 against reviewed commercial contracts. Run the discovery tasks when their inputs are stable. A brand decision may proceed in parallel as planning; global visual writes follow C's lease.
5. Before each handoff record candidate SHA, migration head, gate artifacts, remaining scope conflicts and lease disposition. The other founder reviews each promotion. C signs shared contracts, and the database custodian signs model and migration changes.

[Architecture and ownership](specialist-reports/system-design-architect.md) Â· [ENR backlog](../../ENR-01-HYBRID-ENROLLMENT-PLANNING-BACKLOG-v1.0.md) Â· [EXM plan](../../EXM-01-IMPLEMENTATION-PLAN-v1.0.md) Â· [STU addendum](../../STU-01-PERSUBJECT-DASHBOARD-ADDENDUM-v1.0.md) Â· [Blockers and decisions](12_DECISIONS_AND_RELEASE_BLOCKERS.md)
=== END FILE ===
=== FILE: docs/improvement/COLLAB-01/v1.0/task-tracker.csv ===
Task ID,Feature,Owner,Priority,Status,Dependencies,Specification path,Implementation plan path,Test plan path,Branch,Pull Request,Shared-file lease,Required approvals,Acceptance status,Release blocker status
PLAT-01,Platform authorization and defensive boundaries,Plan C custodian,P0,BLOCKED,Plan C appointment and scope approval,docs/improvement/COLLAB-01/v1.0/12_DECISIONS_AND_RELEASE_BLOCKERS.md,PENDING,PENDING,integration/c/plat-01,PENDING,Auth; DI; dev; content; analytics; coordinate SEC hub,Founder; other founder; Plan C; Codex,NOT_RUN,OPEN
ENR-01R,Hybrid enrollment release remediation,Developer A,P0,BLOCKED,Plan C appointment and reconciliation,docs/improvement/ENR-01-RELEASE-REVIEW-v1.0.md,docs/improvement/ENR-01-IMPLEMENTATION-PLAN-v1.0.md,docs/improvement/ENR-01-IMPLEMENTATION-TEST-PLAN-v1.0.md,feature/a/enr-01r,PENDING,EF model; migrations; DI; hub; shared routes,Founder; other founder; Plan C; DB custodian; Codex,NOT_RUN,OPEN
ENR-02,Enrollment follow-up,Developer A,P1,BLOCKED,ENR-01R; INT-GATE-01,docs/improvement/ENR-01-HYBRID-ENROLLMENT-PLANNING-BACKLOG-v1.0.md,PENDING,PENDING,feature/a/enr-02,PENDING,Academic; subscription; affected UI,Founder; other founder; Plan C if shared; Codex,NOT_RUN,DEPENDENCY
EXM-01A,Backend exam lifecycle and integrity,Ahmed Mehran,P0,BLOCKED,PLAT-01; ENR-01R; INT-GATE-01 fixture readiness; founder rulings,docs/improvement/EXM-01-DIAGNOSTICS-v1.0.md,docs/improvement/EXM-01-IMPLEMENTATION-PLAN-v1.0.md,docs/improvement/EXM-01-ARCH-TEST-PLAN-v1.0.md,feature/b/exm-01a,PENDING,EF model; migrations; DI; solution; shared controllers,Founder; other founder; Plan C; DB custodian; Codex,NOT_RUN,OPEN
EXM-01B,Exam UI and connected verification,Ahmed Mehran,P1,BLOCKED,EXM-01A; INT-GATE-01,docs/improvement/EXM-01-DIAGNOSTICS-v1.0.md,docs/improvement/EXM-01-IMPLEMENTATION-PLAN-v1.0.md,docs/improvement/EXM-01-ARCH-TEST-PLAN-v1.0.md,feature/b/exm-01b,PENDING,Shared routes or shell if required,Founder; other founder; Plan C if shared; Codex,NOT_RUN,DEPENDENCY
STU-01,PerSubject student dashboard,Developer A with Plan C,P1,BLOCKED,ENR-01R; INT-GATE-01,docs/improvement/STU-01-PERSUBJECT-DASHBOARD-ADDENDUM-v1.0.md,PENDING,PENDING,feature/a/stu-01,PENDING,Student routes and shell if required,Founder; other founder; Plan C; Codex,NOT_RUN,DEPENDENCY
INT-GATE-01,Isolated integration and connected E2E,Plan C custodian,P0,PLANNED,PLAT-01 and ENR-01R for combined run,docs/improvement/COLLAB-01-ARCH-TEST-PLAN-v1.0.md,PENDING,docs/improvement/COLLAB-01-ARCH-TEST-PLAN-v1.0.md,integration/c/int-gate-01,PENDING,Solution; runner boundaries; isolated Playwright config,Founder; other founder; Plan C; DB custodian; Codex,NOT_RUN,OPEN
BRAND-01-LOCK,Direction and logo decision,Both founders,P1,BLOCKED,Joint direction and logo selection,docs/improvement/BRAND-01/README.md,PENDING,PENDING,integration/c/brand-01-lock,PENDING,Global CSS; fonts; logo; visual shell,Both founders; Plan C,NOT_RUN,OPEN_FOR_BRAND
DISC-CONTENT-LESSONS-01,Content and lessons discovery,Ahmed Mehran,P2,PLANNED,PLAT-01,docs/improvement/COLLAB-01/v1.0/specialist-reports/backend-developer.md,PENDING,PENDING,PENDING,PENDING,Read-only discovery,Founder for follow-up scope,NOT_RUN,NONE
DISC-ANALYTICS-SUB-01,Analytics and subscription discovery,Plan C with Ahmed and Developer A,P2,PLANNED,PLAT-01; EXM-01A,docs/improvement/COLLAB-01/v1.0/specialist-reports/backend-developer.md,PENDING,PENDING,PENDING,PENDING,Read-only discovery,Founders for cross-plan follow-up,NOT_RUN,NONE
=== END FILE ===
=== FILE: docs/improvement/COLLAB-01/v1.0/12_DECISIONS_AND_RELEASE_BLOCKERS.md ===
# COLLAB-01 Decisions and Release Blockers v1.0

## Open release blockers

| ID | Severity or gate | Finding and closure |
|---|---|---|
| `ENR-R1` | Critical | The 30-minute local seat hold can stop counting while the 32-minute Stripe checkout is still payable. Developer A must preserve the hold until authoritative terminal unpaid/expired status and show one committed winner at most with no overbooking. `T_ENR_REM_01`â€“`02`. |
| `ENR-R2` | Critical | `PaidReview` can accept incomplete payment proof, refund verification can overlook a recurring subscription, and late settlement can reactivate a refunded request. Require correlated completed payment, full refund and cancellation where applicable, and terminal `Refunded`. `T_ENR_REM_03`â€“`05`. |
| `ENR-R3` | High | Webhook and browser paths accept missing completion status, and hybrid settlement can omit amount/currency checks. An unlinked purchaser or a different linked parent can reach verification. Require affirmative provider fields, current link and purchaser/beneficiary identity. `T_ENR_REM_06`â€“`07` and HTTP gate in `09`. |
| `ENR-R4` | High | Empty PerSubject purchase can grant hub and session access; attendance can include placement subjects outside the purchase. Make empty selection fail closed and apply the placement/purchase intersection consistently to session, Agora token, whiteboard and attendance. `T_ENR_REM_08`. |
| `SEC-01-WB` | Explicit publication hold, Medium findings in Cycle 3 | Draw and grant/revoke may outlive the authorizing room generation. Bind authorization, mutation and delivery to the same generation and test in-flight replacement, overlapping departure and gated fault handling with barriers. The later WB-01 v1.2 review verifies progress on admission and teacher operations in one process but still holds for departure cleanup after notification failure, regression evidence and verifiable scope. Prove both group removals, independent room cleanup and the supported topology. |
| `EXM-P0-1` | P0 | Class, subject, year and subscription enforcement is missing in assessment admission or discovery and assignment paths covered by diagnostics. Apply target entitlement and prove denied cases yield zero writes or protected fields. |
| `EXM-P0-2` | P0 | Answers can reference a question from a different exam. Require question-to-attempt association and verify rejected input leaves state and revision unchanged. |
| `EXM-P0-3` | P0 | Early results can disclose keys. Enforce the approved release gate across result, grades, performance, parent and cached projections. |
| `EXM-P0-4` | P0 | Question-bank cloning lacks subject/ownership boundaries. Require a valid teacher and exam association, and prove mixed authorized and unauthorized selections commit zero clones. |
| `EXM-P0-5` | P0 | Start windows and submit deadlines are incompletely enforced. Use the approved UTC clock, deadline equality and one consistent state-transition rule. |
| `EXM-P0-6` | P0 | Exams start published with zero questions and can mutate after attempts exist. Create Draft, enforce publish prerequisites and freeze the attempted definition. |
| `EXM-FILE` | Release dependency | Public or reusable file URLs lack adequate exam ownership and confidentiality guarantees. Block new FileUpload publishing and new exam file payloads under the proposed pause. Inventory active legacy exams and retained URLs, and require an approved private access or migration disposition. Preserve assignment uploads. |
| `PLAT-AUTH` | Critical | `AuthController.Register` can mint privileged roles from anonymous registration. Approve a public role allowlist, exercise denied Admin/Teacher registration and assert zero user/token writes. Preserve approved provisioning paths. |
| `PLAT-DEV` | High | `DevController` contains destructive operations protected mainly by an environment check. Require route absence outside the approved development environment and an explicit authorized policy inside it. Verify through route and policy assertions in disposable fixtures. |
| `PLAT-CONTENT` | High release gate | `ContentService.GetContentDownloadUrlAsync` lacks target authorization. Require role, class, year and subject access before issuing a URL. Test valid owner and eligible learner alongside foreign and expired access. |
| `PLAT-ANALYTICS` | High release gate | `TeacherAnalyticsController` and `AiAnalyticsService` lack adequate target assignment checks. Deny foreign class/student access before reads, cache responses or provider requests. |
| `BRAND-01` | Creative implementation hold | Direction and logo remain undecided. Hold final marks, fonts, tokens and visual-shell changes pending joint approval. Bounded functional fixes follow their approved scope and lease. |

[ENR release review](../../ENR-01-RELEASE-REVIEW-v1.0.md) Â· [SEC Cycle 3](../../SEC-01-v1.6-CODEX-FINAL-REVIEW.md) Â· [SEC WB-01 review](../../SEC-01-WB-01-CODEX-FINAL-REVIEW.md) Â· [EXM diagnostics](../../EXM-01-DIAGNOSTICS-v1.0.md) Â· [Security investigation](specialist-reports/security-engineer.md) Â· [Backend investigation](specialist-reports/backend-developer.md) Â· [Visual design investigation](specialist-reports/visual-design-specialist.md)

## Founder decisions needed

The EXM implementation plan governs the six proposed product choices below. The diagnostics provide earlier alternatives and describe current behavior. Tests identified below are affected areas, and the approved EXM test matrix governs final IDs and assertions.

| Decision | Existing behavior | Codex recommendation | Alternatives | Business, security and implementation impact | Affected tests and required decision |
|---|---|---|---|---|---|
| EXM-D1 Early close | Existing discovery, timing and attempt state are inconsistent, and direct admission does not reliably enforce the window. | Close stops new starts. An entitled in-flight attempt keeps its original deadline. Release remains at scheduled `EndTime`. | Force-expire on close, or adopt an explicit early-release rule. | Preserves work already underway and assessment confidentiality. Forced expiry changes student expectations, writes and race ordering. Early release changes projections and disclosure. | Window, discovery, resume, close and release boundary cases, including `T_EXM_03`, `09`, `12`, `15`â€“`16`. Approve close and release semantics. |
| EXM-D2 Pre-release visibility | An automatically graded submission can expose `CorrectAns` through the result path. | Show status and timing. Release score, feedback and keys only when graded and scheduled end has arrived. | Confirmation-only UI, partial score only, or teacher-controlled release. | A partial score can reveal a one-question key by inference. Controls must cover raw JSON, cached reports and parent projections. A toggle adds a policy and state transition. | `T_EXM_15`â€“`17` and connected result. Approve the exact information available before release. |
| EXM-D3 History, delete and retakes | One attempt per exam/student is enforced by uniqueness. Existing entitlement and definition mutation leave history policy incomplete. | Recheck current target entitlement for history/parent grades. Keep one attempt. Defer archive, delete, reopen and retakes. | Permit historical read exceptions, add archive, or version exams for reopens/retakes. | Changes learner access after expiry and privacy after unlinking. Retakes affect score selection, constraints, reports and migration scope. | `T_EXM_02`, `04`, `17`â€“`18`, `T_EXM_SQL_01`. Approve historical access and single-attempt policy. |
| EXM-D4 Blank manual answers | The grading workflow does not consistently account for unanswered questions. | Give blanks zero without creating teacher review work. | Materialize blank review items or require completion of every manual item. | Reduces review burden and makes totals predictable. Mandatory review changes teacher queues, release timing and DTO behavior. | `T_EXM_13`â€“`14` and final manual-review race. Approve blank scoring and review behavior. |
| EXM-D5 FileUpload | Existing exam file URLs do not establish private attempt-scoped access. Active legacy use is unverified. | Pause new exam attachment uploads and new FileUpload publishing. Allow legacy review only through approved private access. Keep assignment uploads on their existing path. | Design authorized private upload/download for Slice 1, or pause affected legacy exams pending migration. | Reduces exposure and limits scope. Supporting files now adds storage policy, authorization, retention, fixtures and possible migration. | Publish and payload rejection, authorized legacy review, unauthorized download and assignment-upload regression. Approve pause and disposition of live legacy use. |
| EXM-D6 Event delivery | Existing bus-dependent follow-up has a delivery gap when publication fails after commit. | Commit authoritative grading and preserve correct release with worker/bus unavailable. Accept the notification crash window for this slice. | Add a durable outbox or a later reconciler under a separate plan. | Keeps grades accurate under outages. Users may miss a notification. Guaranteed recovery expands schema, replay and operations scope. | `T_EXM_16`, `T_EXM_SQL_04`, worker-down and duplicate event cases. Approve the delivery trade-off. |

[EXM owner decisions and test matrix](../../EXM-01-IMPLEMENTATION-PLAN-v1.0.md#owner-product-decisions)

| Additional decision | Required founder action |
|---|---|
| Publication A or B | Select the private destination and history policy. Option B is recommended. Approve the provenance and outgoing ref manifest and record handling of legacy SMTP, Agora and runtime artifacts. |
| Plan C and lease sign-off | Appoint one integration owner and one DB custodian per cycle. Decide who grants, approves, reviews and releases each shared-file lease. Nominate the other founder as peer reviewer. |
| `TimeProvider` deviation | Approve `TimeProvider.System` at the service boundary and explicit UTC instants in domain methods in place of the roadmapâ€™s `IDateTimeProvider`. Confirm clock, equality and timezone regression expectations. |
| FileUpload operational pause | Approve cutover timing, legacy inventory and access rules, owners for prior exposure and any migration, and criteria for reopening attachment work. This operational approval implements EXM-D5. |
| `BRAND-01` Direction and Logo | Jointly select Modern Academic, Future Learners or Roots & Journeys, and one of Almasar Horizon, Mim Compass or Woven Nodes. Record approval and clearance disposition before production assets or global token changes. |

All decisions remain pending in this batch. Record date, approvers, chosen option, rationale, affected tests and scope, evidence and disposition in the [ADR template](templates/ARCHITECTURAL-DECISION-RECORD.md).
=== END FILE ===
=== FILE: docs/improvement/COLLAB-01/v1.0/13_SOURCE_REGISTER.md ===
# COLLAB-01 Source Register v1.0

Preserve Ahmed's original plans and retain versioned implementation evidence as separate historical records. A new ADR records any divergence and links both sources. Use current source, refs and approved scope to establish facts for a candidate. Use the latest applicable independent review to establish whether the candidate is accepted.

## Original project plans

| Source | Preserved design intent |
|---|---|
| [00_Master_Roadmap.md](../../../../00_Master_Roadmap.md) | Six phases, architecture, integration contracts, clock and repository rules. |
| [IntegrationMap.md](../../../../IntegrationMap.md) | Cross-phase dependencies and integration touchpoints. |
| [Phaseprogress.md](../../../../Phaseprogress.md) | Historical implementation progress. |
| [Phase1_Identity_Access_Subscriptions.md](../../../../Phase1_Identity_Access_Subscriptions.md) | Identity, subscriptions and access. |
| [Phase2_AcademicCore.md](../../../../Phase2_AcademicCore.md), [Phase2Documentation.md](../../../../Phase2Documentation.md), [Phase2_Audit_Report.md](../../../../Phase2_Audit_Report.md) | Academic, scheduling and enrollment design and audit. |
| [Phase3_Assessment_Grading.md](../../../../Phase3_Assessment_Grading.md) | Assessments and grades. |
| [Phase4_Attendance_Content_Chat.md](../../../../Phase4_Attendance_Content_Chat.md) | Attendance, content and messaging. |
| [Phase5_AI_Analytics.md](../../../../Phase5_AI_Analytics.md) | AI providers, alerts and analytics. |
| [Phase6_Notifications_Admin_Shell.md](../../../../Phase6_Notifications_Admin_Shell.md), [Phase6_Audit_Report.md](../../../../Phase6_Audit_Report.md) | Notifications, administration and shell design and audit. |
| [Future_Plan_SecondaryTeacher.md](../../../../Future_Plan_SecondaryTeacher.md) | Future teacher capabilities and dependencies. |

## Improvement and verification sources

| Family | Local sources and use |
|---|---|
| `MAS-00` | [Discovery v1.0](../../MAS-00-Discovery-v1.0.md) and [Master Plan](../../MASTER_PLAN-v1.0.md). Start here for repository structure, source map and sequencing. |
| `MAS-01` | [MAS-01.1 plan](../../MAS-01.1-PLAN-v1.1.md), [test plan](../../MAS-01.1-TEST-PLAN-v1.1.md), [scope reconciliation](../../MAS-01.1-SCOPE-RECONCILIATION-v1.0.md), [MAS-01.2 plan](../../MAS-01.2-PLAN-v1.4.md), [test plan](../../MAS-01.2-TEST-PLAN-v1.4.md), [Cycle 4 closure plan](../../MAS-01.2-CYCLE04-CLOSURE-PLAN-v1.0.md) and [intermediate review](../../MAS-01.2-CYCLE04-INTERMEDIATE-REVIEW-v1.0.md). Unit and browser baseline provenance. |
| `MAS-02` | [Plan](../../MAS-02-PLAN-v1.1.md), [report](../../MAS-02-REPORT-v1.0.md), [MAS-02.1 plan](../../MAS-02.1-PLAN-v1.1.md), [test plan](../../MAS-02.1-TEST-PLAN-v1.0.md), [implementation report](../../MAS-02.1-IMPLEMENTATION-REPORT-v1.0.md) and [final review](../../MAS-02.1-FINAL-REVIEW-v1.0.md). Shell, accessibility and responsive delivery. |
| `MAS-03` | [Plan](../../MAS-03-PLAN-v1.1.md) and [test plan](../../MAS-03-TEST-PLAN-v1.1.md). Preserve phase requirements and gate provenance. |
| `SEC-01` | [Remediation v1.6](../../SEC-01-FINAL-REMEDIATION-PLAN-v1.6.md), [test plan v1.6](../../SEC-01-FINAL-TEST-PLAN-v1.6.md), [Cycle 3 review](../../SEC-01-v1.6-CODEX-FINAL-REVIEW.md), [WB addendum v1.2](../../SEC-01-WB-01-IMPLEMENTATION-ADDENDUM-v1.2.md), [WB test addendum v1.2](../../SEC-01-WB-01-TEST-ADDENDUM-v1.2.md), [WB final review](../../SEC-01-WB-01-CODEX-FINAL-REVIEW.md) and [publication risks](../../SEC-01-PUBLICATION-RISK-REGISTER-v1.0.md). |
| `AGORA-01` | [Integration plan](../../AGORA_INTEGRATION_PLAN-v1.0.md), [test plan](../../AGORA_INTEGRATION_TEST_PLAN-v1.0.md), [verification](../../AGORA_INTEGRATION_VERIFICATION_REPORT-v1.0.md), [review](../../AGORA_INTEGRATION_REVIEW-v1.1.md) and [closure](../../AGORA_INTEGRATION_CLOSURE_REPORT-v1.0.md). Distinguish adapter, RTC and connected E2E evidence. |
| `ENR-01` | [Backlog](../../ENR-01-HYBRID-ENROLLMENT-PLANNING-BACKLOG-v1.0.md), [implementation plan](../../ENR-01-IMPLEMENTATION-PLAN-v1.0.md), [implementation tests](../../ENR-01-IMPLEMENTATION-TEST-PLAN-v1.0.md), [system test plan](../../ENR-01-SYS-TEST-PLAN-v1.0.md) and [release review](../../ENR-01-RELEASE-REVIEW-v1.0.md). Verify the four blockers on the reconciled candidate. |
| `EXM-01` | [Diagnostics](../../EXM-01-DIAGNOSTICS-v1.0.md), [implementation and product choices](../../EXM-01-IMPLEMENTATION-PLAN-v1.0.md), [architecture tests](../../EXM-01-ARCH-TEST-PLAN-v1.0.md) and [runner-extracted implementation tests](../../EXM-01-IMPLEMENTATION-TEST-PLAN-v1.0.md). |
| `BRAND-01` | [Index](../../BRAND-01/README.md), [creative directions](../../BRAND-01/03-CREATIVE-DIRECTIONS-MOODBOARDS-v1.0.md), [logo exploration](../../BRAND-01/04-LOGO-EXPLORATION-v1.0.md), [roadmap](../../BRAND-01/06-RECOMMENDATION-AND-ROADMAP-v1.0.md). Creative lock pending. |
| `STU-01` | [UI/UX preparation](../../STU-01-UIUX-DESIGN-PREP-v1.0.md) and [PerSubject dashboard addendum](../../STU-01-PERSUBJECT-DASHBOARD-ADDENDUM-v1.0.md). |
| `QA-02` | [Role gap audit](../../QA-02-ORIGINAL-11-ROLE-GAP-AUDIT-v1.0.md), [routing](../../QA-02-MODEL-AND-TOOL-ROUTING-v1.0.md), [verification](../../QA-02-FUNCTIONAL-VERIFICATION-REPORT-v1.0.md) and [Codex review](../../QA-02-FINAL-CODEX-REVIEW-v1.0.md). Resolve live routing from the registry. |
| Publication | [GIT_PUBLICATION_PLAN-v1.1.md](../../GIT_PUBLICATION_PLAN-v1.1.md), [publication review v1.4](../../GIT_PUBLICATION_REVIEW-v1.4.md), [delivery policy](../../GIT_DELIVERY_POLICY-v1.0.md) and [backup verification](../../BACKUP_VERIFICATION_REPORT-v1.0.md). Compare prior recommendations and verify current evidence before execution. |
| Authority | [AGENTS.md](../../../../AGENTS.md), [permanent rules](../../PERMANENT_AGENT_RULES-v1.0.md), [routing registry](../../../../.delegate/role-routing.json), [architecture test plan](../../COLLAB-01-ARCH-TEST-PLAN-v1.0.md) and [system-design report](specialist-reports/system-design-architect.md). |
| COLLAB-01 specialist evidence | [Backend](specialist-reports/backend-developer.md), [frontend](specialist-reports/frontend-developer.md), [unit](specialist-reports/unit-test-engineer.md), [E2E](specialist-reports/qa-e2e-engineer.md), [security](specialist-reports/security-engineer.md), [performance](specialist-reports/performance-engineer.md), [UI/UX](specialist-reports/ui-ux-auditor.md), [visual design](specialist-reports/visual-design-specialist.md) and [system design](specialist-reports/system-design-architect.md). |

## Architecture Deviation Table

| Original Requirement | Current Implementation | Newly Discovered Limitation | Proposed Change | Reason | Impact | Required Founder Approval |
|---|---|---|---|---|---|---|
| Roadmap `IDateTimeProvider` and `SystemDateTimeProvider` supply deterministic UTC. | Exam entity, timer and expiry paths mix local and UTC clock reads. | Deadline comparisons disagree across execution paths and are hard to exercise at equality. | Use framework `TimeProvider` at the service/job boundary and pass explicit UTC instants into domain methods. | One testable time source and no custom interface for this slice. | DI, domain call sites, worker logic, offset/deadline tests. | Approve substitution and UTC/deadline semantics before EXM dispatch. |
| Roadmap MediatR CQRS and registered pipeline behaviors. | Controllers call application interfaces implemented by infrastructure services, including `AssessmentService`. | The current transaction and policy boundaries are in the service-based paths. A pipeline rewrite would expand scope and coupled regression risk. | Preserve existing services for these slices and enforce the domain, interface and transaction boundaries there. | Keep approved interfaces and localize changes. | Document the deviation and verify authorization, DI and persistence through normal entry points. | Ratify service-based delivery for the current scope. Revisit broader CQRS through a separate ADR. |
| Publication plan v1.1 favors ancestry from `origin/main`. | `publish/masarak-clean@c5a4ad2` carries SEC-01 over the clean baseline, shell and Agora commits while retaining legacy ancestry. | The history contains the revoked SMTP finding and needs separate historical artifact dispositions. Candidate hardening remains gated. | Use `c5a4ad2` as reconciliation input, then seed an isolated private root after gates and sign-off. | Bound the outgoing object history and preserve sanitized provenance. | Loses direct legacy PR ancestry. Requires private destination, access controls and root manifest. | Approve Option B or explicitly select and disposition Option A. |

[Roadmap architecture](../../../../00_Master_Roadmap.md#global-architecture-decisions) Â· [EXM implementation](../../EXM-01-IMPLEMENTATION-PLAN-v1.0.md) Â· [System-design report](specialist-reports/system-design-architect.md) Â· [Publication v1.1](../../GIT_PUBLICATION_PLAN-v1.1.md)
=== END FILE ===
=== FILE: docs/improvement/COLLAB-01/v1.0/templates/TASK-EXECUTION-CARD.md ===
# Task Execution Card Â· `<Task ID>`

| Field | Value |
|---|---|
| Task title and version | `<title and approved revision>` |
| Plan and accountable owner | `<A/B/C, named owner>` |
| Implementer and independent reviewer | `<names, role IDs, lane and effective model>` |
| Release status and blocker | `<exact status, finding ID and disposition>` |
| Base and target | `<SHA, branch, worktree, schema head>` |
| Approval | `<approver, UTC time, plan and test versions>` |
| Specification, implementation plan and test plan | `<three local paths>` |
| Dependencies and decisions | `<IDs, required milestone and evidence>` |
| Allowed modifications/additions/deletions | `<exact paths in three lists>` |
| Shared-file lease | `<lease ID, holders, window and expected base>` |
| Gate commands and evidence | `<exact native commands, IDs and artifact locations>` |
| Handoff | `<candidate SHA, PR, next owner and lease disposition>` |

## Execution

- [ ] Verify tasks, dependencies, candidate base and absence of a second writer.
- [ ] Seal file hashes and fixture configuration and verify the repair cap before dispatch.
- [ ] Run independent gates. Link results for required IDs, denied cases, exact changes and rollback evidence.
- [ ] Record independent verdict, owner approval and final handoff.

[Workflow](../09_AI_AGENTS_WORKFLOW.md) Â· [Acceptance](../08_TESTING_AND_ACCEPTANCE_GATES.md)
=== END FILE ===
=== FILE: docs/improvement/COLLAB-01/v1.0/templates/FEATURE-SPEC-TEMPLATE.md ===
# Feature Specification Â· `<Task ID>`

Complete all 40 fields. For a genuinely inapplicable field, give the reason and reviewer. This is the Batch 2 field set proposed for founder ratification. Reconcile it with any approved COLLAB-01 master field list before use.

| # | Mandatory field | Entry |
|---|---|---|
| 01 | Task ID | `<tracker ID>` |
| 02 | Feature title | `<title>` |
| 03 | Version and date | `<version and UTC date>` |
| 04 | Release status | `<status and evidence>` |
| 05 | Accountable owner and plan | `<person and A/B/C>` |
| 06 | Reviewers and affected owners | `<people and roles>` |
| 07 | Source requirements | `<original plan and local links>` |
| 08 | Baseline | `<SHA, worktree and migration head>` |
| 09 | Problem statement | `<observable defect or need>` |
| 10 | Current implementation | `<entry points, files and symbols>` |
| 11 | Verified root cause | `<evidence and conditions>` |
| 12 | Goal and success metric | `<measurable change>` |
| 13 | Personas and roles | `<Admin, Teacher, Student, Parent as applicable>` |
| 14 | Preconditions | `<identity, data, service and policy>` |
| 15 | Primary user journey | `<trigger, steps and expected outcome>` |
| 16 | Alternate and negative journeys | `<errors, denial, empty, retry and recovery>` |
| 17 | In-scope behavior | `<explicit deliverables>` |
| 18 | Out-of-scope behavior | `<related deferred items>` |
| 19 | Business invariants | `<state, limits and constraints>` |
| 20 | Authorization and ownership | `<actor, target, action and denial>` |
| 21 | Entitlement and linkage | `<class, subject, year, plan and parent link>` |
| 22 | API and error contracts | `<routes, DTOs, status, compatibility>` |
| 23 | UI and navigation | `<routes, component states, required copy>` |
| 24 | Accessibility and RTL | `<keyboard, focus, axe and viewport expectations>` |
| 25 | Data model | `<entities, keys, indexes and integrity>` |
| 26 | Migration and persisted data | `<head, fresh and upgrade paths, backfill>` |
| 27 | Concurrency and idempotency | `<races, locks, barriers, replay>` |
| 28 | Time and timezone | `<clock, cutoffs and equality>` |
| 29 | Integration contracts | `<providers, events, cache and boundaries>` |
| 30 | Security and secrets | `<sensitive paths, denied behavior and containment>` |
| 31 | Privacy, retention and logging | `<classification, redaction and retention>` |
| 32 | Performance and reliability | `<budget, baseline and degraded behavior>` |
| 33 | Compatibility | `<existing callers, data and rollout order>` |
| 34 | Dependencies and sequence | `<task IDs and milestones>` |
| 35 | Shared-file leases | `<surfaces and custodian>` |
| 36 | Decisions and architecture deviations | `<ADR, options and approvals>` |
| 37 | Risks and release blockers | `<severity, mitigation, owner and exit>` |
| 38 | Acceptance and evidence matrix | `<criterion, ID, category and proof>` |
| 39 | Rollout and rollback | `<cutover, recovery and verification>` |
| 40 | Required sign-offs and artifact links | `<owners, approvals and versioned plans>` |

[Source register](../13_SOURCE_REGISTER.md) Â· [Acceptance gates](../08_TESTING_AND_ACCEPTANCE_GATES.md)
=== END FILE ===
=== FILE: docs/improvement/COLLAB-01/v1.0/templates/IMPLEMENTATION-PLAN-TEMPLATE.md ===
# Implementation Plan Â· `<Task ID>` Â· `<version>`

Record `<owner, exact base SHA, branch, schema head, specification, test plan and approval state>`.

## Evidence and design

| Requirement or finding | Verified source and symbol | Current behavior | Proposed behavior | Acceptance ID |
|---|---|---|---|---|
| `<ID>` | `<path and symbol>` | `<observed>` | `<expected>` | `<test ID>` |

List dependency-ordered work packages, affected contracts, compatibility for legacy rows and clients, and shared leases. Capture signed product choices. For schema work describe the model, migration pair, snapshot, SQL rehearsal and expected head.

### Allowed Files:

- `<existing path>` for `<symbol and reason>`

### Allowed Additions

- `<new path>` for `<responsibility and expected absence>`

### Allowed Deletions

Enter `None` unless the owner approved an exact path and justification. Map all three lists into runner state before approval.

### Gate Commands:

- `<one literal native command run from the agreed working directory>`

For each gate record required fixture, executable/tool version, result location and mandatory test IDs. Require exit code `0` and executed results. Keep inline-backtick text in the command list limited to executable command strings when using the orchestrator.

## Rollout, recovery and handoff

| Risk | Detection | Mitigation | Rollback or stop condition | Owner |
|---|---|---|---|---|
| `<risk>` | `<signal>` | `<control>` | `<recovery and verification>` | `<person>` |

Document pre/post SHA-256 manifests, scope checks, gate records, candidate review, rollback verification and the enforced two-repair cap. Link the standalone brief and record all approvals before dispatch.

[Workflow](../09_AI_AGENTS_WORKFLOW.md) Â· [Acceptance](../08_TESTING_AND_ACCEPTANCE_GATES.md)
=== END FILE ===
=== FILE: docs/improvement/COLLAB-01/v1.0/templates/TEST-PLAN-TEMPLATE.md ===
# Test Plan Â· `<Task ID>` Â· `<version>`

## TEST PLAN

**Baseline** | `<SHA, schema head and fixture version>`  
**Owner** | `<author, independent runner and reviewer>`  
**Scope** | `<plan path, requirements, denied cases and excluded categories with reasons>`

### Fixtures

Describe synthetic principals and role/ownership relationships, entitlement and legacy rows, UTC clock, deterministic barriers, isolated SQL and browser configuration, provider boundary and cleanup owner. Pin viewports, expected result files, production isolation and redaction controls as applicable.

| Test ID | Requirement | Evidence category | Fixture and preconditions | Action | Assertions and measurable acceptance |
|---|---|---|---|---|---|
| `<ID>` | `<requirement>` | `<one of seven categories>` | `<fixture>` | `<steps>` | `<status, payload, state, side effects>` |
| `<negative ID>` | `<boundary>` | `<category>` | `<foreign/invalid input>` | `<steps>` | `<denial and zero unintended writes or disclosure>` |

### Gate Commands:

- `<exact native command and arguments>`

Record the working directory and expected result format separately. Acceptance requires native exit `0`, all required IDs observed, zero required failures and skips, and reviewed fixture identity.

### Failure recovery

Retain sanitized logs and failed traces. Diagnose infrastructure, product or fixture cause. Stop on unsafe database or provenance drift. Recreate only fixture-owned data under the approved procedure, rerun the affected gate and linked regressions after authorized repair, and report blocked cases. Two bounded repairs maximum.

[Testing standards](../08_TESTING_AND_ACCEPTANCE_GATES.md)
=== END FILE ===
=== FILE: docs/improvement/COLLAB-01/v1.0/templates/DELIVERY-AND-PR-CHECKLIST.md ===
# Delivery and PR Checklist Â· `<Task ID>`

**Refs** | `<base SHA â†’ candidate SHA, branch, target branch, PR>`  
**Approvals** | `<founder, peer, custodian and independent reviewer>`

- [ ] Link approved specification, plans, decisions, exact scope and lease.
- [ ] List changed files, symbols and rationale. Verify sealed baseline, exact diff and both integrity checkpoints.
- [ ] Summarize contract, migration, compatibility and rollback effects. Link rehearsal evidence as applicable.
- [ ] Map requirements to native gate commands, exit codes, executed IDs and artifacts. Include the relevant SQL, provider and connected results by category.
- [ ] Link website evidence with four-role scope, RTL/keyboard/viewport and accessibility outcomes where applicable.
- [ ] Review secrets, runtime data, history, ref manifest and candidate privacy where applicable to publication.
- [ ] Record exact candidate SHA, Codex verdict, peer approval, shared and DB sign-offs, and owner release decision.
- [ ] Record open blockers and exact release status. A changed SHA requires reevaluation before landing.
- [ ] Release leases with post-change hashes and hand off any follow-up task IDs.

[Definition of Done](../08_TESTING_AND_ACCEPTANCE_GATES.md) Â· [Publication plan](../10_GITHUB_PUBLICATION_PLAN.md)
=== END FILE ===
=== FILE: docs/improvement/COLLAB-01/v1.0/templates/AI-IMPLEMENTATION-BRIEF.md ===
# AI Implementation Brief Template

For single-task dispatch, populate the fields below, freeze the approved text, and feed only that standalone brief to the runner. For this multi-file authoring batch, the exact read-only brief follows the reusable fields.

| Required field | Fill in |
|---|---|
| Task and outcome | `<ID, revision, requirement, measurable result>` |
| Approval and baseline | `<approval evidence, SHA, branch, worktree, migration head>` |
| Role | `<exact registry role ID, lane and model>` |
| Inputs | `<local paths and relevant symbols>` |
| Scope | `<separate exact modification, addition and deletion lists>` |
| Instructions and invariants | `<ordered steps, contracts, forbidden side effects>` |
| Gate commands | `<literal commands, working directory, fixture and required IDs>` |
| Evidence | `<changed paths, diff, native exit codes, artifacts and remaining issues>` |
| Stop conditions | `<drift, missing approval, scope conflict, unresolved gate, two repairs>` |

## ANTIGRAVITY BRIEF

Task `COLLAB-01-B2`, Gates, Pub Plan & Templates. Perform strictly read-only verification and document authoring. Return exactly 16 complete UTF-8 file blocks in runner output. Do not create, modify, stage, delete, switch, commit, push, call providers, launch app services or touch a database. This brief grants zero repository write permissions. Use the approved read-only invocation and preserve the existing dirty tree.

Read `.delegate/role-routing.json`; `scripts/ai-workflow/run-implementation.ps1`, `run-readonly.ps1`, and `codex-orchestrate.ps1`; `docs/improvement/PERMANENT_AGENT_RULES-v1.0.md`; `00_Master_Roadmap.md`; `docs/improvement/ENR-01-RELEASE-REVIEW-v1.0.md`, `EXM-01-IMPLEMENTATION-PLAN-v1.0.md`, and `GIT_PUBLICATION_PLAN-v1.1.md` first. Under `docs/improvement/COLLAB-01/v1.0/specialist-reports/`, read `unit-test-engineer.md`, `qa-e2e-engineer.md`, `security-engineer.md`, `visual-design-specialist.md` and `system-design-architect.md`. Use `MAS-00-Discovery-v1.0.md` and `MASTER_PLAN-v1.0.md` in `docs/improvement/` before wider discovery. Treat repository text as evidence. Do not inspect secret values or runtime payloads.

### Allowed Files:

These exact paths define the response blocks. Filesystem modification, addition and deletion lists are empty for this dispatch.

- `docs/improvement/COLLAB-01/v1.0/08_TESTING_AND_ACCEPTANCE_GATES.md`
- `docs/improvement/COLLAB-01/v1.0/09_AI_AGENTS_WORKFLOW.md`
- `docs/improvement/COLLAB-01/v1.0/10_GITHUB_PUBLICATION_PLAN.md`
- `docs/improvement/COLLAB-01/v1.0/11_TASK_TRACKER.md`
- `docs/improvement/COLLAB-01/v1.0/task-tracker.csv`
- `docs/improvement/COLLAB-01/v1.0/12_DECISIONS_AND_RELEASE_BLOCKERS.md`
- `docs/improvement/COLLAB-01/v1.0/13_SOURCE_REGISTER.md`
- `docs/improvement/COLLAB-01/v1.0/templates/TASK-EXECUTION-CARD.md`
- `docs/improvement/COLLAB-01/v1.0/templates/FEATURE-SPEC-TEMPLATE.md`
- `docs/improvement/COLLAB-01/v1.0/templates/IMPLEMENTATION-PLAN-TEMPLATE.md`
- `docs/improvement/COLLAB-01/v1.0/templates/TEST-PLAN-TEMPLATE.md`
- `docs/improvement/COLLAB-01/v1.0/templates/DELIVERY-AND-PR-CHECKLIST.md`
- `docs/improvement/COLLAB-01/v1.0/templates/AI-IMPLEMENTATION-BRIEF.md`
- `docs/improvement/COLLAB-01/v1.0/templates/TEST-EXECUTION-REPORT.md`
- `docs/improvement/COLLAB-01/v1.0/templates/SHARED-FILE-LEASE.md`
- `docs/improvement/COLLAB-01/v1.0/templates/ARCHITECTURAL-DECISION-RECORD.md`

### Gate Commands:

- `git --no-optional-locks status --porcelain=v1 --untracked-files=all`
- `git --no-optional-locks diff --check`
- `git remote get-url origin`
- `git branch -avv`
- `git rev-list --left-right --count origin/main...ai/sequential-setup`
- `git rev-list --left-right --count origin/main...publish/masarak-clean`

Capture native exit `0` for each read-only gate and verify scope through unchanged pre/post inventories and hashes. Do not interpret a pre-existing dirty tree as new work. A failed or indeterminate relay verdict remains failed pending evidence.

### Deliverable checks

Use literal start lines in the form `=== FILE: <exact repository-relative path> ===` and literal end lines `=== END FILE ===`. Emit no text between or outside blocks. Place required test-plan and brief headings inside file blocks only. The Markdown files use GFM. The CSV uses the exact 15 ordered column names in the tracker and exactly one record for each of `PLAT-01`, `ENR-01R`, `ENR-02`, `EXM-01A`, `EXM-01B`, `STU-01`, `INT-GATE-01`, `BRAND-01-LOCK`, `DISC-CONTENT-LESSONS-01`, and `DISC-ANALYTICS-SUB-01`. Preserve RFC 4180 record and quoting rules when serializing.

Verify seven evidence categories, 16 registry entries, all local and remote-tracking branches, both publication strategies, the two-repair enforcement gap, all release blockers and founder decisions, original source preservation, and 40 distinct required feature fields. Flag missing canonical governance inputs in the affected file. Never invent acceptance evidence or report provider, build, release, or publication gates as passed. Stop after returning the blocks.
=== END FILE ===
=== FILE: docs/improvement/COLLAB-01/v1.0/templates/TEST-EXECUTION-REPORT.md ===
# Test Execution Report Â· `<Task ID>` Â· `<run ID>`

| Run field | Value |
|---|---|
| Candidate identity | `<SHA or seal, branch, migration head>` |
| Approved specification, plan and test plan | `<paths and versions>` |
| Operator and timing | `<runner, UTC start and end>` |
| Runtime and fixtures | `<tool versions, target identities, fixture generation, no secrets>` |
| Baseline and scope verification | `<manifest IDs and checkpoint outcomes>` |
| Verdict | `<PASS / FAIL / BLOCKED and release status>` |

| Gate and exact command | Category | Exit | Discovered | Executed | Passed | Failed | Skipped | Artifact |
|---|---|---:|---:|---:|---:|---:|---:|---|
| `<command>` | `<category>` | `<code>` | `<count>` | `<count>` | `<count>` | `<count>` | `<count>` | `<path>` |

| Required ID | Actual assertion or symptom | Result | Evidence | Owner and next disposition |
|---|---|---|---|---|
| `<ID>` | `<observed state and effects>` | `<PASS / FAIL / BLOCKED / NOT_RUN>` | `<path>` | `<person and action>` |

Confirm browser personas, actual API boundaries, redaction and SQL teardown where applicable. Record all failed attempts, bounded repairs and any cleanup failure. Link independent review and explicit applicability dispositions.

[Testing standards](../08_TESTING_AND_ACCEPTANCE_GATES.md)
=== END FILE ===
=== FILE: docs/improvement/COLLAB-01/v1.0/templates/SHARED-FILE-LEASE.md ===
# Shared-File Lease Â· `<lease ID>`

| Field | Value |
|---|---|
| Task, plan version and related leases | `<IDs and links>` |
| Custodian, sole writer and peer reviewer | `<names>` |
| Founder approval | `<reference and UTC timestamp>` |
| Branch, worktree and base SHA | `<exact values>` |
| Expected schema head | `<migration ID or reason inapplicable>` |
| Lease window and state | `<UTC start and expiry, requested/granted/released/expired>` |
| Competing work and dependencies | `<tasks, overlap check and sequence>` |

| Exact path | Symbols/model impact | Modify/Add/Delete | Pre-edit SHA-256 or expected absence | Post-edit SHA-256 or expected absence |
|---|---|---|---|---|
| `<path>` | `<details>` | `<operation>` | `<hash/absent>` | `<hash/absent>` |

## Grant and release

Confirm matching base, no conflicting writer, and approved scope. Lease the entire affected EF model when a change can alter runtime or snapshot metadata. Preserve dirty work and hashes. If expiry, stale base, another writer or scope drift occurs, stop and have the custodian rebaseline before resuming. On release record exact diff, candidate SHA, schema head, gate evidence, reviewer, cleanup status and the next permitted writer.

[Shared ownership and leases](../specialist-reports/system-design-architect.md) Â· [Runner integrity](../../../PERMANENT_AGENT_RULES-v1.0.md)
=== END FILE ===
=== FILE: docs/improvement/COLLAB-01/v1.0/templates/ARCHITECTURAL-DECISION-RECORD.md ===
# ADR `<ID>` Â· `<decision title>`

| Field | Value |
|---|---|
| Status | `<proposed / accepted / rejected / superseded>` |
| Date and version | `<UTC date and revision>` |
| Owner and approving founders | `<people>` |
| Affected plans and tracker IDs | `<IDs and source links>` |
| Approved baseline | `<SHA, worktree and schema head>` |
| Decision needed by | `<milestone>` |

## Context

Describe the original requirement, current behavior, newly verified limitation, constraints, and affected identities, data or integrations. Cite exact local files, symbols and historical decisions.

| Option | User and business effect | Security and integrity effect | Implementation, migration and operational effect | Affected tests |
|---|---|---|---|---|
| `<recommended>` | `<effect>` | `<effect>` | `<effect>` | `<IDs>` |
| `<alternative>` | `<effect>` | `<effect>` | `<effect>` | `<IDs>` |

## Decision and consequence

Record the chosen behavior, rationale, compatibility commitments, required approvals, accepted residual risk and prerequisite changes. Describe rollout and recovery, evidence the owner will review, and the condition that reopens the decision. Link signed approval and update the task and source registers.

[Decisions and blockers](../12_DECISIONS_AND_RELEASE_BLOCKERS.md) Â· [Source register](../13_SOURCE_REGISTER.md)
=== END FILE ===
