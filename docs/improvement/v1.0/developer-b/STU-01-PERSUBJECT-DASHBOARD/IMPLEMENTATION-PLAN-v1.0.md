# STU-01 Implementation Plan v1.0

## ANTIGRAVITY BRIEF

Implement STU-01 as Eng. Ahmed Mehran on `feature/b/stu-01`, from the accepted EXM-01B handoff SHA. Verify accepted ENR-01R, ENR-02 closure and INT-GATE-01 fixture readiness. Record assessment method signatures in `student.service.ts`, then change only the dashboard method boundary. Use Developer A's entitlement review and C-014-STU, C-017-STU and C-020-STU grants.

1. Reuse subscription status and placement calls. Add a default-off placement context that suppresses global UI effects for the documented missing-enrollment `404` or `402 SUBSCRIPTION_REQUIRED`; preserve propagation, ENR-02's checkout `401` context and ordinary interceptor behavior. Awaiting or unavailable displays use Arabic status without leaking academic details. Retry and refresh load status and placement again.
2. Render the returned authorized courses with their teacher and Arabic names. Retain all PerSubject cards, current broad-plan preview, and subject-scoped performance. Use authoritative schedule data, eligible future/live states, earliest three and a currently live-only action. Retain current join and attendance paths.
3. Add correct directions, alert/status and busy indicators, keyboard-visible focus and narrow viewport card wrapping using existing styles. Extend `mock-api.ts` under C QA custody with isolated status fixtures, preserving strict network auditing. Run the five dashboard cases at all approved sizes and exercise existing role guards. INT-03 is the connected validation. Report native exits, exact IDs, artifact location and outstanding shared-shell issues via C-015.

### Allowed Files:

- `MasarkFront/MasarkFront-main/src/app/features/student/pages/dashboard/dashboard.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/pages/dashboard/dashboard.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/student/components/dashboard-cards/dashboard-cards.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/components/dashboard-cards/dashboard-cards.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/student/components/course-card/course-card.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/student/components/schedule-card/schedule-card.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/student/services/student.service.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/models/student-class.model.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/models/student-dashboard.model.ts`
- `MasarkFront/MasarkFront-main/src/app/core/interceptors/error.interceptor.ts`
- `MasarkFront/MasarkFront-main/tests/e2e/helpers/mock-api.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/services/student.service.spec.ts`
- `MasarkFront/MasarkFront-main/tests/e2e/specs/stu-01-persubject-dashboard.spec.ts`

Run from the candidate root. Require exit 0 and evidence for all five parameterized dashboard sizes in the selected project.

### Gate Commands:

- `git diff --check`
- `npm --prefix MasarkFront/MasarkFront-main run build`
- `npm --prefix MasarkFront/MasarkFront-main run test -- --watch=false`
- `cd /d MasarkFront\MasarkFront-main && npx --no-install playwright test --config=playwright.config.ts tests/e2e/specs/stu-01-persubject-dashboard.spec.ts tests/e2e/specs/role-access.spec.ts --project=chromium --list`
- `cd /d MasarkFront\MasarkFront-main && npx --no-install playwright test --config=playwright.config.ts tests/e2e/specs/stu-01-persubject-dashboard.spec.ts tests/e2e/specs/role-access.spec.ts --project=chromium --retries=0`
