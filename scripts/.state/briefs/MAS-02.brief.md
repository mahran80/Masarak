The following brief is intended to be supplied verbatim. The runner must also supply the developer’s explicit approved sub-task and stage. Missing approval permits read-only preparation only.  ```text TASK MAS-02 v1.1 — UI/UX and Responsive Design Audit.  Workspace: D:\ITI\MVC\final project\Masarak\Masarak  Execute only the developer-approved MAS-02 sub-task/stage stated in the runner invocation. If no explicit approval is present, inspect read-only, report READY_FOR_APPROVAL, and stop without writes or test execution that generates files.  This is an audit task. Produce audit scripts, evidence, and reports. Do not fix production components, styling, routes, configuration, or API behavior.  SEQUENTIAL OWNERSHIP Only one implementer may edit. Codex is the read-only reviewer. Do not launch another agent. Preserve all existing working-tree changes. Do not stage, commit, push, merge, rebase, switch branches, or discard files. Do not transmit repository contents to another AI service. Stop after the approved sub-task.  READ FIRST AGENTS.md docs/improvement/MAS-00-Discovery-v1.0.md docs/improvement/MASTER_PLAN-v1.0.md docs/improvement/MAS-02-PLAN-v1.1.md, if present  Historical references, read-only: REPORT_1_UX_HEURISTICS_LAWS.md REPORT_2_USER_JOURNEYS.md REPORT_3_ACCESSIBILITY_PRODUCTION.md  F = MasarkFront/MasarkFront-main A = F/src/app T = F/tests/e2e/audits D = docs/improvement  Read these exact harness/routing/design sources: F/package.json F/angular.json F/playwright.config.ts F/e2e/browser.smoke.spec.ts F/tailwind.config.js F/src/styles.css F/src/index.html A/app.routes.ts A/features/student/routes/student.routes.ts A/features/parent/routes/parent.routes.ts A/core/services/auth-state-service.ts A/core/services/auth-api-service.ts A/core/models/auth.models.ts  VERIFIED PREMISES Angular 21 standalone; Tailwind 3.4; Bootstrap 5.3. Root index.html currently has lang="en" and no root dir. Landing has an RTL host binding; dashboard has an RTL wrapper. Do not repair these facts before auditing. Root Playwright config discovers ./e2e only and has a Chromium project. Its existing smoke test visits about:blank. Axe is not installed in the project. tailwind.config.js has two module.exports assignments. Historical accessibility findings may be stale: the shell now has Escape handling and several ARIA attributes. Revalidate each finding.  APPROVAL UNITS MAS-02.6 foundation: Create harness, complete route registry, fixtures, evidence schema, validator, global shell/profile/chat tests, and global source inventory.  MAS-02.1: Public/auth routes, plans and checkout presentation, change password.  MAS-02.2: All student routes, emphasizing lessons, assignments, active exams, save feedback, submission and results.  MAS-02.3: All teacher routes, assessment creation/grading, analytics, and live-room states.  MAS-02.4: All parent routes, particularly child identity persistence across reports, attendance and alerts.  MAS-02.5: All admin routes, tables, dialogs, moderation, subscriptions and all academic tabs.  MAS-02.6 consolidation: Reconcile all reports, historical findings, evidence and MAS-04 recommendations.  COMPONENT INSPECTION MAP Paths below are relative to A and are read-only.  Public: features/landing/landing.ts features/auth/login/login.ts features/auth/signup/signup.ts features/auth/forgot-password-component/forgot-password-component.ts features/auth/reset-password-component/reset-password-component.ts  Student: features/student/pages/dashboard/dashboard.component.ts features/student/pages/student-lessons/student-lessons.component.ts features/student/pages/content/content.component.ts features/student/pages/assignments/assignments.component.ts features/student/pages/exams/exams.component.ts features/student/pages/exam-result/exam-result.component.ts  Teacher: features/teacher/teacherComponent/teacher.ts features/teacher/components/teacher-courses/teacher-courses.ts features/teacher/components/teacher-students/teacher-students.ts features/teacher/components/teacher-exams/teacher-exams.ts features/teacher/pages/assessment/grading-dashboard/grading-dashboard.component.ts features/shared/components/live-room/live-room.component.ts features/teacher/pages/class-analytics/class-analytics.component.ts  Parent: features/parent/pages/dashboard/parent-dashboard.component.ts features/parent/pages/children/children-list.component.ts features/parent/pages/smart-report/smart-report.component.ts features/parent/pages/child-alerts/child-alerts.component.ts features/parent/pages/attendance/parent-attendance.component.ts features/parent/pages/subscriptions/parent-subscriptions.component.ts  Admin: features/admin/adminComponent/admin.ts features/admin/components/user-management/user-management.ts features/academic/pages/admin/teachers-list/teachers-list.component.ts features/admin/components/academic-management/academic-management.ts features/admin/components/content-moderation/content.component.ts features/admin/components/subscriptions/subscriptions.component.ts features/admin/pages/platform-analytics/platform-analytics.component.ts  Shared: layouts/dashboard-layout/dashboard-layout.ts features/profile/pages/profile-page.component.ts features/signalR/Component/chat/chat.ts shared/components/button/button.component.ts  Read templateUrl/styleUrl companions and inline templates. Use the three route files to register every additional concrete page with its exact resolved source. Test redirects separately. Do not invent routes.  ALLOWED WRITABLE FILES D/MAS-02-PLAN-v1.1.md D/MAS-02.1-AUDIT-v1.1.md D/MAS-02.2-AUDIT-v1.1.md D/MAS-02.3-AUDIT-v1.1.md D/MAS-02.4-AUDIT-v1.1.md D/MAS-02.5-AUDIT-v1.1.md D/MAS-02.6-AUDIT-v1.1.md D/MAS-02-AUDIT-v1.1.md D/MAS-02-EVIDENCE-v1.1.json T/playwright.config.ts T/route-matrix.ts T/fixtures.ts T/evidence.ts T/public.audit.spec.ts T/student.audit.spec.ts T/teacher.audit.spec.ts T/parent.audit.spec.ts T/admin.audit.spec.ts T/global.audit.spec.ts T/verify-evidence.mjs  Apply the narrower approval-unit scope: Foundation may edit foundation/global files. Role slices may edit only their own report/spec, their matrix/fixture entries, necessary evidence helper code, and evidence JSON. Consolidation may edit global/aggregate report, global tests, validator, and evidence JSON. Do not modify another completed slice's report without explicit approval.  Runtime output only: F/test-results/mas02/ This directory is already covered by the existing test-results ignore rule. Keep screenshots, traces, raw scans and observed visual references there.  Never edit package.json, package-lock.json, root playwright.config.ts, angular.json, production files, existing discovery documents, or infrastructure. No package installation is authorized by this brief.  HARNESS Create an explicit audit Playwright config beneath T. Discover *.audit.spec.ts; define project chromium. Use one worker, zero retries, named MAS-02.x test groups. Start the existing Angular dev server with: npm run start -- --host 127.0.0.1 --port 4200 Resolve cwd to F; fail instead of reusing an unidentified server.  Build a deterministic route/scenario registry. Every concrete route requires the five primary viewport captures: 1440x900, 1280x800, 768x1024, 390x844, 375x667. Use DPR 1, recorded Chromium/OS, Arabic locale, Africa/Cairo timezone. Use touch contexts for mobile/tablet. Add 320x800 reflow and 844x390 orientation checks. Record effective direction; do not inject RTL to hide defects.  Probe actual relevant breakpoints: 639/640/641, 767/768/769, 1023/1024/1025, 1279/1280/1281, 1535/1536/1537. Landing also: 759/760/761 and 1079/1080/1081. Teacher dashboard: 899/900/901. Teacher performance analysis: 859/860/861. Only apply a boundary to pages using that mechanism.  FIXTURES AND NETWORK Use browser request interception and synthetic data conforming to existing DTOs. Initialize masarak_access_token, masarak_refresh_token and masarak_user before bootstrap. Synthetic auth is for UI inspection, not backend security validation. Reject unmatched API requests. No live fallback. Do not inspect .env or credential files.  Use synthetic IDs: parent 9001; children 1001/1002; grade 101; subject 201; class 301; session 4001; exam 5001; assignment 6001; student-exam/result 7001. Use existing DTO types, long Arabic text, mixed Latin/Arabic strings, empty/populated/paginated data and controlled network errors. Freeze screenshot time at 2026-11-12T10:00:00Z; advance deliberately for timers.  Realtime success fixtures must match existing SignalR behavior. A generic JSON response is insufficient. Never join real Agora channels, use real payment sessions, send real messages, or mutate a database. If successful realtime/Agora states cannot be reached safely within scope, record BLOCKED and do not claim full completion.  AXE Require MAS02_AXE_SOURCE pointing to an explicitly approved, pinned local axe-core distribution. Validate file existence; record version and SHA-256. Do not download or install it. Scan wcag2a, wcag2aa, wcag21a and wcag21aa. Preserve violations and incomplete results; no blanket rule exclusions.  ACCESSIBILITY Target WCAG 2.1 A/AA. Normal text contrast >=4.5:1; large text >=3:1. Required control/state/graphic contrast >=3:1. Reflow at 320 CSS px, with documented legitimate 2-D exceptions. Test 200% text resizing and WCAG text-spacing overrides. Test keyboard operation, focus visibility/order, names, labels, errors, status announcements, modal behavior and language identification. 44x44 CSS px is an additional project touch requirement: WCAG 2.1 SC 2.5.5 is AAA, not AA.  RTL Inspect logical alignment, directional navigation icons, overlay anchoring, table order, chart semantics and mixed-direction text. Do not mechanically mirror numbers, logos, photographs or media controls. Do not require a modal focus trap for a non-modal menu.  CAPTURE AND EVIDENCE Assert final URL and expected component before capture. Wait for fixtures, document fonts, images and page-specific readiness. Capture full page, initial viewport and relevant interactive states. Use reduced-motion references and inspect ordinary motion separately. Do not use networkidle as the only readiness rule.  Name artifacts: {subtask}__{role}__{routeKey}__{scenario}__{width}x{height}__rtl.png  Use observed reference screenshots under ignored runtime output. Comparison settings: threshold 0.2, maxDiffPixels 0. Investigate instability before changing tolerance. Do not update references to conceal an unexplained difference.  Evidence must include route, source component, role, fixture, scenario, viewport, touch, direction, browser, OS, DPR, fonts, image path/hash, Axe output, findings, execution and manual-review status. Merge slice evidence without losing completed records. Preserve a reviewable artifact bundle and hash.  FINDINGS Report Critical/Major/Minor with source path/line, route, fixture, viewport, reproduction, expected/actual measurement, criterion, screenshot/scan evidence, user impact, historical reference, proposed MAS-04 files and retest criteria. Revalidate historical findings; mark confirmed/resolved/contradicted/duplicate/ unverified. Audit gates may pass with documented product defects. Do not describe that as WCAG or product compliance.  GATES Run synchronously from repository root and preserve actual exit codes:  cmd /c "cd /d MasarkFront\MasarkFront-main && npm run build"  cmd /c "cd /d MasarkFront\MasarkFront-main && npx playwright test --project=chromium --reporter=line"  cmd /c "cd /d MasarkFront\MasarkFront-main && npx playwright test --config=tests/e2e/audits/playwright.config.ts --project=chromium --list"  cmd /c "cd /d MasarkFront\MasarkFront-main && npx playwright test --config=tests/e2e/audits/playwright.config.ts --project=chromium --reporter=line"  cmd /c "cd /d MasarkFront\MasarkFront-main && node tests/e2e/audits/verify-evidence.mjs --scope=all"  For a single approved slice, filter audit discovery/execution using its literal --grep=MAS-02.x value and use the matching validator --scope=MAS-02.x. Do not execute unapproved slices.  Initial reference capture may use --update-snapshots=missing after fixture validation; then rerun comparison without snapshot updates.  The validator must fail for missing expected tests/artifacts/scans, unreviewed incomplete results, blocked required coverage, missing manual review, untriaged findings, out-of-scope edits or overwritten pre-existing work.  RECOVERY Fix harness problems only within scope. For baseline build failures, missing tools, unsupported fixture states, unauthorized modifications or prerequisite failures: preserve evidence, report the blocker and stop dependent work. Never repair production code or silently broaden scope.  FINAL REPORT 1. Approved sub-task completed or blocked. 2. What was inspected and what changed. 3. Exact files touched. 4. Commands, exit codes, actual test counts and skips. 5. Screenshot/scan counts, artifact location and bundle hash. 6. Findings by severity, outstanding manual checks and coverage gaps. 7. Separate audit-completion and product-compliance verdicts. 8. Remaining risks and suggested next approved sub-task.  Do not claim a check passed unless it actually ran. Stop after reporting. ```  ## QUALITY VERDICT  **[PLAN_QUALITY_VERIFIED: MEETS_ENGINEERING_STANDARD]**  The plan defines bounded writes, verified component paths, complete route discovery, breakpoint probes, accessibility thresholds, RTL rules, deterministic fixtures, evidence validation, independent approval units, and executable gates.  **Execution prerequisites remain:** approval of the selected sub-task, writable execution access, approved local Axe provisioning, and validated realtime fixtures for successful live/chat coverage.  This turn performed read-only repository inspection. **Files modified: none. Build and browser gates: not run.** # MAS-02 â€” Full UI/UX and Responsive Design Audit
**Version:** 1.1  
**Status:** Architecture plan ready for review; implementation has not started.  
**Scope:** Browser inspection, audit automation, evidence, and reports. Production changes belong to separately approved MAS-04 tasks.

