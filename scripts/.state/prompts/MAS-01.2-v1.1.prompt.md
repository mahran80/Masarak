# TASK: MAS-01.2 — Multi-Role Playwright E2E Foundation (v1.1 Deep Plan)

## STRICT ENGINEERING STANDARD REQUIRED:
Do NOT output high-level advice like "investigate Playwright setup". We have verified that Playwright 1.65.0 is installed, chromium launches cleanly, and the smoke test at `e2e/browser.smoke.spec.ts` passes. You must author a concrete, file-level implementation plan and executable test plan.

## VERIFIED REPOSITORY EVIDENCE:
1. `MasarkFront/MasarkFront-main/playwright.config.ts`:
   - Configured with `testDir: './e2e'`, baseURL `http://127.0.0.1:4200`, single chromium project.
2. Verified Routes & Selectors from actual code (`app.routes.ts`):
   - Auth: `/auth/login`, `/auth/register`, `/auth/forgot-password`, `/auth/reset-password`.
   - Role roots: `/dashboard/admin`, `/dashboard/teacher`, `/dashboard/student`, `/dashboard/parent`.
   - Component root selectors: `app-admin`, `app-teacher`, `app-student-dashboard-page`, `app-parent-dashboard`.
   - Header/Navigation: `app-dashboard-layout` containing sidebar, user dropdown menu, logout button.
3. Multi-viewport requirements:
   - Desktop RTL: 1280x800 and 1440x900 (isMobile: false, dir: rtl)
   - Mobile: 375x667 (iPhone SE) and 390x844 (Modern mobile) (isMobile: true, hasTouch: true)
4. Playwright Diagnostic Execution:
   - Command: `cmd /c "cd /d MasarkFront\MasarkFront-main && npx playwright test"` passed in 1.2s (1 passed).

## REQUIRED STRUCTURE:

### PART 1: ## IMPLEMENTATION PLAN
- **System Analysis:** Existing config, folder structure, fixtures architecture, webServer integration.
- **Allowed Files:** Strictly within `MasarkFront/MasarkFront-main/playwright.config.ts` and `MasarkFront/MasarkFront-main/tests/e2e/**` (fixtures, helpers, specs). Zero application production code files.
- **File-by-File Changes:**
  - `playwright.config.ts`: multi-project/multi-viewport matrix, webServer startup command, artifact paths.
  - `tests/e2e/fixtures/auth.fixture.ts`: storageState generation and caching under `.auth/` for Admin, Teacher, Student, Parent.
  - `tests/e2e/helpers/mock-api.ts`: route handlers for backend API mocking (auth login response, user profiles, notifications).
  - `tests/e2e/specs/auth.spec.ts`: login, logout, navigation, validation specs.
  - `tests/e2e/specs/role-access.spec.ts`: role authorization boundaries, cross-role redirect verification.
  - `tests/e2e/specs/visual-baseline.spec.ts`: 20 viewport-specific screenshot assertions.
- **Phased Execution Sequence:** Step-by-step engineering sequence.
- **Gate Commands:**
  - `cmd /c "cd /d MasarkFront\MasarkFront-main && npx playwright test --project=chromium --list"`
  - `cmd /c "cd /d MasarkFront\MasarkFront-main && npx playwright test --project=chromium --reporter=line"`
- **Acceptance Criteria:** Exact pass criteria, zero flaky tests, 20 clean baseline snapshots.

### PART 2: ## TEST PLAN
- Structured table of test cases:
  - Test ID (e.g. TC-E2E-AUTH-LOGIN-01, TC-E2E-ROLE-ADMIN-01, TC-E2E-ROLE-TEACHER-01, TC-E2E-ROLE-STUDENT-01, TC-E2E-ROLE-PARENT-01, TC-E2E-GUARD-CROSS-01, TC-E2E-VISUAL-01 to 20)
  - Target URL & Viewport (1280x800, 1440x900, 375x667, 390x844)
  - Role & Auth Precondition
  - Interaction Steps
  - Expected Assertions (visible component selector, network status, heading text)
  - Priority (P0 / P1)

### PART 3: ## ANTIGRAVITY BRIEF
- Complete, self-contained implementer instructions for Antigravity (agy).

### PART 4: ## QUALITY VERDICT
- State explicit architect quality verdict: `[PLAN_QUALITY_VERIFIED: MEETS_ENGINEERING_STANDARD]` or defects found.

