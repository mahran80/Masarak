# Implementation Plan · `<Task ID>` · `<version>`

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

[Workflow](../09_AI_AGENTS_WORKFLOW.md) · [Acceptance](../08_TESTING_AND_ACCEPTANCE_GATES.md)