## IMPLEMENTATION PLAN

### 1. Repository evidence and corrections

Paths below are relative to the repository root:

```text
D:\ITI\MVC\final project\Masarak\Masarak
```

For compact path references:

```text
F = MasarkFront/MasarkFront-main
A = MasarkFront/MasarkFront-main/src/app
T = MasarkFront/MasarkFront-main/tests/e2e/audits
D = docs/improvement
```

These prefixes expand literally; they do not authorize directory-wide modifications.

| Evidence | Verified local state | Planning consequence |
|---|---|---|
| `D/MAS-00-Discovery-v1.0.md` | Existing architecture, inventory, and preliminary risks | Reuse discovery; verify only audit-relevant details |
| `D/MASTER_PLAN-v1.0.md`, MAS-02 section | Browser audit precedes MAS-04 fixes | Record defects and proposed fixes; do not implement fixes |
| `F/package.json` | Angular 21, Tailwind 3.4, Bootstrap 5.3, Vitest, Playwright | Inspect interaction between styling systems |
| `F/angular.json` | Global CSS loads before Bootstrap and Bootstrap Icons | Measure actual computed styles and cascade effects |
| `F/playwright.config.ts` | `testDir: './e2e'`; Chromium project; no managed web server | A separate audit config is required |
| `F/e2e/browser.smoke.spec.ts` | Opens `about:blank` | Existing Playwright success does not establish application coverage |
| `F/src/index.html` | `<html lang="en">`; no root `dir` | The supplied claim of enforced root RTL is incorrect |
| `A/layouts/dashboard-layout/dashboard-layout.html` | RTL wrapper, sticky header, profile-menu navigation | Audit the existing navigation; sidebar absence is a usability finding |
| `A/features/landing/landing.ts` | Arabic/RTL host binding | Verify inherited direction on other routes independently |
| `F/package.json` and installed modules | Playwright installed; Axe packages absent | Axe provisioning is an explicit prerequisite |
| Existing root UX reports | Some findings contradict current source | Revalidate findings; do not copy old verdicts |

The current shell already contains an Escape handler, an avatar accessible label, `aria-expanded`, and `role="menu"`. Those facts do **not** prove correct keyboard behavior, but invalidate repeating the older â€œmissing attributeâ€ findings without reinspection.

Primary repository references: [Discovery](</D:/ITI/MVC/final project/Masarak/Masarak/docs/improvement/MAS-00-Discovery-v1.0.md>), [Master Plan](</D:/ITI/MVC/final project/Masarak/Masarak/docs/improvement/MASTER_PLAN-v1.0.md>), [Playwright configuration](</D:/ITI/MVC/final project/Masarak/Masarak/MasarkFront/MasarkFront-main/playwright.config.ts>).

### 2. System analysis

| Area | Verified source | Concrete inspection |
|---|---|---|
| Semantic colors | `F/tailwind.config.js` | Inventory effective colors, including `primary: #002045`, surfaces, outlines, and foreground pairs |
| Configuration consistency | Same file contains two `module.exports` assignments | Record which configuration takes effect; defer consolidation |
| Global colors | `F/src/styles.css` | Compare blue/slate utilities with semantic colors and component-local variables |
| Shared button tokens | `A/shared/components/button/button.component.ts` | Resolve every referenced variable, including `--color-primary`, `--space-2`, `--radius-sm`, and `--fs-base`; record missing or overridden values |
| Typography | `F/src/styles.css`, `F/src/index.html` | Verify Inter/Tajawal loading, actual Arabic glyph rendering, heading hierarchy, and fallback behavior |
| Heading scale | `F/src/styles.css` | Measure `h1`â€“`h4` below/above `md`; check wrapping, clipping, and hierarchy |
| Spacing | Global `.card`, inputs, buttons, local templates | Inventory effective padding/gaps in CSS pixels; distinguish Tailwind utilities, Bootstrap rules, and custom variables |
| Containers | Dashboard template and landing CSS | Measure usable width, paragraph line length, table containment, and action placement |
| Links/focus | Global removal of text decoration; component focus utilities | Verify discoverability, visible focus, and non-color identification |
| Motion | Landing timers, reveal effects, reduced-motion CSS | Capture deterministic visual evidence and separately inspect ordinary animation behavior |

