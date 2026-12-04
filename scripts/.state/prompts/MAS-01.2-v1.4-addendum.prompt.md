You are OpenAI Codex, acting as the Lead Software Architect and Technical Orchestrator for the Masarak education management platform.

# Context & Authority
- Implementation Plan: `docs/improvement/MAS-01.2-PLAN-v1.4.md`
- Test Plan: `docs/improvement/MAS-01.2-TEST-PLAN-v1.4.md`
- Independent Review: `docs/improvement/MAS-01.2-REVIEW-v1.4.md` (Verdict: [REJECTED])
- Historical Manifest: `scratch/pre_implementation_manifest.json` (27 entries)

# Purpose of this Task
Prepare a focused, versioned remediation addendum: `docs/improvement/MAS-01.2-PLAN-ADDENDUM-v1.4.md` and its corresponding Test Plan (`## TEST PLAN`) to achieve targeted closure of MAS-01.2 without open-ended repair loops or architectural rewrites.

# Mandatory Planning Requirements

1. **Unresolved Acceptance Criteria (A01–A47):**
   - Address all criteria identified as Fail or Partial in `MAS-01.2-REVIEW-v1.4.md` (specifically A09, A10, A11, A12, A13, A14, A15, A16, A17, A18, A19, A21, A22, A24, A25, A27, A28, A29, A31, A33, A42, A44, A46).
   - Do NOT reopen already verified decisions (such as single-context HTTP dispatcher, exact-origin policy, local 1008 WebSocket closure, 316-test inventory structure, 20 frozen baseline PNGs).

2. **Four Coherent Implementation Areas:**
   Group the targeted fixes across the approved 6-file allowlist into four areas:
   - **Area 1: Unified Audit & Context Lifecycle**
     - Enforce shared audit finalization across default test contexts, bootstrap contexts, manual contexts, and pre-warm contexts.
     - Eliminate broad string suppression (`401`, `500`, `Logout failed`, `Failed to start NotificationHub`). Replace with strict, scenario-bound expectation matching (exact URL pattern, expected status/method, exact count).
     - Add `requestfailed` and unmocked 4xx/5xx response collectors to record audit violations.
     - Ensure assertion failures attach structured diagnostics to `testInfo` even when console errors were clean.
     - Explicitly detach listeners during fixture teardown.
   - **Area 2: Strict Mock API Contracts**
     - Enforce strict validation on known-path `OPTIONS` requests (valid Origin, allowed methods `GET, POST, OPTIONS`, allowed headers `Authorization, Content-Type`, zero query, zero body).
     - Enforce Bearer token validation on `POST /api/notifications/hub/negotiate` BEFORE returning HTTP 200.
     - Enforce JSON body schema validation and reject extraneous properties/unexpected query strings on `POST /api/auth/login` and `POST /api/auth/logout`.
     - Enforce ISO-8601 date format (`^\d{4}-\d{2}-\d{2}$`) on `GET /api/teacher/sessions` and reject duplicated/invalid date queries.
     - Reject unexpected query parameters on all query-free endpoints (e.g. `/api/admin/dashboard`, `/api/student/dashboard`, etc.).
   - **Area 3: Authentication Publication, Observed Responses & History Assertions**
     - Delay `.auth/.../<role>.json` storage state publication until AFTER the bootstrap browser context is closed and its audit checks finalize with zero violations.
     - Replace synthetic synchronous status assignment with browser-observed response fulfillment tracking before asserting completion.
     - Prevent latch stranding: if a held-response scenario is replaced or cleaned up, cleanly release or abort the pending request.
     - Strengthen the existing 25 Browser History tests (`TC-E2E-AUTH-HISTORY-01..02`, `TC-E2E-GUARD-HISTORY-01..03`) WITHOUT adding new test scenarios or changing the 316 discovery count:
       - Instrument `popstate`, document identity, history state, and traversal URLs.
       - Assert that historical entries cannot bypass guards after logout or cross-role navigation.
       - Verify full DOM absence across ALL role root selectors (`app-admin`, `app-teacher`, `app-student`, `app-parent`) rather than permissive URL matching.
   - **Area 4: Visual Readiness & Runtime Adapter Correctness**
     - Remove prohibited `eval("require(...)")` and implement clean, typed Node runtime dynamic imports/require adapters.
     - Fix `waitForFunction` argument order in `auth.fixture.ts` line 133: pass `{ timeout: 5000 }` as the 3rd argument (Playwright options), not the 2nd argument (page function arg).
     - In `visual-baseline.spec.ts`: handle animation cancellation without broad error swallowing, add explicit font readiness timeout deadline, and verify geometry stability after double-RAF settling.

