### Context & Objective:
Task ID: MAS-02
Task Title: Full UI/UX and Responsive Design Audit
Module: MasarkFront/MasarkFront-main & Design System

Current State:
- Masarak platform serves 4 user roles: Student, Teacher, Parent, Admin.
- UI built with Angular, Tailwind CSS, custom RTL layout support.
- Prior discovery documented in `docs/improvement/MAS-00-Discovery-v1.0.md` identified potential UI/UX regressions, inconsistent spacing, unhandled responsive breakpoints, and accessibility gaps.

Requirements:
1. Establish a comprehensive visual and heuristic audit plan across all 4 role portals.
2. Define exact inspection criteria:
   - Heuristic evaluation (Nielsen Norman heuristics)
   - RTL bidirectional layout consistency and mirror alignment
   - Responsive breakpoints (Desktop 1440px/1280px, Tablet 768px, Mobile 390px/375px)
   - Color contrast, typography hierarchy, and WCAG AA accessibility compliance
   - Interactive states: loading skeletons, empty states, form error validation, success toasts
3. Plan automated baseline screenshot capture using Playwright across critical user journeys:
   - Auth flows (Login, Register, Password Reset)
   - Student Dashboard & Exam interface
   - Teacher Session Management & Grading
   - Parent Monitoring & Subscription view
   - Admin User Management & Academic setup
4. Strict scope: Audit plan only. Do not modify frontend application components or styling.
5. Provide a detailed '## TEST PLAN' defining screenshot manifest format, visual comparison diff thresholds, and viewport matrix.
6. Provide an implementer brief under '## ANTIGRAVITY BRIEF' for generating the audit report and screenshot baseline.

