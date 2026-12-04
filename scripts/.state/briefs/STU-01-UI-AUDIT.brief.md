# TASK BRIEF: STU-01 PER-SUBJECT STUDENT DASHBOARD — UI/UX & VISUAL DESIGN AUDIT (READ-ONLY)

**Scope Constraint**: STRICTLY READ-ONLY on all Angular/C# source files. Write evidence ONLY to `docs/improvement/STU-01-UIUX-AUDIT-v1.0.md` (or stdout report).

## Current Student Dashboard Files Identified
1. `MasarkFront/MasarkFront-main/src/app/features/student/pages/dashboard/dashboard.component.ts`
2. `MasarkFront/MasarkFront-main/src/app/features/student/pages/dashboard/dashboard.component.html`
3. `MasarkFront/MasarkFront-main/src/app/features/student/components/dashboard-cards/dashboard-cards.component.ts`
4. `MasarkFront/MasarkFront-main/src/app/features/student/components/dashboard-cards/dashboard-cards.component.html`
5. `MasarkFront/MasarkFront-main/src/app/features/student/components/course-card/course-card.component.ts`
6. `MasarkFront/MasarkFront-main/src/app/features/student/components/course-card/course-card.component.html`
7. `MasarkFront/MasarkFront-main/src/app/features/student/components/schedule-card/schedule-card.component.ts`
8. `MasarkFront/MasarkFront-main/src/app/features/student/components/schedule-card/schedule-card.component.html`
9. `MasarkFront/MasarkFront-main/src/app/features/student/services/student.service.ts`
10. `MasarkFront/MasarkFront-main/src/app/features/student/models/student-dashboard.model.ts`
11. `MasarkFront/MasarkFront-main/src/app/features/student/pages/courses/courses.component.ts`
12. `MasarkFront/MasarkFront-main/src/app/features/student/pages/courses/courses.component.html`
13. `MasarkFront/MasarkFront-main/src/app/features/student/pages/schedule/schedule.component.ts`

## Audit & Design Requirements for PerSubject Student Dashboard Slice
Evaluate existing components and specify minimal, reusable enhancements adhering to Masarak Design System (`Inter`/`Tajawal` fonts, `slate-*` & `blue-600` palette, `rounded-xl` cards, Arabic RTL, 4px/8px grid, viewports 1280px, 768px, 390px) WITHOUT redesigning the entire dashboard or app shell:
1. Actual purchased subjects display (using `course-card` and `courses` list) with explicit PerSubject vs FullCurriculum indicator if needed.
2. Assigned class section and teachers display.
3. Authorized upcoming sessions with Live join button (`schedule-card`).
4. Fix any `dir="ltr"` defects on Arabic empty-state cards (e.g., `dashboard.component.html:76,100`, `dashboard-cards.component.html:13,23`, `courses.component.html:96`).
5. Clear empty/pending placement states (e.g., `AdminReview` / `PaidReview` / unplaced student with no active class).
6. Loading skeletons and recoverable error states.
