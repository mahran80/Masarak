# TASK: MAS-01.2 — Multi-Role Playwright E2E Foundation (v1.2 Deep Implementation & Test Plan)

## CONTEXT & OBJECTIVE
You are the Lead Software Architect and Test Strategist for the Masarak Education Platform.
The user has decided:
1. Shift focus back to product development and measurable progress.
2. Put RUNNER-01 v1.2 remediation ON HOLD. Preserve all plans, reports, and original Codex REJECTED verdict. Do not mark it complete.
3. Do not introduce restricted Windows tokens, NTFS ACL changes, new user accounts, or security infrastructure.
4. Use practical safeguards: exact file allowlists, Git diffs, SHA-256 comparisons, real test exit codes, and independent Codex final review.
5. Author focused, versioned Implementation and Test Plans (v1.2) for MAS-01.2 (Multi-Role Playwright E2E Foundation).

## VERIFIED REPOSITORY EVIDENCE:
1. **Existing E2E Setup:**
   - `MasarkFront/MasarkFront-main/playwright.config.ts` currently configures discovery at `./e2e`, single `chromium` project, no `webServer`, retries: 2 in CI.
   - `MasarkFront/MasarkFront-main/e2e/browser.smoke.spec.ts` passes (1 test, verifies browser launch with `about:blank`). Preserve this file unchanged.
   - Playwright version: `@playwright/test: ^1.65.0`.
2. **Verified Routes & Role Roots (`app.routes.ts`):**
   - Guest routes: `/` (Landing), `/auth/login`, `/auth/register`, `/auth/forgot-password`, `/auth/reset-password` (guarded by `guestGuard`).
   - Authenticated Shell: `/dashboard` (guarded by `authGuard`, renders `DashboardLayoutComponent`, no default child component).
   - Role roots:
     - Admin: `/dashboard/admin` -> selector `app-admin` (guarded by `adminGuard`)
     - Teacher: `/dashboard/teacher` -> selector `app-teacher` (guarded by `teacherGuard`)
     - Student: `/dashboard/student` -> selector `app-student-dashboard-page` (guarded by `studentGuard`)
     - Parent: `/dashboard/parent` -> selector `app-parent-dashboard` (guarded by `parentGuard`)
     - Profile: `/dashboard/profile` -> selector `app-profile-page`
3. **Verified Guard Behavior:**
   - `guestGuard`: Anonymous access allowed; authenticated access redirects to `/dashboard`.
   - `authGuard`: Authenticated access allowed; anonymous access redirects to `/auth/login`.
   - Role guards (`adminGuard`, `teacherGuard`, etc.): Matching role allowed; anonymous redirects to `/auth/login`; authenticated non-matching role redirects to `/dashboard` (where `DashboardLayoutComponent` renders with empty router outlet, no role root mounted). Do NOT expect HTTP 403 or redirect to own dashboard.
4. **Verified DOM Selectors:**
   - Login: `app-login`, inputs `#email`, `#password`, submit button `app-login button[type="submit"]`, alert `app-login [role="alert"]`, links to `/auth/register`, `/auth/forgot-password`.
   - Shell Header / User Menu: `app-dashboard-layout`, header button `button[aria-haspopup="true"]`, menu `nav[role="menu"]`, profile link `nav[role="menu"] a[href="/dashboard/profile"]`, logout button `nav[role="menu"] button[type="button"]`.
5. **Verified Auth Storage & API Contracts:**
   - LocalStorage keys: `masarak_access_token`, `masarak_refresh_token`, `masarak_user`.
   - API Origin: `https://localhost:49179` (from `src/environments/environment.development.ts`).
   - Mocked endpoints:
     - `POST /api/auth/login`: Returns unwrapped `AuthResponse` (`success`, `accessToken`, `refreshToken`, `user: { userId, fullName, email, role, ... }`, `error`).
     - `POST /api/auth/logout`: Returns `{ success: true, message: "Logged out" }`.
     - `GET /api/notifications`: `{ items: [] }`.
     - `GET /api/profile`: `UserProfileDto`.
     - `GET /api/admin/dashboard`: `{ totalStudents: 24, activeTeachers: 3, totalRevenue: 1200, recentActivities: [] }`.
     - `GET /api/teacher/dashboard/stats`, `/activities`, `/sessions`.
     - `GET /api/student/my-class`, `/courses`, `/schedule`, `/attendance`, `/assessment/performance`.
     - `GET /api/parent/linked-students`.
     - SignalR negotiation: deterministic rejection with marker `MAS-01.2 realtime disabled`.
     - External fonts: serve empty CSS for Google Fonts and Font Awesome to ensure deterministic offline rendering.
6. **Multi-Viewport Matrix (4 projects):**
   - `chromium`: Desktop 1280x800
   - `chromium-1440`: Desktop 1440x900
   - `chromium-mobile-375`: Mobile 375x667 (isMobile: true, hasTouch: true)
   - `chromium-mobile-390`: Mobile 390x844 (isMobile: true, hasTouch: true)
   - RTL direction: Assert computed `dir="rtl"` on DOM; do not artificially inject.
7. **Practical Safeguards:**
   - Strict file allowlist (only 7 authored files + 20 baseline PNGs).
   - Baseline SHA-256 integrity checks before execution.
   - Clean Git diff checks after execution.
   - Independent read-only Codex final review.
   - Zero modifications to production application code or existing unit tests.

## REQUIRED OUTPUT STRUCTURE:

Generate the complete, exhaustive `MAS-01.2-PLAN-v1.2.md` and `MAS-01.2-TEST-PLAN-v1.2.md`.
Include:
1. `## IMPLEMENTATION PLAN`
   - System Analysis & Root Cause (why E2E foundation is required, existing gaps)
   - Strict File Scope (`### Allowed Files:` listing the 7 authored files + 20 baseline PNG paths)
   - Detailed File-by-File Technical Specifications (`playwright.config.ts`, `tests/e2e/.gitignore`, `tests/e2e/fixtures/auth.fixture.ts`, `tests/e2e/helpers/mock-api.ts`, `tests/e2e/specs/auth.spec.ts`, `tests/e2e/specs/role-access.spec.ts`, `tests/e2e/specs/visual-baseline.spec.ts`)
   - Practical Safeguards Architecture (SHA-256 preflight, Git diff gating, process exit codes, Codex review)
   - Phased Execution Sequence
   - Gate Validation Commands (`### Gate Commands:`)
   - Acceptance Criteria
2. `## TEST PLAN`
   - Fixtures & Execution Conditions
   - Exhaustive Functional Test Matrix (Test IDs e.g. TC-E2E-AUTH-*, TC-E2E-ROLE-*, TC-E2E-GUARD-*, preconditions, steps, assertions, priority P0/P1)
   - Visual Test Matrix (TC-E2E-VISUAL-01 to 20 across the 4 viewports)
   - Discovery & Execution Totals (53 tests for chromium, 212 tests across 4 projects, 636 runs on 3-repeat gate)
   - Failure Recovery & Diagnostic Matrix
3. `## ANTIGRAVITY BRIEF`
   - Complete, self-contained implementer instructions for Antigravity (agy)
4. `## QUALITY VERDICT`
   - State explicit architect quality verdict: `[PLAN_QUALITY_VERIFIED: MEETS_ENGINEERING_STANDARD]`

Format using standard GitHub Flavored Markdown.
