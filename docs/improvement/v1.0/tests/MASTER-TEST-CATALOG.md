# COLLAB-01 Master Test Catalog

Historical execution remains scoped to its recorded fixture. The package plans and current layer-specific execution keys below govern promotion. Numeric range notation is inclusive. Requirement traceability CSVs that cite a historical parent ID use that ID for trace only. Expand it to the exact required children below when building the run manifest.

| Existing evidence | Disposition |
|---|---|
| `Masarak.Tests.HybridEnrollment/HybridEnrollmentTests.cs`, `T_ENR_01`-`13` | Keep as legacy InMemory behavior, including `T_ENR_13` summary/regression according to its existing assertions. Require separate current SQL/HTTP/UI keys. |
| Same file, `T_ENR_SQL_01`-`10` and `T_ENR_SEC_01`-`03` | Retain and rerun at ENR-01R after fixture hardening. Classify by actual provider/security double. Preserve current-candidate migration/HTTP scope separately. |
| `Masarak.Tests/Domain/AutoGradingServiceTests.cs`, `Masarak.Tests/Integration/ExamLifecycleIntegrationTests.cs`, `Masarak.Tests/Integration/Phase3ApiIntegrationTests.cs` | Historical unit, InMemory or serialization evidence. Rerun applicable imported regressions. |
| JWT, Admin seeder and room suites in `Masarak.Tests` | Preserve `T_SEC_JWT_01`-`05`, `T_SEC_ADM_01`-`06`, and existing SEC room, hub and whiteboard IDs. Keep new hosted startup controls separately titled. |
| `Masarak.Tests.UnitTest1.Test1` | Placeholder. Exclude it from acceptance manifests and coverage claims. |

## Current acceptance matrix

