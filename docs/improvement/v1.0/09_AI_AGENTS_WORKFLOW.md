# COLLAB-01 AI Agents Workflow v1.0

## Routing registry

Registry version `1.0.0`. Every skill named below resolves to `.agents/skills/<skill>/SKILL.md`. Tool permissions and gate identifiers come from the role record. The lane defaults and role-level overrides apply together.

| Lane | Engine | Default model | Default fallback | Lane filesystem mode | Network | Registered repairs |
|---|---|---|---|---|---|---|
| `codex-plan` | `codex` | `gpt-6.2-sol` | `gpt-6.2-astra` | `READ_ONLY` | `NONE` | — |
| `codex-review` | `codex` | `gpt-6.2-sol` | `gpt-6.2-astra` | `READ_ONLY` | `NONE` | — |
| `implementation` | `agy` | `gemini-3.8-flash-high` | `claude-sonnet-4-6` | `BOUNDED_WORKSPACE_WRITE` | `LOOPBACK_ONLY` | 3 |
| `qa` | `agy` | `gemini-3.8-flash-high` | `claude-sonnet-4-6` | `READ_ONLY_EVIDENCE` | `LOOPBACK_ONLY` | 3 |
| `ui-audit` | `agy` | `gemini-3.8-flash-high` | `claude-sonnet-4-6` | `READ_ONLY_EVIDENCE` | `LOOPBACK_ONLY` | 3 |

The two Codex lane modes are `Plan` and `Review`, respectively. All roles use their lane’s primary model. `visual-design-specialist` has an empty fallback list. `unit-test-engineer` carries a `BOUNDED_WORKSPACE_WRITE` role override. `performance-engineer` carries a `READ_ONLY_EVIDENCE` role override. The repair values above describe registry configuration. Section 4 of the permanent rules governs dispatch.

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
| Auxiliary | `database-specialist` | `masarak-database-specialist` | `implementation` | — |
| Auxiliary | `api-auth-tester` | `masarak-api-auth-tester` | `qa` | — |
| Auxiliary | `git-release-specialist` | `masarak-git-release-specialist` | `qa` | — |
| Utility | `agy-delegate` | `agy-delegate` | `implementation` | — |
| Utility | `delegate-setup` | `delegate-setup` | `implementation` | — |

[Registry](../../../../.delegate/role-routing.json) · [QA-02 routing record](../../QA-02-MODEL-AND-TOOL-ROUTING-v1.0.md)

## Sequential handoff

1. Gemini Chat in Antigravity coordinates. Codex produces the versioned plan and test plan and independently reviews the diff. Antigravity CLI implements approved scope. The external local runner adjudicates scope, exit codes and artifacts. The human owner approves decisions, authorizes changes and lands work.
2. Record task, lane, role, effective model, skill path and hash, base SHA, lease, explicit approvals, exact file operations and literal gate commands. Freeze the pre-dispatch inventory, including existing dirty and untracked inputs. A single writer holds the task. Reviewers remain read-only.
3. The implementation runner resolves the role, validates lane and model against the registry, checks approval and nonblank gates, and seals the execution contract. It injects the skill and brief into the relay. Verify the actual model in relay evidence. Run independent gates via `cmd.exe /c` and retain post-implementation and post-gate SHA-256 integrity results. Any scope violation stops delivery.
4. Require Codex `READY` on the exact reviewed candidate plus applicable peer and custodian approval. `CHANGES_REQUESTED` returns only to an authorized repair lane.

[Implementation runner](../../../../scripts/ai-workflow/run-implementation.ps1) · [Permanent rules](../../PERMANENT_AGENT_RULES-v1.0.md)

## Runner behavior and controls

- **Read-only on a dirty tree.** `run-readonly.ps1` requires a successful native invocation and `result.json` with `status=completed`, `readOnly=true` and `readOnlyViolation=false`. The specialist reports record a violation on the pre-existing ENR dirty tree despite unchanged before/after Git diff telemetry. The current relay’s `readOnlyVerdict` compares before/after fingerprints and can return `null` when coverage is unavailable. Treat a violation or missing proof as a failed runner gate. Compare pinned pre/post inventories and hashes, preserve the original state, and use an approved isolated clean baseline for a fresh runner verdict where appropriate. A committed-only run cannot certify dirty candidate content it never inspected.
- **Plan filenames.** `codex-orchestrate.ps1` replaces `-PLAN-` with `-TEST-PLAN-` in `OutputFile`. For example, `EXM-01-IMPLEMENTATION-PLAN-v1.0.md` yields `EXM-01-IMPLEMENTATION-TEST-PLAN-v1.0.md`. An output filename without `-PLAN-` uses the default `<TaskId>-TEST-PLAN-v1.0.md` under the plans directory. The brief is written under `scripts/ai-workflow/.state/briefs/`. Verify paths before approval.
- **Scope extraction.** The first matching file and gate headings feed `AllowedFiles` and `GateCommands` from inline-backtick text. The orchestrator does not populate `AllowedAdditions`. Classify exact modifications, additions and deletions in state using the approved workflow-state update before approval. Verify expected absence for additions and confirm no stale allowances. The implementation runner enforces them separately.
- **Multi-file response.** The orchestrator’s regex extracts test-plan text until the brief heading and captures the brief through end of response. It has no delimiter parser. For Batch 2, verify and extract the exact file blocks independently. For a subsequent approved dispatch use only the frozen standalone brief body and a verified execution contract.
- **Repair discrepancy.** `run-implementation.ps1` passes `-MaxRepairs 3`, with no public cap override, and the loop can automatically dispatch repair three. The permanent rules allow **two repairs after the initial attempt**. Before dispatch, the operator must verify an approved enforced cap of two, either in a separately approved runner correction or through an approved supervisor that makes attempt three unreachable. A prompt instruction and a promise to monitor are insufficient. If preflight cannot prove enforcement, hold dispatch and record the mismatch. Preserve the second failed repair’s evidence and return to the owner.

[Read-only runner](../../../../scripts/ai-workflow/run-readonly.ps1) · [Relay](../../../../.agents/skills/agy-delegate/scripts/relay.mjs) · [Orchestrator](../../../../scripts/ai-workflow/codex-orchestrate.ps1) · [Workflow state](../../../../scripts/ai-workflow/workflow-state.ps1) · [Permanent verification rules](../../PERMANENT_AGENT_RULES-v1.0.md#4-verification-and-testing-rigor)
