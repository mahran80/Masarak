# TASK: MAS-01.1 — Angular Unit Test Compilation Repair (v1.1 Deep Plan)

## STRICT ENGINEERING STANDARD REQUIRED:
Do NOT output high-level advice like "investigate root causes". We have already run the actual diagnostic compilers and obtained the exact failure traces. You must author a concrete, file-level implementation plan and executable test plan.

## VERIFIED DIAGNOSTIC EVIDENCE:
Diagnostic command `npx tsc -p tsconfig.spec.json --noEmit` and `ng test --watch=false` produced these confirmed errors:
1. `src/app/core/guards/auth-guard-guard.spec.ts`: Imports `authGuardGuard`, actual export is `authGuard`.
2. `src/app/core/guards/guest-guard-guard.spec.ts`: Imports `guestGuardGuard`, actual export is `guestGuard`.
3. `src/app/core/guards/parent-guard-guard.spec.ts`: Imports `parentGuardGuard`, actual export is `parentGuard`.
4. `src/app/core/guards/student-guard-guard.spec.ts`: Imports `studentGuardGuard`, actual export is `studentGuard`.
5. `src/app/core/guards/teacher-guard-guard.spec.ts`: Imports `teacherGuardGuard`, actual export is `teacherGuard`.
6. `src/app/core/services/signalr.spec.ts`: Imports `ChatService`, actual export is `ChatSignalRService`.
7. `src/app/features/landing/landing.spec.ts`: Contains obsolete `MasarakComponent` stub with `templateUrl: './landing.html'`. Template requires `t()`, `media`, `isMobileMenuOpen()`. The actual production component is `LandingPageComponent` in `landing.ts`.
8. `src/app/app.spec.ts`: Stale assertion checking `h1` containing `Hello, LMS-Frontend`. Template `app.html` has no `h1`, only router-outlet and overlays.

## REQUIRED STRUCTURE:

### PART 1: ## IMPLEMENTATION PLAN
- **System Analysis:** Exact compiler mechanism (@angular/build:unit-test with Vitest), error inventory, root causes.
- **Allowed Files:** Exactly the 8 spec files identified above. Forbidden: zero production code files.
- **File-by-File Changes:** Exact target file, exact problem, required code change, before/after diff snippet, regressions.
- **Phased Execution Sequence:**
  - Phase 1: Guard spec import & invocation repair (5 files).
  - Phase 2: Service spec import repair (signalr.spec.ts).
  - Phase 3: Landing component spec replacement (landing.spec.ts testing LandingPageComponent).
  - Phase 4: App root spec assertion update (app.spec.ts).
  - Phase 5: Full suite execution & runtime triage.
- **Gate Commands:**
  - `cmd /c "cd /d MasarkFront\MasarkFront-main && npx tsc -p tsconfig.spec.json --noEmit"`
  - `cmd /c "cd /d MasarkFront\MasarkFront-main && npm test -- --watch=false"`
  - `cmd /c "cd /d MasarkFront\MasarkFront-main && npm run build"`
- **Acceptance Criteria:** Measurable criteria (tsc exit code 0, 34 spec files compiled, zero deleted tests).

### PART 2: ## TEST PLAN
- Structured table of test cases:
  - Test ID (e.g. TC-UNIT-AUTH-01, TC-UNIT-GUEST-01, TC-UNIT-PARENT-01, TC-UNIT-STUDENT-01, TC-UNIT-TEACHER-01, TC-UNIT-SIGNALR-01, TC-UNIT-LANDING-01, TC-UNIT-APP-01, etc.)
  - Target File & Symbol
  - Scenario & Test Data
  - Steps / Execution
  - Expected Result & Specific Assertions
  - Test Level (Unit)
  - Priority (P0 / P1)
- Positive, negative, boundary, and mock isolation scenarios for each guard and service.

### PART 3: ## ANTIGRAVITY BRIEF
- Complete, self-contained implementer instructions for Antigravity (agy).

### PART 4: ## QUALITY VERDICT
- State explicit architect quality verdict: `[PLAN_QUALITY_VERIFIED: MEETS_ENGINEERING_STANDARD]` or defects found.

