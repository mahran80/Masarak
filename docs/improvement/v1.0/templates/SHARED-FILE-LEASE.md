# Shared-File Lease · `<lease ID>`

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

[Shared ownership and leases](../specialist-reports/system-design-architect.md) · [Runner integrity](../../../PERMANENT_AGENT_RULES-v1.0.md)