| Primary owner | Required executed IDs | Target file |
|---|---|---|
| PLAT-01 | `T_PLAT_BASE_01`, `T_AUTH_REG_01`, `T_AUTH_DEV_01`, `T_AUTH_RATE_01`, `T_ERR_SEC_01`, `T_UPL_SEC_01_LOCAL`, `T_UPL_SEC_01_AZURE`, `T_UPL_CONTENT_01`, `T_PLAT_JWT_START_01`, `T_PLAT_JWT_START_02` | `Masarak.Tests/IntegrationTests/Security/PlatformBoundaryTests.cs` for executable backend tests. `T_PLAT_BASE_01` also records the static manifest checks. For `EXM-P0-1`, `T_UPL_SEC_01_LOCAL` owns assignment submission target authorization for `SubmitAssignmentAsync`, including denied requests with zero writes. |
| PLAT-01 | `T_PLAT_NG_01`, `T_PLAT_SCAN_01` | `MasarkFront/MasarkFront-main/src/app/layouts/dashboard-layout/dashboard-layout.spec.ts`; publication command and artifact ledger for scan. |
| INT-GATE-01, PLAT proof | `T_PLAT_UPL_UI_01` | `MasarkFront/MasarkFront-main/tests/integration/connected.spec.ts`. Mandatory INT Stage-1 named connected case after PLAT-01 and ENR-01R wiring and before upload/storage cutover promotion. The PLAT backend/API/Angular-unit handoff uses `T_UPL_SEC_01_LOCAL`, `T_UPL_SEC_01_AZURE`, `T_UPL_CONTENT_01` and `T_PLAT_NG_01` to unblock ENR-01R coding on the isolated integration branch. Run the named browser case again with the final INT-04 matrix. |
| ENR-01R | `T_ENR_01_SQL`, `T_ENR_01_HTTP`, `T_ENR_02_HTTP`, `T_ENR_03_SQL`, `T_ENR_04_SQL`, `T_ENR_05_SQL`, `T_ENR_05_HTTP`, `T_ENR_06_HTTP`, `T_ENR_07_SQL`, `T_ENR_08_HTTP`, `T_ENR_08_SQL`, `T_ENR_09_SQL`, `T_ENR_10_SQL`, `T_ENR_11_SQL`, `T_ENR_12_SQL`, `T_ENR_REM_01`-`03`, `T_ENR_REM_04_HTTP`, `T_ENR_REM_05`-`07`, `PERF-ACC-A1`, `PERF-ACC-A2`, `PERF-ACC-A3_SQL`, `PERF-ACC-A3_UNIT` | `Masarak.Tests.HybridEnrollment/HybridEnrollmentTests.cs`. Cases deliberately using both Real SQL and real HTTP record both under their complete executed key. |
| ENR-02 | `T_ENR_04_UI`, `T_ENR_05_UI`, `T_ENR_06_UI`, `T_ENR_11_UI`, `UI_ENR_PARENT`, `UI_ENR_SCHEDULE`, `UI_ENR_RETURN`, `UI_ENR_ADMIN`, `UI_ENR_RTL` | `MasarkFront/MasarkFront-main/tests/e2e/specs/enr-01.spec.ts`. Independently named subcases may live in a common scenario. |
| ENR-02 | `T_ENR_10_HTTP`, `T_ENR_REM_08_HTTP`, `T_ENR_REM_08_SQL`, `T_ENR_REM_09`, `T_ENR_CACHE_01_UNIT`, `T_ENR_CACHE_01_SQL`, `T_ENR_ROSTER_01`, `PERF-ACC-Q2`, `PERF-ACC-Q3` | `Masarak.Tests.HybridEnrollment/HybridEnrollmentTests.cs`. |
| ENR-02 | `T_SEC_ROOM_10`-`12` | `Masarak.Tests/IntegrationTests/Security/LiveSessionAuthorizationTests.cs`. PLAT references these as downstream acceptance. |
| ENR-02 | `UI_ENR_RETURN_UNIT` | `MasarkFront/MasarkFront-main/src/app/features/subscription/components/checkout-success-component/checkout-success-component.spec.ts`. |
| INT-GATE-01, ENR proof | `ENR_CONNECTED_01` | `MasarkFront/MasarkFront-main/tests/integration/connected.spec.ts`, linked to INT-02/05/06. |
| ENR-01R / ENR-02 provider owners | `ENR_STRIPE_TEST_01` / `ENR_AGORA_TEST_01` | `Masarak.Tests.HybridEnrollment/HybridEnrollmentTests.cs` for production Stripe adapter controls, `Masarak.Tests/IntegrationTests/Security/LiveSessionAuthorizationTests.cs` for server entitlement controls, and signed separate test-tenant evidence for actual Stripe settlement and Agora media. |
| EXM-01A | `T_EXM_01`-`12`, `T_EXM_A_CONTRACT_01` | `Masarak.Tests.ExamLifecycle/ExamLifecycleTests.cs`. A's `06`-`09` are backend assertions. `T_EXM_A_CONTRACT_01` owns the assignment workflow contract regression for `EXM-P0-1` and consumes the protected assignment contract proved by `T_UPL_SEC_01_LOCAL`. |
| EXM-01A | `T_EXM_SQL_01`-`03` | `Masarak.Tests.ExamLifecycle/ExamLifecycleSqlTests.cs`. |
| EXM-01B | `T_EXM_13`-`18`, `T_EXM_SQL_04`, `PERF-ACC-EXM-SWEEP` | `Masarak.Tests.ExamLifecycle/ExamLifecycleTests.cs` and `Masarak.Tests.ExamLifecycle/ExamLifecycleSqlTests.cs` for SQL/replay/sweep. |
| EXM-01B | `T_EXM_B_UI_01` subcases | `MasarkFront/MasarkFront-main/src/app/features/student/services/exam-attempt.store.spec.ts`. |
| EXM-01B | `E2E_EXM_01`-`04` | `MasarkFront/MasarkFront-main/tests/exam-lifecycle/exam-lifecycle.spec.ts` with `Masarak.Tests.ExamLifecycle/ExamLifecycleConnectedTests.cs` supervising the host. |
| EXM-GRD-ENTRY, Eng. Ahmed Mehran | `EXM-GRD-ENTRY-01` | `MasarkFront/MasarkFront-main/tests/integration/connected.spec.ts`. Connected Teacher Grading Dashboard selection proves the selected attempt ID in the URL, review request and rendered record. Separate production release hold evidence at all five viewports on the exact release SHA. |
| EXM-GRD-ENTRY, Eng. Ahmed Mehran | `EXM-GRD-ENTRY-02` | `MasarkFront/MasarkFront-main/tests/integration/connected.spec.ts`. Connected grading-list omission and review denial for a foreign teacher, plus wrong-target rejection with zero protected disclosure or grade writes. Separate production release hold evidence at all five viewports on the exact release SHA. |
| STU-01 | `T_STU_01`-`05`, `T_STU_UNIT_01` | `MasarkFront/MasarkFront-main/tests/e2e/specs/stu-01-persubject-dashboard.spec.ts` and `MasarkFront/MasarkFront-main/src/app/features/student/services/student.service.spec.ts`, respectively. |
| INT-GATE-01 | `INT-01`-`06` | `MasarkFront/MasarkFront-main/tests/integration/connected.spec.ts` with `Masarak.Tests.Integration/ConnectedIntegrationTests.cs` supervising the host. |

Use the [gate register](../08_TESTING_AND_ACCEPTANCE_GATES.md) for the five-size viewport, required axe tags, console/page-error zero counts, report paths, sanitization and native result threshold. Browser and provider IDs require their own evidence. Legacy fixtures, copy-forwarded reports and empty or skipped runs cannot satisfy an active execution key.