No new token system, typography scale, sidebar, or responsive layout is implemented in this task.

### 3. Responsive inspection contract

All dimensions are **CSS pixels**. Primary screenshots use Chromium, device scale factor `1`, Arabic locale, and a recorded browser version.

| Profile | Viewport | Required observations |
|---|---:|---|
| Wide desktop | 1440Ã—900 | Container bounds, wide tables, excessive line lengths, chart legends |
| Standard desktop | 1280Ã—800 | Primary navigation, forms, dialogs, dashboard grids |
| Tablet portrait | 768Ã—1024 | Grid transitions, menu reachability, table scrolling, stacked actions |
| Modern mobile | 390Ã—844 | Single-column reflow, touch operation, overlays, exam controls |
| Compact mobile | 375Ã—667 | Short-height dialogs, wrapping, truncation, bottom actions |
| Accessibility reflow | 320Ã—800 | Information/functionality retention and document overflow |
| Mobile landscape | 844Ã—390 | Orientation, overlay scrolling, short-height controls |

Tablet/mobile tests use touch-enabled Chromium contexts. These profiles establish responsive Chromium behavior; they do not establish Safari/iOS compatibility.

**Breakpoint boundaries:**

| Mechanism/source | Boundary probes |
|---|---|
| Tailwind default `sm` | 639 / 640 / 641 |
| Tailwind default `md` | 767 / 768 / 769 |
| Tailwind default `lg` | 1023 / 1024 / 1025 |
| Tailwind default `xl` | 1279 / 1280 / 1281 |
| Tailwind default `2xl` | 1535 / 1536 / 1537 |
| Landing `max-width: 760px`, tablet `min-width: 761px` | 759 / 760 / 761 |
| Landing `max-width: 1080px` | 1079 / 1080 / 1081 |
| Teacher dashboard `max-width: 900px` | 899 / 900 / 901 |
| Teacher performance analysis `max-width: 860px` | 859 / 860 / 861 |

Run boundary probes only on routes using the relevant mechanism. Record any additional active Bootstrap or component breakpoint found during targeted inspection before testing it.

At 768px, assess the current profile-menu navigation. Do not describe a collapsible sidebar as existing functionality.

### 4. Accessibility and RTL rules

