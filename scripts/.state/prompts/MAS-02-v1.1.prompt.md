# TASK: MAS-02 — Full UI/UX and Responsive Design Audit (v1.1 Deep Plan)

## STRICT ENGINEERING STANDARD REQUIRED:
Do NOT output high-level advice. Break this major workstream into concrete, independently approvable sub-tasks with exact component paths, responsive breakpoints, WCAG AA accessibility criteria, RTL mirroring rules, and a structured Playwright visual inspection strategy.

## VERIFIED REPOSITORY EVIDENCE:
1. Frontend Framework & Styling:
   - Angular 21 standalone components, Tailwind CSS.
   - `dir="rtl"` enforced on `<html>` and dynamically on component hosts.
2. Verified Component & Route Manifest (from `app.routes.ts`, `student.routes.ts`, `parent.routes.ts`):
   - **Public/Auth:** `LandingPageComponent` (`landing.html`), `Login` (`login.html`), `Signup` (`signup.html`), `ForgotPasswordComponent`, `ResetPasswordComponent`.
   - **Student:** `StudentDashboardPageComponent`, `StudentLessonsComponent`, `StudentContentPageComponent`, `StudentAssignmentsPageComponent`, `StudentExamsPageComponent`, `StudentExamResultPageComponent`.
   - **Teacher:** `TeacherComponent`, `TeacherCourses`, `TeacherStudents`, `TeacherExamsComponent`, `GradingDashboardComponent`, `LiveRoomComponent`, `ClassAnalyticsComponent`.
   - **Parent:** `ParentDashboardComponent`, `ChildrenListComponent`, `SmartReportComponent`, `ChildAlertsComponent`, `ParentAttendanceComponent`, `ParentSubscriptionsComponent`.
   - **Admin:** `AdminComponent`, `UserManagement`, `TeachersDirectoryComponent`, `AcademicManagementComponent`, `AdminContentComponent`, `AdminSubscriptionsComponent`, `PlatformAnalyticsComponent`.
   - **Shared Shell:** `DashboardLayoutComponent`, `ProfilePageComponent`, `Chat`.
3. Target Viewports & Breakpoints:
   - Desktop Wide: 1440x900 (Container bounds, wide tables)
   - Desktop Standard: 1280x800 (Primary layout)
   - Tablet: 768x1024 (Collapsible sidebar, stacked grids)
   - Mobile Modern: 390x844 (Full responsive re-flow, touch targets >= 44px)
   - Mobile Compact: 375x667 (Overflow protection, small screen truncation)

## REQUIRED STRUCTURE:

### PART 1: ## IMPLEMENTATION PLAN
- **System Analysis:** Design system tokens, color contrast, typography scale, spacing units, responsive layout mechanisms.
- **Modular Sub-Task Breakdown:**
  - `MAS-02.1`: Public & Authentication Flows UI/UX Audit.
  - `MAS-02.2`: Student Portal UI/UX & Responsive Audit.
  - `MAS-02.3`: Teacher Portal UI/UX & Responsive Audit.
  - `MAS-02.4`: Parent Portal UI/UX & Responsive Audit.
  - `MAS-02.5`: Admin Portal UI/UX & Responsive Audit.
  - `MAS-02.6`: Global Design System, WCAG 2.1 AA & RTL Mirroring Audit.
- **Allowed Files:** Strictly documentation and audit report files under `docs/improvement/` and audit scripts under `tests/e2e/audits/**`. Zero modifications to production styling or components.
- **Inspection Methodology:** Automated Playwright visual snapshots + Axe-core accessibility scans + Heuristic evaluation.
- **Gate Commands:**
  - `cmd /c "cd /d MasarkFront\MasarkFront-main && npm run build"`
  - `cmd /c "cd /d MasarkFront\MasarkFront-main && npx playwright test --project=chromium --reporter=line"`
- **Acceptance Criteria:** Deliverables inventory, verified screenshot manifests, zero unapproved CSS modifications.

### PART 2: ## TEST PLAN
- Structured table of UI/UX audit test cases:
  - Test ID (e.g. TC-UI-RTL-01, TC-UI-RESP-LANDING-01, TC-UI-CONTRAST-01, TC-UI-TOUCH-01, etc.)
  - Target Component & Route
  - Viewport & Device Profile
  - Inspection Scenario (RTL text alignment, horizontal scrolling check, font loading, interactive states)
  - Acceptance Rule & WCAG Criterion (e.g. 1.4.3 Contrast Minimum 4.5:1, 2.5.5 Target Size 44x44px, 1.4.10 Reflow at 320px)
  - Severity (Critical / Major / Minor)

### PART 3: ## ANTIGRAVITY BRIEF
- Complete, self-contained implementer instructions for Antigravity (agy).

### PART 4: ## QUALITY VERDICT
- State explicit architect quality verdict: `[PLAN_QUALITY_VERIFIED: MEETS_ENGINEERING_STANDARD]` or defects found.

