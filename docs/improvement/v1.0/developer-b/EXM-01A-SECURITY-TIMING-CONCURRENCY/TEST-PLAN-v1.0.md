# EXM-01A Test Plan v1.0

## TEST PLAN

Use real SQL through `EXM_TEST_SQL_CONNECTION` and unique `MasarakExm01_<runId>` fixtures. Seed Math class 101 and independent Science class 102, different teachers, linked and unlinked parents, `S1` full, `S2` eligible selective, `S3` placement-only Math, `S4` purchase-only Math, `S5` foreign, `S6` expired and empty sets. `E-AUTO` opens `2027-10-04T08:00:00Z`, ends `08:30Z`, duration 20 minutes. Seed MCQ `B`, TrueFalse `True`, and FillInBlank `Cairo`, and an old revision-zero answer. Use real MVC/JWT, fixed UTC, independent SQL scopes and named barriers. The healthy publisher in A is a recording double.

| IDs | Assertions |
|---|---|
| `T_EXM_01`, `T_EXM_02` | Deny anonymous, wrong role, foreign teacher, inactive/expired/wrong-year, `S3`/`S4`, empty selective sets, wrong attempt owner and cross-exam question. Prove mixed invalid bank selection commits zero. |
| `T_EXM_03`, `T_EXM_04` | Start only within the half-open window; starts at 08:00/08:25 expire 08:20/08:30. Reject invalid definition and offset-free window; preserve equivalent offsets. Twenty starts converge on one row and one deadline. |
| `T_EXM_05`, `T_EXM_06` | Valid save and explicit clear each advance once; unknown option fails. Read canonical attempt after reload-style re-fetch and early close. Same ID/times, existing attempt active, new start denied. |
| `T_EXM_07`, `T_EXM_08` | Backend accepts canonical reconciliation for lost request or response, stale source revision conflicts even after content cycles back. A cases assert API/SQL effects. B owns queue and browser behavior. |
| `T_EXM_09` | Save/voluntary submit denied at equality. The already accepted attempt's deadline remains authoritative while finalization is pending. A's backend boundary is independent of B's connected timer and background-worker proof. |
| `T_EXM_10`, `T_EXM_11`, `T_EXM_12` | Safe idempotent submit, one durable receipt and state transition, no pre-release score/key or consumer-visible graded event. Force save-first and finalizer-first, including expiry at the domain/service boundary. Score only committed answers. |
| `T_EXM_SQL_01`–`03` | Verify fresh/upgrade parity, revision zero migration, first-start vs definition update, first concurrent save, lock held across deadline, stale clear replay and retry reconciliation. Use the recording publisher boundary for logical event count. |
| `T_EXM_A_CONTRACT_01` | Safe draft ownership, repeat publish/close, definition freeze, FileUpload create/bank/publish and multipart rejection with zero storage, PLAT protected legacy retrieval and assignment workflow. Test `1222` retryable `503` and a transient rollback/retry with the tracker rebuilt. |

Require all A cases in native results. Block on a missing imported legacy test disposition, migration drift or unexpected fixture target. Apply the two-repair rule and recreate SQL fixtures after failed mutations.
