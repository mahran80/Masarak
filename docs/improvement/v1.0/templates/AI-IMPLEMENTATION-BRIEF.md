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
