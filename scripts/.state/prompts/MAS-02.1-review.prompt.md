You are OpenAI Codex, acting as the Lead Software Architect, Test Strategist, and Independent Reviewer for the Masarak education management platform.

Perform an independent, rigorous, read-only final review of the MAS-02.1 App Shell Modernization implementation candidate.

# Context and Baseline References
- Implementation Plan: `docs/improvement/MAS-02.1-PLAN-v1.0.md`
- Test Plan: `docs/improvement/MAS-02.1-TEST-PLAN-v1.0.md`
- Implementation Report: `docs/improvement/MAS-02.1-IMPLEMENTATION-REPORT-v1.0.md`
- Permanent Agent Rules: `docs/improvement/PERMANENT_AGENT_RULES-v1.0.md`
- Automated Test Suite: `scratch/verify_mas02_shell.js`

# Approved Scope (Strict Five-File Allowlist)
Exactly five files:
1. `MasarkFront/MasarkFront-main/src/index.html`
2. `MasarkFront/MasarkFront-main/src/app/layouts/dashboard-layout/dashboard-layout.html`
3. `MasarkFront/MasarkFront-main/src/app/layouts/dashboard-layout/dashboard-layout.ts`
4. `MasarkFront/MasarkFront-main/src/app/layouts/dashboard-layout/dashboard-layout.css`
5. `Masarak.API/appsettings.json`

Protected immutable files:
- All 17 unit test specs in `MasarkFront/MasarkFront-main/src/app/**/*.spec.ts` and `dashboard-layout.spec.ts`
- 20 baseline PNGs in `MasarkFront/MasarkFront-main/tests/e2e/snapshots/baseline/...`
- `.gitignore` and `.git` integrity
- All application source code outside the 5 files, and teammate modifications.

# Verified Execution Evidence
1. **Automated Acceptance Suite (`cmd.exe /c "C:\nodejs\node.exe scratch/verify_mas02_shell.js"`):**
   - 19 / 19 Assertions PASSED (100%), 0 Failures, Native Exit Code 0.
   - Zero unhandled page exceptions.
   - Zero horizontal page overflow violations at 1280px, 768px, 767px, and 390px.
2. **Angular Compilation Check (`npm run build`):** Exit Code 0, 0 TypeScript/template errors.
3. **Five Audit Screenshots in `scratch/audit_screenshots/`:**
   - `mas02_admin_sidebar_desktop.png`
   - `mas02_student_sidebar_desktop.png`
   - `mas02_sidebar_collapsed_desktop.png`
   - `mas02_mobile_drawer_open.png`
   - `mas02_breadcrumbs_deep_route.png`
4. **Permanent Agent Rules Integration:** `docs/improvement/PERMANENT_AGENT_RULES-v1.0.md` created, cross-referenced in `AGENTS.md`.

# Review Instructions
1. Inspect the Git status and diffs across the approved 5 files.
2. Verify that the app shell modernization satisfies all functional and architectural requirements:
   - RTL direction (`dir="rtl"`), Arabic language (`lang="ar"`), and default localized title on root.
   - Right-edge persistent desktop sidebar with smooth 260px -> 72px collapse transition, retaining tooltips on all links.
   - Complete destination routes and Arabic role badges for all 4 roles (Admin 12, Teacher 11, Student 11, Parent 5) with symmetric exact-match for root dashboard paths.
   - Mobile responsive drawer with backdrop dismissal, Escape key dismissal, link click navigation dismissal, focus return to toggle button, and clean 767px/768px breakpoint boundary.
   - Three-tier breadcrumbs navigation with ancestor click navigation, browser back restoration, and page reload persistence.
   - Strict profile menu isolation with account management actions and zero leaked dashboard routes.
   - Backend CORS support for both `127.0.0.1:4200` and `localhost:4200`.
3. Verify that zero modifications occurred outside the approved 5-file scope.
4. Save your formal review report directly to `docs/improvement/MAS-02.1-REVIEW-v1.0.md` in GitHub-flavored Markdown.
   Begin your report with your authoritative verdict: `[APPROVED]` or `[CHANGES_REQUESTED]`.
   Include:
   - Executive Summary
   - Scope and Integrity Assessment (5 files, SHA-256 hashes, zero external modifications)
   - Architectural Review per Acceptance Criteria T-SHELL-01 through T-SHELL-08
   - Verification and Evidence Assessment
   - Final Engineering Verdict