3. **Deterministic Function-Level Regression Probes (The 10 Codex Probes):**
   Formally specify deterministic, executable regression probes for the 10 failures reproduced in `MAS-01.2-REVIEW-v1.4.md`:
   - Probe 1: Known-path OPTIONS with invalid Origin/method/headers/query/body -> rejects with violation.
   - Probe 2: Negotiate with missing Bearer/invalid Origin/unexpected body -> rejects with 401/403.
   - Probe 3: Login with extra JSON property and query -> rejects with 400 Bad Request.
   - Probe 4: Logout with extra JSON property and query -> rejects with 400 Bad Request.
   - Probe 5: Teacher sessions with invalid/duplicated date or extra query -> rejects with 400.
   - Probe 6: Admin dashboard with forbidden query -> rejects with 400.
   - Probe 7: Unrelated HTTP 500 console error -> recorded as audit failure (not suppressed).
   - Probe 8: Unrelated error prefixed with NotificationHub text -> recorded as audit failure (not suppressed).
   - Probe 9: Failed test status with clean audit -> attaches diagnostics to testInfo.
   - Probe 10: Replace held-login scenario -> prior held request is cleanly resolved/aborted, not stranded.
   Provide the browser-level negative test controls required for network isolation and WebSocket closure.

4. **Preserved Boundaries & Invariants:**
   - Allowed file modifications: Exactly the six TypeScript files:
     1. `MasarkFront/MasarkFront-main/playwright.config.ts`
     2. `MasarkFront/MasarkFront-main/tests/e2e/helpers/mock-api.ts`
     3. `MasarkFront/MasarkFront-main/tests/e2e/fixtures/auth.fixture.ts`
     4. `MasarkFront/MasarkFront-main/tests/e2e/specs/auth.spec.ts`
     5. `MasarkFront/MasarkFront-main/tests/e2e/specs/role-access.spec.ts`
     6. `MasarkFront/MasarkFront-main/tests/e2e/specs/visual-baseline.spec.ts`
   - Zero changes to production code (`src/app/**`), package manifests, dependencies, or backend code.
   - All 20 baseline PNGs in `tests/e2e/snapshots/baseline/**` and `tests/e2e/.gitignore` remain 100% byte-for-byte immutable.

5. **Execution Evidence & Ledger Correction:**
   - Criterion A44 must NOT be marked PASS: the ledger recorded 3 Full Matrix attempts (tasks 5324, 5625, 5641) and 3 Repeatability attempts (tasks 5328, 5605, 5645). Document this truthfully.
   - Clarify that the 27-entry manifest proves preservation of the 20 PNGs and E2E `.gitignore`, while repository-wide preservation is certified by Git status/index diff.
   - Record the 2 consumed repair cycles in v1.4. Only 1 repair cycle remains from the approved 3-cycle repair budget.

6. **Mandatory Revised Verification Sequence:**
   Define the strict sequential verification order:
   1. Harness implementation across the 6 approved files.
   2. Execution of the 10 deterministic regression probes + browser negative controls.
   3. Targeted execution of the strengthened Browser History and Visual tests.
   4. Independent Codex Intermediate Review (`gpt-6-astra`, `high` reasoning, read-only) verifying that all contract and audit defects are resolved.
   5. Developer authorization checkpoint for final expensive gates.
   6. Single 316-test Full Matrix Gate (`--retries=0 --update-snapshots=none`).
   7. Single 948-execution Repeatability Gate (`--repeat-each=3 --retries=0 --update-snapshots=none`).
   8. Final independent Codex review and human completion report.
   Explicitly prohibit running the 316/948 gates before the intermediate review confirms defect resolution!

# Structure of the Output Document
Please generate a comprehensive, highly rigorous Markdown plan containing:
- Document header: `# MAS-01.2 — Remediation Addendum v1.4`
- Executive summary, authority, and approval boundary
- Section: `### Allowed Files:` listing the 6 files with exact paths
- Four Detailed Implementation Areas (code-level specifications, function signatures, validation logic)
- Section: `### Gate Commands:` listing exact CLI commands for compilation, probes, and gates
- Section: `## TEST PLAN` containing:
  - Exact test cases for the 10 deterministic regression probes
  - Negative browser controls for network isolation and WebSocket 1008
  - Strengthened history test assertions (popstate, DOM absence across 4 role roots, request exclusion)
  - Full Acceptance Criteria Checklist (A01–A47) with corrected evidence definitions
- Section: `## ANTIGRAVITY BRIEF` containing the complete, self-contained implementation brief for the Antigravity agent.
