### Context & Objective:
Task ID: MAS-01.2
Task Title: Multi-Role Playwright E2E Foundation
Module: MasarkFront/MasarkFront-main

Current State:
- Playwright 1.65.0 is declared in `MasarkFront/MasarkFront-main/package.json` and verified installed.
- Chromium browser binary is present.
- A smoke test script previously confirmed browser launching capability.
- No structured E2E directory or role fixtures currently exist in the repository.

Requirements:
1. Establish a structured, clean Playwright testing foundation under `MasarkFront/MasarkFront-main/tests/e2e/`.
2. Configure multi-viewport support:
   - Desktop RTL: 1280x800 and 1440x900
   - Mobile: 375x667 and 390x844
3. Define authentication fixtures for the 4 platform roles: Admin, Teacher, Student, Parent, utilizing session storage caching (`.auth/` states).
4. Implement baseline smoke test specifications verifying login screen render, navigation, and role landing pages without modifying backend data.
5. Strict scope boundaries: Only files within `MasarkFront/MasarkFront-main/tests/e2e/` and `playwright.config.ts`. Do not modify application source code.
6. Gate commands: `npx playwright test --project=chromium` or equivalent npm script must exit 0.
7. Provide a detailed '## TEST PLAN' covering desktop/mobile viewports, role authentication scenarios, and visual regression snapshot rules.
8. Provide an implementer brief under '## ANTIGRAVITY BRIEF'.

