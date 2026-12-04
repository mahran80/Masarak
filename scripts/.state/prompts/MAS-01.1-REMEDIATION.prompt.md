You are the Lead Software Architect and Technical Orchestrator for the Masarak Education Platform.

Codex has previously rejected task MAS-01.1 because the mandatory full-suite unit test gate failed (`npm test -- --watch=false` exited 1). The 8 targeted spec files from MAS-01.1 passed 100% (36/36 tests), but 9 pre-existing out-of-scope CLI starter specs failed at runtime due to missing `ActivatedRoute` and `HttpClient` providers in their test beds. Additionally, Codex's technical review identified three minor fixture isolation improvements in `landing.spec.ts`.

Your task is to author the comprehensive, evidence-based engineering remediation plan:
`docs/improvement/MAS-01.1-REMEDIATION-PLAN-v1.0.md`
and its companion test plan:
`docs/improvement/MAS-01.1-REMEDIATION-TEST-PLAN-v1.0.md`.

### Repository & Diagnostic Context:
- Working directory: `D:\ITI\MVC\final project\Masarak\Masarak`
- Frontend package: `MasarkFront/MasarkFront-main`
- Diagnostics file: `docs/improvement/MAS-01.1-FAILURE-DIAGNOSTICS-v1.0.md`
- Scope reconciliation: `docs/improvement/MAS-01.1-SCOPE-RECONCILIATION-v1.0.md`
- Previous review: `docs/improvement/MAS-01.1-REVIEW-v1.0.md`
- Toolchain: Angular ^21.2.0, TypeScript ~5.9.2, Vitest ^4.0.8, JSDOM ^28.0.0.

### The 10 Allowed Target Files:
1. `MasarkFront/MasarkFront-main/src/app/layouts/dashboard-layout/dashboard-layout.spec.ts`
2. `MasarkFront/MasarkFront-main/src/app/features/subscription/components/checkout-cancel-component/checkout-cancel-component.spec.ts`
3. `MasarkFront/MasarkFront-main/src/app/features/admin/adminComponent/admin.spec.ts`
4. `MasarkFront/MasarkFront-main/src/app/features/auth/forgot-password-component/forgot-password-component.spec.ts`
5. `MasarkFront/MasarkFront-main/src/app/features/auth/login/login.spec.ts`
6. `MasarkFront/MasarkFront-main/src/app/features/auth/reset-password-component/reset-password-component.spec.ts`
7. `MasarkFront/MasarkFront-main/src/app/features/auth/signup/signup.spec.ts`
8. `MasarkFront/MasarkFront-main/src/app/features/teacher/teacherComponent/teacher.spec.ts`
9. `MasarkFront/MasarkFront-main/src/app/features/subscription/components/checkout-success-component/checkout-success-component.spec.ts`
10. `MasarkFront/MasarkFront-main/src/app/features/landing/landing.spec.ts`

### Requirements for the Remediation Plan:
1. **Concrete File-by-File Diffs:**
   For each of the 9 failing spec files, specify the exact code modifications. Each component spec must provide `provideRouter([])` and `provideHttpClient()` (or required mock dependencies) in `TestBed.configureTestingModule`, assert successful component instantiation, and verify basic template presence.
2. **Landing Spec Refinements:**
   In `landing.spec.ts`:
   - Replace the global Google Fonts link assumption with an assertion that checks only test-owned link elements.
   - In the reduced-motion autoplay test, advance fake timers by 6500ms and explicitly assert that `activeHeroImage()` and `activeSlide()` remain `0`.
   - In `afterEach`, eliminate the silent error suppression (`try { fixture.destroy(); } catch {}`) so teardown regressions fail visibly.
3. **Strict Scope Allowlist:**
   Explicitly restrict modifications to the 10 listed test files. Zero production files may be modified.
4. **Mandatory Acceptance Criteria:**
   - `npx tsc -p tsconfig.spec.json --noEmit` must exit 0.
   - `npm test -- --watch=false` must exit 0 across all 34 test files (100% pass rate, 62+ tests passed, 0 failed).
   - `npm run build` must exit 0.
   - `npx playwright test e2e/browser.smoke.spec.ts` must exit 0.
   - Zero tests skipped, disabled, deleted, or weakened.
5. **Self-Contained Brief for Antigravity:**
   Include a complete, self-contained implementation brief inside a ` ```text ` code block that the local runner can pass directly to Antigravity CLI upon user approval.