The accessibility target is WCAG 2.1 Level A and AA. Automated results require manual interpretation; passing Axe alone does not establish conformance. [WCAG 2.1](https://www.w3.org/TR/WCAG21/), [Playwright accessibility testing](https://playwright.dev/docs/accessibility-testing).

| Rule | Measurable audit expectation |
|---|---|
| Text contrast | At least 4.5:1; large text at least 3:1. Large text means at least 24 CSS px regular or approximately 18.67 CSS px bold |
| Non-text contrast | Required control boundaries, states, and meaningful graphics meet 3:1 against adjacent colors |
| Reflow | At 320 CSS px, retain information and controls without document-level two-dimensional scrolling; document legitimate two-dimensional exceptions |
| Text resizing | At 200% text enlargement, retain readable content and operable controls |
| Text spacing | Test 1.5 line height, 2Ã— paragraph spacing, 0.12em letter spacing, and 0.16em word spacing without loss |
| Keyboard | Every action reachable and operable; logical order; visible focus; no unintended trap |
| Forms | Accessible names, instructions, associated errors, and understandable recovery |
| Dialogs | Initial focus, modal containment where appropriate, dismissal behavior, and focus restoration |
| Language | Arabic pages identify Arabic correctly; mixed-language content receives appropriate handling |
| Status | Loading, errors, success, and save results are perceivable by assistive technology |

Contrast and reflow thresholds follow the W3C explanations for [1.4.3](https://www.w3.org/WAI/WCAG21/Understanding/contrast-minimum.html), [1.4.11](https://www.w3.org/WAI/WCAG21/Understanding/non-text-contrast.html), and [1.4.10](https://www.w3.org/WAI/WCAG21/Understanding/reflow.html).

**Touch requirement:** interactive mobile targets must meet the projectâ€™s **44Ã—44 CSS px** requirement. WCAG 2.1 **2.5.5 is AAA**, not AA; report this as an additional project requirement and identify any justified exceptions. [W3C target-size guidance](https://www.w3.org/WAI/WCAG21/Understanding/target-size.html).

**RTL inspection rules:**

- Arabic content aligns to logical start; headings, labels, validation text, and navigation retain a coherent reading order.
- Directional navigation arrows follow Arabic navigation semantics.
- Logos, photographs, numbers, mathematical expressions, and standard media controls are not indiscriminately mirrored.
- Email addresses, URLs, codes, dates, and mixed Arabic/Latin text remain readable and copy correctly.
- Tables preserve header/cell associations and keyboard access when horizontally scrollable.
- Charts retain meaningful axis direction and legends; assess semantics rather than mechanically flipping them.
- Overlays remain within the viewport and appear beside their actual trigger.
- DOM reading order and keyboard order remain meaningful when flex/grid order changes.
- Inspect the actual document and component direction. Do not inject root RTL to conceal an existing direction defect.
- No general English/LTR product mode is assumed: the landing component is currently fixed to Arabic.

A non-modal navigation menu must not be incorrectly evaluated as requiring a modal focus trap. Evaluate its declared menu semantics and keyboard behavior against the [WAI menu-button pattern](https://www.w3.org/WAI/ARIA/apg/patterns/menu-button/).

### 5. Modular sub-task breakdown

Each sub-task requires separate approval and a separate implementer run. Recommended order:

```text
MAS-02.6 foundation â†’ MAS-02.1 â†’ MAS-02.2 â†’ MAS-02.3
â†’ MAS-02.4 â†’ MAS-02.5 â†’ MAS-02.6 consolidation
```

MAS-02.6 foundation and consolidation are separately approved stages of the same sub-task.

All component paths below are inspection targets, **not writable files**. Paths are relative to `A`. A component with inline markup has its `.ts` file as the template evidence.

#### MAS-02.1 â€” Public and authentication flows

| Component | Exact source | Route |
|---|---|---|
| LandingPageComponent | `features/landing/landing.ts`, `landing.html`, `landing.css` | `/` |
| Login | `features/auth/login/login.ts`, `login.html` | `/auth/login` |
| Signup | `features/auth/signup/signup.ts`, `signup.html` | `/auth/register` |
| ForgotPasswordComponent | `features/auth/forgot-password-component/forgot-password-component.ts`, corresponding `.html` | `/auth/forgot-password` |
| ResetPasswordComponent | `features/auth/reset-password-component/reset-password-component.ts`, corresponding `.html` | `/auth/reset-password?token=mas02-reset-token` |

**Work packages:**

1. Inspect landing navigation, hero, carousel, FAQ, CTA, footer, and image loading at every primary viewport.
2. Inspect registration modes, grade selection, validation, password mismatch, submission loading, success, and rejection.
3. Inspect login and recovery forms using synthetic responses; test missing/invalid reset tokens.
4. Verify `/auth/ForgotPassword` and `/auth/ResetPassword` redirects.
5. Include existing `/plans`, `/my-subscription`, `/checkout-success`, `/checkout-cancel`, and `/dashboard/change-password` routes in the route registry. Their component imports are defined in `app.routes.ts`; inspect their resolved sources without contacting Stripe.

**Deliverable:** `D/MAS-02.1-AUDIT-v1.1.md`, with findings linked to screenshots and source evidence.

#### MAS-02.2 â€” Student portal

| Component | Exact source | Route |
|---|---|---|
| StudentDashboardPageComponent | `features/student/pages/dashboard/dashboard.component.ts`, corresponding `.html` | `/dashboard/student` |
| StudentLessonsComponent | `features/student/pages/student-lessons/student-lessons.component.ts`, corresponding `.html` | `/dashboard/student/lessons` |
| StudentContentPageComponent | `features/student/pages/content/content.component.ts`, corresponding `.html` | `/dashboard/student/content` |
| StudentAssignmentsPageComponent | `features/student/pages/assignments/assignments.component.ts`, corresponding `.html` | `/dashboard/student/assignments` |
| StudentExamsPageComponent | `features/student/pages/exams/exams.component.ts`, corresponding `.html` | `/dashboard/student/exams` |
| StudentExamResultPageComponent | `features/student/pages/exam-result/exam-result.component.ts`, corresponding `.html` | `/dashboard/student/exams/result/7001` |

**Work packages:**

1. Dashboard â†’ lessons/content â†’ assignment â†’ submission journey.
2. Exams: list, start, active attempt, question navigation, answer changes, save feedback, submission, and result.
3. Inspect exam controls at 375Ã—667 and 320px; include long Arabic questions and mixed-direction mathematics.
4. Inspect loading, empty, HTTP 402, failed loading, and failed-save presentation.
5. Cover remaining real routes from `features/student/routes/student.routes.ts`: courses, grades, attendance, performance, schedule, profile, insights, and student live-room entry.
6. Verify `dashboard`, `library`, `subscription`, and `exams/:id` redirects separately.

**Deliverable:** `D/MAS-02.2-AUDIT-v1.1.md`. Exam answer-loss or unreachable submission receives Critical severity.

#### MAS-02.3 â€” Teacher portal

| Component | Exact source | Route |
|---|---|---|
| TeacherComponent | `features/teacher/teacherComponent/teacher.ts`, `teacher.html`, `teacher.css` | `/dashboard/teacher` |
| TeacherCourses | `features/teacher/components/teacher-courses/teacher-courses.ts`, corresponding `.html` | `/dashboard/teacher/courses` |
| TeacherStudents | `features/teacher/components/teacher-students/teacher-students.ts`, corresponding `.html` | `/dashboard/teacher/students` |
| TeacherExamsComponent | `features/teacher/components/teacher-exams/teacher-exams.ts`, corresponding `.html` | `/dashboard/teacher/exams` |
| GradingDashboardComponent | `features/teacher/pages/assessment/grading-dashboard/grading-dashboard.component.ts`, corresponding `.html` | `/dashboard/teacher/assessment/grading` |
| LiveRoomComponent | `features/shared/components/live-room/live-room.component.ts`, corresponding `.html` | `/dashboard/teacher/sessions/4001/live` |
| ClassAnalyticsComponent | `features/teacher/pages/class-analytics/class-analytics.component.ts` â€” inline template | `/dashboard/teacher/class-analytics/301/201` |

**Work packages:**

1. Dashboard â†’ course/student filters â†’ assessment creation â†’ submissions â†’ grading.
2. Inspect wide tables, pagination, modal forms, long names, filter wrapping, and action visibility.
3. Inspect analytics legends, non-color cues, chart summaries, and narrow-screen readability.
4. Inspect live-room loading, connection failure, permission failure, controls, and leave behavior.
5. Include all additional teacher routes in `app.routes.ts`: performance analytics, parent report, assignment/exam creators, assignment submissions, question bank, exam grader, lessons, sessions, attendance, and student insight.
6. Use 900px teacher-dashboard and 860px performance-analysis boundary probes.

**Deliverable:** `D/MAS-02.3-AUDIT-v1.1.md`.

#### MAS-02.4 â€” Parent portal

| Component | Exact source | Route |
|---|---|---|
| ParentDashboardComponent | `features/parent/pages/dashboard/parent-dashboard.component.ts` â€” inline | `/dashboard/parent` |
| ChildrenListComponent | `features/parent/pages/children/children-list.component.ts` â€” inline | `/dashboard/parent/children` |
| SmartReportComponent | `features/parent/pages/smart-report/smart-report.component.ts` â€” inline | `/dashboard/parent/reports/1001` and `/1001/2026-10` |
| ChildAlertsComponent | `features/parent/pages/child-alerts/child-alerts.component.ts` â€” inline | `/dashboard/parent/alerts/1001` |
| ParentAttendanceComponent | `features/parent/pages/attendance/parent-attendance.component.ts` â€” inline | `/dashboard/parent/attendance/1001` |
| ParentSubscriptionsComponent | `features/parent/pages/subscriptions/parent-subscriptions.component.ts`, corresponding `.html` | `/dashboard/parent/subscriptions` |

The second report route expands to `/dashboard/parent/reports/1001/2026-10`.

**Work packages:**

1. No children â†’ link/onboarding â†’ children list.
2. Select child A â†’ report â†’ attendance â†’ alerts; repeat with child B.
3. Verify that the displayed child identity matches route and returned fixture data.
4. Inspect long Arabic names, missing report data, month selection, subscription status, and retry behavior.
5. Include schedule, profile, link, onboarding/add-student, and child-profile routes from `features/parent/routes/parent.routes.ts`.
6. Record cross-child information confusion as Critical when it causes the wrong childâ€™s information or action to be presented.

**Deliverable:** `D/MAS-02.4-AUDIT-v1.1.md`.

#### MAS-02.5 â€” Admin portal

| Component | Exact source | Route |
|---|---|---|
| AdminComponent | `features/admin/adminComponent/admin.ts`, `admin.html`, `admin.css` | `/dashboard/admin` |
| UserManagement | `features/admin/components/user-management/user-management.ts`, corresponding `.html` | `/dashboard/admin/users` |
| TeachersDirectoryComponent | `features/academic/pages/admin/teachers-list/teachers-list.component.ts` â€” inline | `/dashboard/admin/teachers` |
| AcademicManagementComponent | `features/admin/components/academic-management/academic-management.ts`, corresponding `.html` | `/dashboard/admin/academic` |
| AdminContentComponent | `features/admin/components/content-moderation/content.component.ts`, corresponding `.html` and `.scss` | `/dashboard/admin/content-moderation` |
| AdminSubscriptionsComponent | `features/admin/components/subscriptions/subscriptions.component.ts`, corresponding `.html` and `.scss` | `/dashboard/admin/subscriptions` |
| PlatformAnalyticsComponent | `features/admin/pages/platform-analytics/platform-analytics.component.ts` â€” inline | `/dashboard/admin/platform-analytics` |

**Work packages:**

1. Users: filtering, pagination, edit dialogs, loading, empty results, and failed actions.
2. Academic management: all six verified tabsâ€”`grades`, `subjects`, `classes`, `roster`, `teachers`, `specializations`.
3. Inspect dependent selection behavior, modal validation, confirmation, cancellation, and short-height scrolling.
4. Inspect moderation and subscription status/actions using intercepted requests.
5. Include plans, schedule, performance, heatmap, and prompt-editor routes from `app.routes.ts`.
6. Ensure table scroll regions do not create document overflow or hide the only available action.

**Deliverable:** `D/MAS-02.5-AUDIT-v1.1.md`.

#### MAS-02.6 â€” Global design system, accessibility, and RTL

| Surface | Exact source | Coverage |
|---|---|---|
| DashboardLayoutComponent | `layouts/dashboard-layout/dashboard-layout.ts`, `.html`, `.css` | Every authenticated role |
| ProfilePageComponent | `features/profile/pages/profile-page.component.ts`, corresponding `.html` | `/dashboard/profile`, parent child-profile context |
| Chat | `features/signalR/Component/chat/chat.ts`, `chat.html`, `chat.css` | `/dashboard/chat`, all authorized role contexts |
| Shared button | `shared/components/button/button.component.ts` | Rendered variants, sizes, disabled and icon-only controls |
| Notifications | `shared/components/notification-bell/`, `notification-panel/` | Open/closed, empty/populated/error, keyboard behavior |
| Global feedback | `shared/components/toast-container/`, `loading-overlay/` | Success/error/loading presentation |
| Design foundations | `F/tailwind.config.js`, `F/src/styles.css`, `F/src/index.html` | Effective styles, fonts, language, direction |

**Foundation stage:**

- Create the bounded harness, route registry, fixture infrastructure, evidence schema, and validator.
- Enumerate all concrete routes from the three verified route files.
- Treat redirects as separate navigation checks, not duplicate page screenshots.
- Establish shell/profile/chat coverage and source-based token inventory.

**Consolidation stage:**

- Reconcile every role report.
- Deduplicate shared defects while retaining affected route/viewport references.
- Revalidate all identifiable findings from the three root UX reports.
- Produce the final severity register and proposed MAS-04 batches.

**Deliverables:** `D/MAS-02.6-AUDIT-v1.1.md` and `D/MAS-02-AUDIT-v1.1.md`.

### Allowed Files:

Only the following files may be created or modified after the corresponding approval.

**Documentation:**

```text
docs/improvement/MAS-02-PLAN-v1.1.md
docs/improvement/MAS-02.1-AUDIT-v1.1.md
docs/improvement/MAS-02.2-AUDIT-v1.1.md
docs/improvement/MAS-02.3-AUDIT-v1.1.md
docs/improvement/MAS-02.4-AUDIT-v1.1.md
docs/improvement/MAS-02.5-AUDIT-v1.1.md
docs/improvement/MAS-02.6-AUDIT-v1.1.md
docs/improvement/MAS-02-AUDIT-v1.1.md
docs/improvement/MAS-02-EVIDENCE-v1.1.json
```

**Audit scripts/configuration:**

```text
MasarkFront/MasarkFront-main/tests/e2e/audits/playwright.config.ts
MasarkFront/MasarkFront-main/tests/e2e/audits/route-matrix.ts
MasarkFront/MasarkFront-main/tests/e2e/audits/fixtures.ts
MasarkFront/MasarkFront-main/tests/e2e/audits/evidence.ts
MasarkFront/MasarkFront-main/tests/e2e/audits/public.audit.spec.ts
MasarkFront/MasarkFront-main/tests/e2e/audits/student.audit.spec.ts
MasarkFront/MasarkFront-main/tests/e2e/audits/teacher.audit.spec.ts
MasarkFront/MasarkFront-main/tests/e2e/audits/parent.audit.spec.ts
MasarkFront/MasarkFront-main/tests/e2e/audits/admin.audit.spec.ts
MasarkFront/MasarkFront-main/tests/e2e/audits/global.audit.spec.ts
MasarkFront/MasarkFront-main/tests/e2e/audits/verify-evidence.mjs
```

**Per-approval write limits:**

| Approval | Writable subset |
|---|---|
| MAS-02.6 foundation | Plan, `.6` report, evidence JSON, config, route matrix, fixtures, evidence helper, global spec, validator |
| MAS-02.1â€“.5 | Corresponding report/spec, relevant fixture and route-matrix entries, evidence helper when necessary, evidence JSON |
| MAS-02.6 consolidation | `.6` report, aggregate report, evidence JSON, global spec and validator if needed |

Shared helper changes must remain necessary for the approved slice and pass all previously completed slices.

**Generated artifacts:** screenshots, JSON scan outputs, traces, and logs go beneath the already ignored:

```text
MasarkFront/MasarkFront-main/test-results/mas02/
```

These are execution outputs, not additional source-file permissions. Do not commit them. Retain a reviewable artifact bundle and its hash with the audit report.

Production components, CSS/SCSS, route files, package manifests, lockfiles, root Playwright config, Angular config, existing reports, and infrastructure are outside the write scope.

### 6. Inspection methodology

#### Harness and discovery

The new audit config must:

- Discover only `*.audit.spec.ts` beneath its own directory.
- Define the `chromium` project explicitly.
- Start the existing Angular development server at `http://127.0.0.1:4200`.
- Resolve the frontend working directory from the config location.
- Use `npm run start -- --host 127.0.0.1 --port 4200`.
- Avoid silently reusing an unknown process on port 4200.
- Use one worker and zero retries for the initial evidence run.
- Write runtime outputs exclusively under `test-results/mas02/`.
- Name tests with `MAS-02.1` through `MAS-02.6` for slice selection.
- Fail on missing prerequisites, unmatched fixture requests, incomplete capture, and unexpected navigation.

A separate config is necessary because Playwrightâ€™s `testDir` controls discovery. [Playwright configuration](https://playwright.dev/docs/test-configuration).

#### Deterministic fixtures

Use browser-level request interception and synthetic data; no database seeding is required.

- Initialize role state before application bootstrap using the existing keys:
  - `masarak_access_token`
  - `masarak_refresh_token`
  - `masarak_user`
- Match `UserInfoDto` from `A/core/models/auth.models.ts`.
- Use synthetic tokens only with a network policy that prevents them reaching a real backend.
- Derive endpoint patterns and response shapes from the existing services/models.
- Stub success, empty, loading, HTTP 400/401/402/403/500, and recoverable retry scenarios where applicable.
- Reject unmatched API requests rather than returning a universal empty response.
- Maintain a separate browser context per role/scenario.
- Do not modify component state through Angular internals to manufacture success.

**Realtime boundary:** chat and notification fixtures must implement the protocol behavior required by the existing SignalR services, or explicitly report those states as blocked. Returning arbitrary HTTP JSON is not a valid SignalR success fixture.

**Agora boundary:** token/permission failures can be audited through intercepted HTTP. Successful joined-room coverage requires a demonstrably working browser-only SDK/network fixture. Do not use real channels or credentials. If such a fixture cannot be implemented within scope, report joined-room coverage as blocked; do not mark the live-room audit complete.

#### Screenshot strategy

For every concrete page:

1. Assert the final URL and expected component identity.
2. Wait for required fixture responses, fonts, images, and a page-specific readiness condition.
3. Capture:
   - Full-page image.
   - Initial viewport image.
   - Relevant open menu/dialog or interactive-state image.
4. Repeat stable capture on the same environment.
5. Collect overflow, target sizes, computed styles, and Axe results.
6. Review screenshots manually against the scenario checklist.

Use reduced motion for repeatable baseline captures. Test ordinary motion, carousel behavior, and motion controls separately. Do not rely on a global `networkidle` wait for realtime pages.

Use `toHaveScreenshot()` with explicit snapshot paths under the ignored artifact directory. Initial snapshots are **observed references**, not approval of existing defects. Subsequent comparison runs must not update them. [Playwright visual comparisons](https://playwright.dev/docs/test-snapshots).

Suggested naming:

```text
{subtask}__{role}__{routeKey}__{scenario}__{width}x{height}__rtl.png
```

Record:

```text
testId, subtask, routePattern, resolvedUrl, componentPath,
role, fixtureId, scenario, viewport, touch, direction,
browserVersion, OS, DPR, fontStatus,
screenshotPath, screenshotSHA256, axeResultPath,
findingIds, executionStatus, manualReviewStatus
```

Set screenshot comparison initially to `threshold: 0.2` and `maxDiffPixels: 0`. Investigate instability before proposing any tolerance change. Keep the browser, OS, fonts, and fixtures identical between comparison runs.

#### Axe and heuristic inspection

Axe is absent from the repository dependency set.

- Do not install packages or modify manifests under this plan.
- Require an explicitly approved, pinned, locally provisioned `axe-core` distribution.
- Supply its absolute file path through `MAS02_AXE_SOURCE`.
- Validate its existence; record `axe.version` and the file SHA-256.
- Inject that local source into the audit browser; do not download it during tests.
- Scan applicable WCAG 2.0/2.1 A/AA rules, including `wcag2a`, `wcag2aa`, `wcag21a`, and `wcag21aa`.
- Preserve violations and `incomplete` results for human review.
- No broad exclusions or disabled contrast rules.

Manual inspection covers task completion, feedback, terminology, error recovery, visual hierarchy, keyboard behavior, reading order, and assistive-technology announcements.

### Gate Commands:

Run from the repository root. Every applicable gate must finish with **exit code 0**.

**1. Production build:**

```powershell
cmd /c "cd /d MasarkFront\MasarkFront-main && npm run build"
```

**2. Existing Chromium suite:**

```powershell
cmd /c "cd /d MasarkFront\MasarkFront-main && npx playwright test --project=chromium --reporter=line"
```

This preserves the requested gate, but currently validates only browser launch.

**3. Audit discovery:**

```powershell
cmd /c "cd /d MasarkFront\MasarkFront-main && npx playwright test --config=tests/e2e/audits/playwright.config.ts --project=chromium --list"
```

The validator must compare discovered tests against the route/scenario registry.

**4. Full audit execution:**

```powershell
cmd /c "cd /d MasarkFront\MasarkFront-main && npx playwright test --config=tests/e2e/audits/playwright.config.ts --project=chromium --reporter=line"
```

**5. Evidence completeness and scope:**

```powershell
cmd /c "cd /d MasarkFront\MasarkFront-main && node tests/e2e/audits/verify-evidence.mjs --scope=all"
```

The validator must reject:

- Missing routes, scenarios, screenshots, hashes, or Axe outputs.
- Unreviewed Axe `incomplete` results.
- Blocked or silently skipped required coverage.
- Findings without severity, reproduction, evidence, and disposition.
- Missing manual-review attestations.
- Changes outside the approved source-file list, measured against the pre-run fingerprint.
- Changes to pre-existing unrelated work.

**Initial observed-reference capture**, after fixture validation:

```powershell
cmd /c "cd /d MasarkFront\MasarkFront-main && npx playwright test --config=tests/e2e/audits/playwright.config.ts --project=chromium --reporter=line --update-snapshots=missing"
```

Then run the normal comparison gate without snapshot updates.

For independently approved slices, append the corresponding literal filter:

```text
--grep=MAS-02.1
--grep=MAS-02.2
--grep=MAS-02.3
--grep=MAS-02.4
--grep=MAS-02.5
--grep=MAS-02.6
```

Run the evidence validator with the matching literal scope, such as `--scope=MAS-02.1`. Final completion requires the unfiltered gates.

### 7. Measurable acceptance criteria

| ID | Required result |
|---|---|
| AC-01 | All concrete routes in the three route manifests are registered with exact component paths, role, parameters, and scenarios |
| AC-02 | Every concrete route has successful-state evidence at all five primary viewports; unavailable states are explicitly blocked |
| AC-03 | Relevant loading, empty, error, validation, and interactive states have evidence at desktop and compact mobile minimum |
| AC-04 | Every route receives 320px overflow/reflow inspection; conditional exceptions are documented |
| AC-05 | Each primary capture has a verified file, matching SHA-256, valid route identity, and manual review |
| AC-06 | Axe results exist for every primary route/viewport and materially different interactive state |
| AC-07 | Every detected failure is triaged; no raw accessibility results remain unexplained |
| AC-08 | Every required breakpoint boundary has recorded observations |
| AC-09 | All six reports and the aggregate report reconcile with the evidence registry |
| AC-10 | Historical findings are marked confirmed, resolved, contradicted, duplicate, or unverified with current evidence |
| AC-11 | All applicable gates return 0; no required test is silently skipped or marked expected-fail |
| AC-12 | Zero production styling/component/configuration changes; unrelated working-tree contents are preserved |
| AC-13 | Findings identify MAS-04 candidates with exact proposed files, risk, and verification needs |
| AC-14 | No real account data, credentials, payment requests, or live classroom connections appear in artifacts |

**Audit completion and product compliance are separate verdicts.** Existing UI defects may remain because fixes are outside scope. Gate success means evidence collection and triage are complete; the reports must still state each failed product criterion.

## TEST PLAN

### 1. Fixtures

| Fixture | Required contents |
|---|---|
| `AUTH-ROLE` | Guest plus Student, Teacher, Parent, Admin synthetic identities conforming to `UserInfoDto` |
| `TEXT-RTL` | Arabic name of approximately 60 characters, multi-line Arabic content, Latin email, long URL, mixed digits, mathematics |
| `LIST-STATES` | Empty, one-item, multi-page, and long-content lists using real response shapes |
| `PARENT-CHILDREN` | Parent 9001; children 1001/1002 with distinct names, reports, attendance, and alerts |
| `ACADEMIC` | Grade 101, subject 201, class 301, relationships needed by the six academic tabs |
| `ASSESSMENT` | Assignment 6001; exam 5001; result/student-exam 7001; MCQ and essay content; saved/failed-save/submitted states |
| `LIVE` | Session 4001; loading and denied-token states; successful joined state only with validated local fixture |
| `CHAT` | Two rooms, long mixed-direction message, empty history, unread state, send failure, validated realtime behavior |
| `NETWORK` | Controlled delayed responses, 400/401/402/403/500, and retry success |
| `MEDIA` | Known image assets, broken-image state, font available/unavailable runs |
| `CLOCK` | Fixed audit timestamp and timezone; controlled exam/timer progression |

Use a fixed reference such as `2026-11-12T10:00:00Z`, with `Africa/Cairo` recorded. Freeze dynamic content for screenshots, then advance time deliberately for timer tests.

### 2. Structured test cases

â€œPrimary fiveâ€ means 1440Ã—900, 1280Ã—800, 768Ã—1024, 390Ã—844, and 375Ã—667. Component names map to the exact source paths in the implementation tables.

Severity below applies when the acceptance rule fails.

| Test ID | Target component and route | Viewport/device | Inspection scenario | Acceptance rule / criterion | Severity |
|---|---|---|---|---|---|
| TC-UI-RESP-LANDING-01 | LandingPageComponent `/` | Primary five | Hero, cards, navigation, CTA, footer | No lost content/actions or document overflow; 1.4.10 | Major |
| TC-UI-BP-LANDING-01 | LandingPageComponent `/` | 759/760/761; 1079/1080/1081 | Resize around local breakpoints | Correct visibility; no overlapping navigation or unreachable CTA | Major |
| TC-UI-AUTH-01 | Login `/auth/login` | Primary five | Empty, invalid, loading, rejection, success | Labeled fields; clear errors; perceivable feedback; 3.3.1, 3.3.2, 4.1.3 | Major |
| TC-UI-AUTH-02 | Signup `/auth/register` | Primary five | Modes, grade selection, mismatch | Mode/required fields clear; corrective instructions available; 3.3.1â€“3.3.3 | Major |
| TC-UI-AUTH-03 | Forgot/ResetPassword components | 1280Ã—800; 375Ã—667 | Success, missing/invalid token, failed request | Operable recovery; error associated with input; 3.3.1â€“3.3.3 | Major |
| TC-UI-STUDENT-01 | StudentDashboardPageComponent `/dashboard/student` | Primary five | Populated/empty/loading dashboards | Readable card hierarchy; meaningful order; 1.3.1, 1.3.2 | Major |
| TC-UI-STUDENT-02 | StudentLessons/Content pages | Primary five | Long titles, filters, resources | Content and actions remain accessible; 1.4.10, 2.4.4 | Major |
| TC-UI-STUDENT-03 | StudentAssignmentsPageComponent `/dashboard/student/assignments` | 1280Ã—800; 390Ã—844; 375Ã—667 | Submission states and failed upload | Clear status and recovery; no misleading success; 3.3.1, 4.1.3 | Major |
| TC-UI-EXAM-01 | StudentExamsPageComponent `/dashboard/student/exams` | Primary five + 320Ã—800 | Active question, question map, long answers | Questions and submission reachable; 1.4.10, 2.1.1 | Critical |
| TC-UI-EXAM-02 | Same | 1280Ã—800; 375Ã—667 | Save pending/failure, retry, submit | Accurate save/submit feedback; no concealed answer loss; 4.1.3 plus integrity requirement | Critical |
| TC-UI-EXAM-03 | StudentExamResultPageComponent `/dashboard/student/exams/result/7001` | Primary five | Long feedback and score display | Score meaning conveyed without color alone; 1.4.1, 1.3.1 | Major |
| TC-UI-TEACHER-01 | TeacherComponent, TeacherCourses, TeacherStudents | Primary five; 899/900/901 | Cards, filters, wide student table | Actions and information retained; 1.4.10 | Major |
| TC-UI-GRADING-01 | TeacherExamsComponent; GradingDashboardComponent | Primary five | List â†’ grading â†’ feedback | Selected assessment/student clear; keyboard operable grading; 2.1.1, 3.3.2 | Critical |
| TC-UI-LIVE-01 | LiveRoomComponent, teacher/student live routes | Primary five; 844Ã—390 | Loading, failure, controls, leave | Named controls; reachable exit; clear connection status; 2.1.1, 4.1.2, 4.1.3 | Major |
| TC-UI-ANALYTICS-01 | ClassAnalyticsComponent; PerformanceAnalysisComponent | Primary five; 859/860/861 | Legends, chart values, long labels | Information available beyond color/graphics alone; 1.1.1, 1.4.1 | Major |
| TC-UI-PARENT-01 | ParentDashboardComponent; ChildrenListComponent | Primary five | Empty state, children, select A/B | Child selection and next action understandable; 1.3.1 | Major |
| TC-UI-PARENT-02 | SmartReport/ChildAlerts/ParentAttendance | Primary five | Navigate with children 1001/1002 | Header, URL, and data identify the same child | Critical |
| TC-UI-PARENT-03 | ParentSubscriptionsComponent `/dashboard/parent/subscriptions` | Primary five | Active/expired/loading/error | Status and next action perceivable; 1.4.1, 4.1.3 | Major |
| TC-UI-ADMIN-01 | UserManagement; TeachersDirectoryComponent | Primary five | Search, pagination, long records, edit | Controls remain named and accessible; 1.4.10, 4.1.2 | Major |
| TC-UI-ADMIN-02 | AcademicManagementComponent `/dashboard/admin/academic` | Primary five + 320Ã—800 | All six tabs and dependencies | Every tab reachable; selection relationship clear; 1.3.1, 2.1.1 | Major |
| TC-UI-ADMIN-03 | Same | 1280Ã—800; 375Ã—667; 844Ã—390 | Create/edit/confirmation dialogs | Focus management, visible validation, cancel/recovery; 2.1.2, 2.4.3, 3.3.1 | Major |
| TC-UI-ADMIN-04 | AdminContent/AdminSubscriptions/PlatformAnalytics | Primary five | Moderation actions, status, charts | Clear action/status semantics and responsive controls | Major |
| TC-UI-SHELL-01 | DashboardLayoutComponent, all roles | Primary five | Open menu; keyboard; route selection | Correct expanded state, logical menu operation, focus restoration; 2.1.1, 2.4.3, 4.1.2 | Major |
| TC-UI-PROFILE-01 | ProfilePageComponent `/dashboard/profile` | Primary five | Long name, avatar failure, save error | Readable fields and accessible feedback; 3.3.1, 4.1.3 | Major |
| TC-UI-CHAT-01 | Chat `/dashboard/chat` | Primary five; 844Ã—390 | Rooms, long messages, composer, failed send | Readable mixed text; composer/send reachable; 1.4.10, 2.1.1 | Major |
| TC-UI-RTL-01 | Every registered route | Primary five | Effective direction and mixed content | Correct Arabic reading order and logical alignment; 1.3.2; project RTL rules | Major |
| TC-UI-LANG-01 | Document and route content | 1280Ã—800 | HTML language and foreign-language spans | Correct language identification; 3.1.1, 3.1.2 | Major |
| TC-UI-CONTRAST-01 | Text, links, placeholders, errors | Primary five | Default, hover, focus, selected | 4.5:1 normal; 3:1 large; 1.4.3 | Major |
| TC-UI-CONTRAST-02 | Controls, focus cues, charts | Desktop/mobile | Boundaries and meaningful states | Required visual information meets 3:1; 1.4.11 | Major |
| TC-UI-TOUCH-01 | All mobile interactive controls | Touch 390Ã—844; 375Ã—667 | Measure actual clickable rectangles | â‰¥44Ã—44 CSS px; project requirement; 2.5.5 AAA reference | Major |
| TC-UI-REFLOW-01 | Every route | 320Ã—800 | Overflow and clipping | No information/function loss; justified local exceptions; 1.4.10 | Major |
| TC-UI-TEXT-01 | Forms, cards, dialogs, tables | Desktop/mobile | 200% text; spacing overrides | No clipping or lost controls; 1.4.4, 1.4.12 | Major |
| TC-UI-FOCUS-01 | All interactive states | Desktop keyboard | Tab/Shift+Tab, Enter, Space, Escape | Visible, logical, operable focus; 2.1.1, 2.1.2, 2.4.3, 2.4.7 | Major |
| TC-UI-FONT-01 | Landing and all role shells | Primary five | Loaded and blocked font requests | Intended fonts verified; fallback remains readable; no missing glyphs | Major |
| TC-UI-MOTION-01 | Landing/carousels/loading states | Desktop/mobile | Normal and reduced motion | No unusable content; moving-content controls assessed against 2.2.2 | Major |
| TC-UI-ORIENTATION-01 | Forms, exams, chat, live room | 844Ã—390 | Portrait â†’ landscape | No unjustified orientation restriction; 1.3.4 | Major |
| TC-UI-AXE-01 | Every page and material open state | Primary five | Axe scan and incomplete review | Scan completes; all results triaged; applicable A/AA rules | Major |
| TC-UI-VISUAL-01 | All captured states | Same OS/browser/profile | Repeat capture | No unexplained difference from observed reference | Major |
| TC-UI-POLISH-01 | All routes | Primary five | Spacing, decorative alignment, truncation | Consistent hierarchy; no cosmetic collision | Minor |
| TC-UI-EVIDENCE-01 | Harness and reports | All | Missing artifact/route/hash simulation | Validator fails with actionable error | Critical |
| TC-UI-SCOPE-01 | Repository changes | N/A | Compare pre/post fingerprints | No unauthorized or overwritten files | Critical |

### 3. Execution and reporting rules

- Run automated capture before manual review.
- Use keyboard walkthroughs and an available screen reader for names, order, errors, and live-status announcements.
- Measure overflow with `scrollWidth`/`clientWidth`, then inspect offending elements and RTL bounding rectangles.
- Do not use `overflow-x: hidden` or injected CSS to make an audit assertion pass.
- Compare screenshot inventory against the complete route matrix; report actual counts.
- Record N/A scenarios with reasons; blocked scenarios remain incomplete.
- Preserve actual command output, exit codes, test counts, skips, browser version, and timestamps.

Each finding must contain:

```text
Finding ID
Sub-task and severity
Source file and line
Route, role, fixture, viewport, interaction
Expected behavior and measured actual behavior
WCAG criterion or project requirement
Screenshot / Axe / console evidence
Reproduction steps
User impact
Historical-report cross-reference
Proposed MAS-04 correction and affected files
Retest criteria
```

**Severity definition:**

- **Critical:** core task cannot be completed, answer/action integrity is compromised, wrong-child context is presented, or audit evidence/scope integrity fails.
- **Major:** accessibility or responsive defect materially impairs a workflow with a workaround.
- **Minor:** cosmetic inconsistency without meaningful loss of understanding or operation.

### 4. Failure recovery

| Failure | Required recovery |
|---|---|
| Build fails before audit changes | Preserve output and identify baseline failure; do not repair production code |
| Chromium/Axe unavailable | Mark prerequisite blocked; obtain approved local provisioning |
| Port 4200 occupied | Identify conflict; do not terminate an unknown process |
| Route redirects to login/wrong page | Correct fixture initialization; require URL/component assertion before capture |
| Unmatched API request | Inspect the actual service/model and add the exact fixture; never allow live fallback |
| Screenshot instability | Inspect fonts, timers, images, animation, and fixtures; do not auto-update references |
| Axe reports violations | Preserve raw output, manually confirm, and register findings; do not suppress rules |
| Axe reports incomplete checks | Perform manual inspection and record disposition |
| Realtime/Agora success cannot be simulated | Mark required state blocked; do not substitute an error screenshot |
| Unauthorized file change | Stop; report exact path and diff; preserve pre-existing work |
| Evidence is missing/corrupt | Recapture the affected scenario and rerun manifest validation |
| UI defect found | Document it and propose a MAS-04 task; leave production unchanged |

## ANTIGRAVITY BRIEF

The following brief is intended to be supplied verbatim. The runner must also supply the developerâ€™s explicit approved sub-task and stage. Missing approval permits read-only preparation only.

```text
TASK
MAS-02 v1.1 â€” UI/UX and Responsive Design Audit.

Workspace:
D:\ITI\MVC\final project\Masarak\Masarak

Execute only the developer-approved MAS-02 sub-task/stage stated in the runner
invocation. If no explicit approval is present, inspect read-only, report
READY_FOR_APPROVAL, and stop without writes or test execution that generates files.

This is an audit task. Produce audit scripts, evidence, and reports.
Do not fix production components, styling, routes, configuration, or API behavior.

SEQUENTIAL OWNERSHIP
Only one implementer may edit. Codex is the read-only reviewer.
Do not launch another agent.
Preserve all existing working-tree changes.
Do not stage, commit, push, merge, rebase, switch branches, or discard files.
Do not transmit repository contents to another AI service.
Stop after the approved sub-task.

READ FIRST
AGENTS.md
docs/improvement/MAS-00-Discovery-v1.0.md
docs/improvement/MASTER_PLAN-v1.0.md
docs/improvement/MAS-02-PLAN-v1.1.md, if present

Historical references, read-only:
REPORT_1_UX_HEURISTICS_LAWS.md
REPORT_2_USER_JOURNEYS.md
REPORT_3_ACCESSIBILITY_PRODUCTION.md

F = MasarkFront/MasarkFront-main
A = F/src/app
T = F/tests/e2e/audits
D = docs/improvement

Read these exact harness/routing/design sources:
F/package.json
F/angular.json
F/playwright.config.ts
F/e2e/browser.smoke.spec.ts
F/tailwind.config.js
F/src/styles.css
F/src/index.html
A/app.routes.ts
A/features/student/routes/student.routes.ts
A/features/parent/routes/parent.routes.ts
A/core/services/auth-state-service.ts
A/core/services/auth-api-service.ts
A/core/models/auth.models.ts

VERIFIED PREMISES
Angular 21 standalone; Tailwind 3.4; Bootstrap 5.3.
Root index.html currently has lang="en" and no root dir.
Landing has an RTL host binding; dashboard has an RTL wrapper.
Do not repair these facts before auditing.
Root Playwright config discovers ./e2e only and has a Chromium project.
Its existing smoke test visits about:blank.
Axe is not installed in the project.
tailwind.config.js has two module.exports assignments.
Historical accessibility findings may be stale: the shell now has Escape handling
and several ARIA attributes. Revalidate each finding.

APPROVAL UNITS
MAS-02.6 foundation:
Create harness, complete route registry, fixtures, evidence schema, validator,
global shell/profile/chat tests, and global source inventory.

MAS-02.1:
Public/auth routes, plans and checkout presentation, change password.

MAS-02.2:
All student routes, emphasizing lessons, assignments, active exams, save feedback,
submission and results.

MAS-02.3:
All teacher routes, assessment creation/grading, analytics, and live-room states.

MAS-02.4:
All parent routes, particularly child identity persistence across reports,
attendance and alerts.

MAS-02.5:
All admin routes, tables, dialogs, moderation, subscriptions and all academic tabs.

MAS-02.6 consolidation:
Reconcile all reports, historical findings, evidence and MAS-04 recommendations.

COMPONENT INSPECTION MAP
Paths below are relative to A and are read-only.

Public:
features/landing/landing.ts
features/auth/login/login.ts
features/auth/signup/signup.ts
features/auth/forgot-password-component/forgot-password-component.ts
features/auth/reset-password-component/reset-password-component.ts

Student:
features/student/pages/dashboard/dashboard.component.ts
features/student/pages/student-lessons/student-lessons.component.ts
features/student/pages/content/content.component.ts
features/student/pages/assignments/assignments.component.ts
features/student/pages/exams/exams.component.ts
features/student/pages/exam-result/exam-result.component.ts

Teacher:
features/teacher/teacherComponent/teacher.ts
features/teacher/components/teacher-courses/teacher-courses.ts
features/teacher/components/teacher-students/teacher-students.ts
features/teacher/components/teacher-exams/teacher-exams.ts
features/teacher/pages/assessment/grading-dashboard/grading-dashboard.component.ts
features/shared/components/live-room/live-room.component.ts
features/teacher/pages/class-analytics/class-analytics.component.ts

Parent:
features/parent/pages/dashboard/parent-dashboard.component.ts
features/parent/pages/children/children-list.component.ts
features/parent/pages/smart-report/smart-report.component.ts
features/parent/pages/child-alerts/child-alerts.component.ts
features/parent/pages/attendance/parent-attendance.component.ts
features/parent/pages/subscriptions/parent-subscriptions.component.ts

Admin:
features/admin/adminComponent/admin.ts
features/admin/components/user-management/user-management.ts
features/academic/pages/admin/teachers-list/teachers-list.component.ts
features/admin/components/academic-management/academic-management.ts
features/admin/components/content-moderation/content.component.ts
features/admin/components/subscriptions/subscriptions.component.ts
features/admin/pages/platform-analytics/platform-analytics.component.ts

Shared:
layouts/dashboard-layout/dashboard-layout.ts
features/profile/pages/profile-page.component.ts
features/signalR/Component/chat/chat.ts
shared/components/button/button.component.ts

Read templateUrl/styleUrl companions and inline templates.
Use the three route files to register every additional concrete page with its
exact resolved source. Test redirects separately. Do not invent routes.

ALLOWED WRITABLE FILES
D/MAS-02-PLAN-v1.1.md
D/MAS-02.1-AUDIT-v1.1.md
D/MAS-02.2-AUDIT-v1.1.md
D/MAS-02.3-AUDIT-v1.1.md
D/MAS-02.4-AUDIT-v1.1.md
D/MAS-02.5-AUDIT-v1.1.md
D/MAS-02.6-AUDIT-v1.1.md
D/MAS-02-AUDIT-v1.1.md
D/MAS-02-EVIDENCE-v1.1.json
T/playwright.config.ts
T/route-matrix.ts
T/fixtures.ts
T/evidence.ts
T/public.audit.spec.ts
T/student.audit.spec.ts
T/teacher.audit.spec.ts
T/parent.audit.spec.ts
T/admin.audit.spec.ts
T/global.audit.spec.ts
T/verify-evidence.mjs

Apply the narrower approval-unit scope:
Foundation may edit foundation/global files.
Role slices may edit only their own report/spec, their matrix/fixture entries,
necessary evidence helper code, and evidence JSON.
Consolidation may edit global/aggregate report, global tests, validator,
and evidence JSON.
Do not modify another completed slice's report without explicit approval.

Runtime output only:
F/test-results/mas02/
This directory is already covered by the existing test-results ignore rule.
Keep screenshots, traces, raw scans and observed visual references there.

Never edit package.json, package-lock.json, root playwright.config.ts,
angular.json, production files, existing discovery documents, or infrastructure.
No package installation is authorized by this brief.

HARNESS
Create an explicit audit Playwright config beneath T.
Discover *.audit.spec.ts; define project chromium.
Use one worker, zero retries, named MAS-02.x test groups.
Start the existing Angular dev server with:
npm run start -- --host 127.0.0.1 --port 4200
Resolve cwd to F; fail instead of reusing an unidentified server.

Build a deterministic route/scenario registry.
Every concrete route requires the five primary viewport captures:
1440x900, 1280x800, 768x1024, 390x844, 375x667.
Use DPR 1, recorded Chromium/OS, Arabic locale, Africa/Cairo timezone.
Use touch contexts for mobile/tablet.
Add 320x800 reflow and 844x390 orientation checks.
Record effective direction; do not inject RTL to hide defects.

Probe actual relevant breakpoints:
639/640/641, 767/768/769, 1023/1024/1025,
1279/1280/1281, 1535/1536/1537.
Landing also: 759/760/761 and 1079/1080/1081.
Teacher dashboard: 899/900/901.
Teacher performance analysis: 859/860/861.
Only apply a boundary to pages using that mechanism.

FIXTURES AND NETWORK
Use browser request interception and synthetic data conforming to existing DTOs.
Initialize masarak_access_token, masarak_refresh_token and masarak_user before
bootstrap. Synthetic auth is for UI inspection, not backend security validation.
Reject unmatched API requests. No live fallback.
Do not inspect .env or credential files.

Use synthetic IDs:
parent 9001; children 1001/1002; grade 101; subject 201; class 301;
session 4001; exam 5001; assignment 6001; student-exam/result 7001.
Use existing DTO types, long Arabic text, mixed Latin/Arabic strings,
empty/populated/paginated data and controlled network errors.
Freeze screenshot time at 2026-11-12T10:00:00Z; advance deliberately for timers.

Realtime success fixtures must match existing SignalR behavior.
A generic JSON response is insufficient.
Never join real Agora channels, use real payment sessions, send real messages,
or mutate a database.
If successful realtime/Agora states cannot be reached safely within scope,
record BLOCKED and do not claim full completion.

AXE
Require MAS02_AXE_SOURCE pointing to an explicitly approved, pinned local
axe-core distribution. Validate file existence; record version and SHA-256.
Do not download or install it.
Scan wcag2a, wcag2aa, wcag21a and wcag21aa.
Preserve violations and incomplete results; no blanket rule exclusions.

ACCESSIBILITY
Target WCAG 2.1 A/AA.
Normal text contrast >=4.5:1; large text >=3:1.
Required control/state/graphic contrast >=3:1.
Reflow at 320 CSS px, with documented legitimate 2-D exceptions.
Test 200% text resizing and WCAG text-spacing overrides.
Test keyboard operation, focus visibility/order, names, labels, errors,
status announcements, modal behavior and language identification.
44x44 CSS px is an additional project touch requirement:
WCAG 2.1 SC 2.5.5 is AAA, not AA.

RTL
Inspect logical alignment, directional navigation icons, overlay anchoring,
table order, chart semantics and mixed-direction text.
Do not mechanically mirror numbers, logos, photographs or media controls.
Do not require a modal focus trap for a non-modal menu.

CAPTURE AND EVIDENCE
Assert final URL and expected component before capture.
Wait for fixtures, document fonts, images and page-specific readiness.
Capture full page, initial viewport and relevant interactive states.
Use reduced-motion references and inspect ordinary motion separately.
Do not use networkidle as the only readiness rule.

Name artifacts:
{subtask}__{role}__{routeKey}__{scenario}__{width}x{height}__rtl.png

Use observed reference screenshots under ignored runtime output.
Comparison settings: threshold 0.2, maxDiffPixels 0.
Investigate instability before changing tolerance.
Do not update references to conceal an unexplained difference.

Evidence must include route, source component, role, fixture, scenario,
viewport, touch, direction, browser, OS, DPR, fonts, image path/hash,
Axe output, findings, execution and manual-review status.
Merge slice evidence without losing completed records.
Preserve a reviewable artifact bundle and hash.

FINDINGS
Report Critical/Major/Minor with source path/line, route, fixture, viewport,
reproduction, expected/actual measurement, criterion, screenshot/scan evidence,
user impact, historical reference, proposed MAS-04 files and retest criteria.
Revalidate historical findings; mark confirmed/resolved/contradicted/duplicate/
unverified.
Audit gates may pass with documented product defects.
Do not describe that as WCAG or product compliance.

GATES
Run synchronously from repository root and preserve actual exit codes:

cmd /c "cd /d MasarkFront\MasarkFront-main && npm run build"

cmd /c "cd /d MasarkFront\MasarkFront-main && npx playwright test --project=chromium --reporter=line"

cmd /c "cd /d MasarkFront\MasarkFront-main && npx playwright test --config=tests/e2e/audits/playwright.config.ts --project=chromium --list"

cmd /c "cd /d MasarkFront\MasarkFront-main && npx playwright test --config=tests/e2e/audits/playwright.config.ts --project=chromium --reporter=line"

cmd /c "cd /d MasarkFront\MasarkFront-main && node tests/e2e/audits/verify-evidence.mjs --scope=all"

For a single approved slice, filter audit discovery/execution using its literal
--grep=MAS-02.x value and use the matching validator --scope=MAS-02.x.
Do not execute unapproved slices.

Initial reference capture may use --update-snapshots=missing after fixture
validation; then rerun comparison without snapshot updates.

The validator must fail for missing expected tests/artifacts/scans,
unreviewed incomplete results, blocked required coverage, missing manual review,
untriaged findings, out-of-scope edits or overwritten pre-existing work.

RECOVERY
Fix harness problems only within scope.
For baseline build failures, missing tools, unsupported fixture states,
unauthorized modifications or prerequisite failures: preserve evidence,
report the blocker and stop dependent work.
Never repair production code or silently broaden scope.

FINAL REPORT
1. Approved sub-task completed or blocked.
2. What was inspected and what changed.
3. Exact files touched.
4. Commands, exit codes, actual test counts and skips.
5. Screenshot/scan counts, artifact location and bundle hash.
6. Findings by severity, outstanding manual checks and coverage gaps.
7. Separate audit-completion and product-compliance verdicts.
8. Remaining risks and suggested next approved sub-task.

Do not claim a check passed unless it actually ran.
Stop after reporting.
```

## QUALITY VERDICT

**[PLAN_QUALITY_VERIFIED: MEETS_ENGINEERING_STANDARD]**

The plan defines bounded writes, verified component paths, complete route discovery, breakpoint probes, accessibility thresholds, RTL rules, deterministic fixtures, evidence validation, independent approval units, and executable gates.

**Execution prerequisites remain:** approval of the selected sub-task, writable execution access, approved local Axe provisioning, and validated realtime fixtures for successful live/chat coverage.

This turn performed read-only repository inspection. **Files modified: none. Build and browser gates: not run.**
