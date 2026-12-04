# Task Execution Card · `<Task ID>`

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

[Workflow](../09_AI_AGENTS_WORKFLOW.md) · [Acceptance](../08_TESTING_AND_ACCEPTANCE_GATES.md)
