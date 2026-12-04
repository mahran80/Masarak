# PLAT-01 Test Plan v1.0

## TEST PLAN

Use `MASARAK_PLAT01_TEST_SQL` and fixture-owned `MasarakPlat01_<runId>` catalogs on an approved test server. Verify effective connection and catalog before startup and cleanup. Use real JWT/policies with synthetic roles, independent linked/foreign/revoked parents and teachers, controllable UTC business time, a temporary private local root and an isolated Azure provider fixture. Separate fixture containers from any production account and avoid raw secrets in evidence.

| ID | Assertions |
|---|---|
| `T_PLAT_BASE_01` | Verify sealed Publish base and six source hashes, reviewed merged hunks, preserved ENR checks in the three overlapping paths, existing test registrations and one imported suite. Record downstream ENR-R4 and `T_SEC_ROOM_10`-`12` evidence dependencies. |
| `T_AUTH_REG_01`, `T_AUTH_DEV_01` | Public canonical Student/Parent succeeds. Invalid or privileged role is safe `400` with zero writes or tokens. Dev routes absent outside Development; anonymous `401` and non-Admin `403` inside, with no denied writes. |
| `T_AUTH_RATE_01` | Run ordinary authorized requests below the approved auth budget, exhaust the policy under controlled fixture time and require stable safe `429`. Verify reset and separation of intended rate-limit partitions. |
| `T_ERR_SEC_01` | Inject controlled Stripe and report error markers. Preserve expected safe status, never return the marker/type/stack/provider metadata, and verify caller, original purchaser and current link checks on success and denial. Verify foreign analytics requests produce zero cache/provider access. |
| `T_UPL_SEC_01_LOCAL` | Verify private save, exact authorized bytes and attachment/no-store/nosniff. Exercise `SubmitAssignmentAsync` with an eligible student and exact assignment target, then with foreign, wrong-class, wrong-year and wrong-subject targets, as applicable. Verify denied submissions produce zero file or submission writes. Reject invalid size/type/signature, escapes, foreign teacher and wrong attempt/answer pair before unsafe writes/reads. Verify compensation and replacement ordering, private legacy retrieval and avatar access. |
| `T_UPL_SEC_01_AZURE` | Approved test container remains private. Assert authorized bytes, safe unavailable-storage response with no new reference, no public URL and zero foreign reads. |
| `T_UPL_CONTENT_01` | Private content document works for approved owner and entitled learner. Deny anonymous, wrong class/subject/year, expired and legacy static paths. Independently audit legacy copied objects and ACLs. |
| `T_SEC_JWT_01`-`05`, `T_SEC_ADM_01`-`06` | Retain original unit IDs and verify safe key validation and seeder behavior. |
| `T_PLAT_JWT_START_01`, `T_PLAT_JWT_START_02` | Separate hosted startup controls for rejected unsafe configuration and working synthetic JWT issuance/role policy under approved fixture configuration. |
| `T_PLAT_NG_01` | Authenticated fixture makes one notification fetch/hub start; audit/no-token makes zero. Restore local storage, verify HTTP and assert existing shell behavior. |
| `T_PLAT_UPL_UI_01` | Mandatory INT Stage-1 connected case on `connected.spec.ts` after PLAT-01 and ENR-01R wiring and before any upload/storage cutover promotion. Verify authorized assignment and exam downloads via authenticated Angular HTTP, exact fixture bytes and keyboard/Arabic feedback, and foreign denial. Run at all five required sizes. |
| `T_PLAT_SCAN_01` | Supplemental Node scan, pinned independent scans and outgoing ref/ignore checks pass after approved dispositions. Verify migration sources remain visible. |

The PLAT-01 backend/API/Angular-unit handoff requires `T_UPL_SEC_01_LOCAL`, `T_UPL_SEC_01_AZURE`, `T_UPL_CONTENT_01` and `T_PLAT_NG_01`. Passing handoff evidence unblocks ENR-01R coding on the isolated integration branch once its other prerequisites are met. Run the mandatory connected `T_PLAT_UPL_UI_01` as the INT Stage-1 milestone after PLAT-01 and ENR-01R wiring and before any upload/storage cutover promotion. Include its named evidence in the final INT-04 matrix. [INT plan](../../integration/INTEGRATION-TEST-PLAN.md)

Run the package commands. For the Stage-1 connected UI milestone, execute from `MasarkFront/MasarkFront-main` with the approved INT fixture host supervised:

```powershell
npx --no-install playwright test --config=tests/integration/playwright.config.ts --grep T_PLAT_UPL_UI_01 --list
npx --no-install playwright test --config=tests/integration/playwright.config.ts --grep T_PLAT_UPL_UI_01 --retries=0 --workers=1
```

Require native exits `0`, the expected IDs, and `1440x900`, `1280x800`, `768x1024`, `767x800`, `390x844` UI evidence with zero browser errors, unsuppressed axe and redacted `playwright-report/index.html`, traces and screenshots. Upon failure stop promotion, retain sanitized evidence, quarantine uncertain SQL/storage fixtures and re-run only after resolving target or implementation errors within the approved repair boundary.
