# COLLAB-01 Task Tracker v1.0

The ownership and branch assignments below are proposed. Approve the exact scope, candidate and lease before dispatch. The [CSV tracker](task-tracker.csv) carries the exact package paths. All acceptance results are `NOT_RUN`.

| Task | Priority | Owner | Target branch | Status and prerequisites |
|---|---|---|---|---|
| `PLAT-01` | P0 | Plan C implementer | `integration/c/plat-01` | `BLOCKED` pending Plan C appointment, signed scope and sealed reconciliation inputs. |
| `ENR-01R` | P0 | Developer A | `feature/a/enr-01r` | `BLOCKED` pending full PLAT-01 handoff, ENR schema acceptance on the reconciled base and bounded approval. |
| `ENR-02` | P1 | Developer A | `feature/a/enr-02` | `BLOCKED` pending ENR-01R handoff and INT-GATE-01 fixture readiness. Owns ENR-R4 and hands off the accepted entitlement query and room barriers. |
| `EXM-01A` | P0 | Eng. Ahmed Mehran | `feature/b/exm-01a` | `BLOCKED` pending ENR-02 handoff, accepted ENR migration head, INT-GATE-01 fixture readiness and applicable founder rulings. |
| `EXM-01B` | P1 | Eng. Ahmed Mehran | `feature/b/exm-01b` | `BLOCKED` pending EXM-01A and INT-GATE-01 fixture readiness. Hands off `student.service.ts` with the assessment method and protected download contracts. Production grading is held by `EXM-GRD-ENTRY`. |
| `EXM-GRD-ENTRY` | P1 | Eng. Ahmed Mehran | Pending | `BLOCKED` pending accepted EXM-01B handoff and separate scope approval. The Teacher Grading Dashboard must pass the selected attempt’s `studentExamId` to `ExamGrader` in place of `examId`. The release hold is `OPEN` until the connected grading-list-to-attempt gate passes on the production candidate and the required approvals are recorded. |
| `STU-01` | P1 | Eng. Ahmed Mehran | `feature/b/stu-01` | `BLOCKED` pending the EXM-01B handoff for `student.service.ts`, accepted ENR-01R and INT-GATE-01 fixture readiness. ENR-02 precedes STU-01 through the EXM chain and releases the interceptor and mock harness. |
| `INT-GATE-01` | P0 | Plan C custodian | `integration/c/int-gate-01` | `PLANNED`. Ratify the fixture interface first. Run combined acceptance after PLAT-01 and ENR-01R for available slices, then run the complete matrix on the final integrated SHA. |
| `BRAND-01-LOCK` | P1 | Both founders | `integration/c/brand-01-lock` | `BLOCKED` pending joint direction and logo selection. Blocks P14 and brand rollout. |
| `DISC-CONTENT-LESSONS-01` | P2 | Eng. Ahmed Mehran | Pending | `PLANNED` after PLAT-01. Discover wider lesson ownership and visibility beyond the private storage cutover. |
| `DISC-ANALYTICS-SUB-01` | P2 | Plan C with Ahmed and Developer A | Pending | `PLANNED` after PLAT-01 and EXM-01A. Review released-grade and provider boundaries. |

## Handoffs

1. Appoint Plan C and its database custodian. Approve the reconciliation input and the [integration fixture contract](integration/INTEGRATION-TEST-PLAN.md).
2. Serialize all feature writes in this order: `PLAT-01 → ENR-01R → ENR-02 → EXM-01A → EXM-01B → STU-01`. An overlay-only checkpoint supplies provenance. The full PLAT-01 handoff opens Plan A work.
3. Seal each handoff with its candidate SHA, effective migration head, snapshot hash where relevant, gate artifacts, known blockers and closed lease IDs. For EXM-01B record the exact assessment and dashboard method boundaries in `student.service.ts`; Developer A reviews downstream entitlement compatibility.
4. Run final connected acceptance with all six slices integrated. Treat fixture readiness and final integrated acceptance as separate INT-GATE-01 milestones. The [architecture report](specialist-reports/system-design-architect.md) supplies rationale, the [gate register](08_TESTING_AND_ACCEPTANCE_GATES.md) defines promotion, and the [decision register](12_DECISIONS_AND_RELEASE_BLOCKERS.md) records unresolved product approvals.
5. After the accepted EXM-01B handoff, schedule `EXM-GRD-ENTRY` with separately approved paths and leases. Serialize any overlap with the remaining feature work. Require the connected grading-list-to-attempt case on the release candidate before promoting grading. [Release hold and closure criteria](12_DECISIONS_AND_RELEASE_BLOCKERS.md#grading-production-release-hold)
