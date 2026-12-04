# Test Plan · `<Task ID>` · `<version>`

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
