# ROUTER-02: Hybrid Engine & Quota Balancing POC Plan v1.0

**Status:** `PROPOSED / READ-ONLY PREPARATION (NOT ACTIVATED)`  
**Verified Local CLIs:** `codex-cli 0.171.0` (`codex.cmd --version`) · `agy 1.5.23` (`agy --version`)

---

## 1. Current Routing Architecture (Verified on Disk)

- **`.delegate/config.json`** (`delegate-fleet.v1`): Routes `implementation`, `ui-audit`, and `qa` lanes to `agy`.
- **`.delegate/role-routing.json`**:
  - `codex-plan` (`codex`, `gpt-6.2-sol`, `READ_ONLY`): `technical-architect-planner`, `system-design-architect`.
  - `codex-review` (`codex`, `gpt-6.2-sol`, `READ_ONLY`): `code-reviewer`.
  - `implementation` (`agy`, `gemini-3.8-flash-high`, `BOUNDED_WORKSPACE_WRITE`, `MaxRepairs: 3`): `backend-developer`, `frontend-developer`, `performance-engineer` (`READ_ONLY_EVIDENCE` override).
  - `qa` (`agy`, `gemini-3.8-flash-high`, `READ_ONLY_EVIDENCE`): `unit-test-engineer` (`BOUNDED_WORKSPACE_WRITE` override), `qa-e2e-engineer`, `security-engineer`.
  - `ui-audit` (`agy`, `gemini-3.8-flash-high`, `READ_ONLY_EVIDENCE`): `ui-ux-auditor`, `visual-design-specialist`.
- **Orchestration Scripts (`scripts/ai-workflow/`):** `codex-orchestrate.ps1` (Plan/Review via Codex), `run-implementation.ps1` (bounded implementation + gate loop, currently `-MaxRepairs 3`), `run-readonly.ps1`, `workflow-state.ps1`.

---

## 2. Long-Term Target Workload Distribution (~65% Codex / ~35% Antigravity)

| Engine | Proposed Specialists | Default Reasoning / Model Policy |
|---|---|---|
| **Codex (~65%)** | `technical-architect-planner`, `system-design-architect`, `code-reviewer`, `backend-developer`, `unit-test-engineer`, `security-engineer`, `performance-engineer` | **Medium** reasoning default; **High** reserved for complex architecture/concurrency |
| **Antigravity (~35%)** | `frontend-developer`, `qa-e2e-engineer` (with Local Runner), `ui-ux-auditor`, `visual-design-specialist` | **Hydrogen Low** for routine Gemini coordination; specialist model per lane |

---

## 3. Minimal POC Scope: Migrate ONLY `backend-developer` to Codex

- **Scope:** Bounded single-specialist POC moving **only** `backend-developer` implementation execution to Codex (`codex-cli 0.171.0`), leaving all other 10 specialists unchanged.
- **Mandatory Guardrails Preserved:**
  1. Original `.agents/skills/masarak-backend-engineer/SKILL.md` injected with SHA-256 skill-loading evidence.
  2. Explicit human plan approval (`PENDING_APPROVAL` -> `APPROVED`) via `workflow-state.ps1`.
  3. Strict `AllowedFiles` allowlist & exclusive execution lock (preventing simultaneous edits by Codex and Antigravity).
  4. Native exit codes + independent runner verification (`run-implementation.ps1` / `cmd.exe` gates).
  5. Bounded repair cap (aligned with `PERMANENT_AGENT_RULES-v1.0.md` max 2 repairs / max 3 total cycles).
  6. Independent Codex `code-reviewer` session on the resulting diff.
- **Quota Exhaustion & Checkpoint Behavior:** If Codex or Antigravity hits quota mid-task, preserve `workflow-state.json` checkpoint + pre/post SHA-256 manifests, release the exclusive lock, and halt for explicit owner resume/switch—never auto-dispatch a second engine concurrently.

---

## 4. Proposed Implementation & Test Plan Scope (For Subsequent Owner Approval)

- **Files to Modify (When Approved):** `.delegate/role-routing.json` (POC override for `backend-developer` only) + `scripts/ai-workflow/run-implementation.ps1` (Codex execution adapter + repair-cap alignment).
- **POC Verification Gates (PLANNED / NOT EXECUTED):**
  1. Dry-run state & lock test (verify exclusive lock blocks concurrent `agy` + `codex` writes).
  2. One bounded `backend-developer` task on an isolated test branch with `AllowedFiles` enforcement, native `dotnet build`/`dotnet test` exit `0`, and independent `code-reviewer` `READY` verdict.
