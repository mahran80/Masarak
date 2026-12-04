### Context & Objective:
Task ID: MAS-01.1
Task Title: Angular Unit Test Compilation Repair (Vitest)
Module: MasarkFront/MasarkFront-main

Current State:
- Frontend is Angular 21 with TypeScript.
- Test runner configured is Vitest (`npm run test` executes `vitest run`).
- In discovery, running unit tests failed during test compilation/transpilation rather than runtime test assertion failure.
- Production build (`npm run build`) compiles cleanly without error.

Requirements:
1. Ground the solution in `MasarkFront/MasarkFront-main/package.json`, `tsconfig.spec.json`, and Vite/Vitest configuration.
2. Establish the exact root cause of test compilation failure (e.g. missing Vitest Angular compiler plugin, tsconfig spec include/types mismatch, zone.js polyfill, or mock setup).
3. Specify strict allowed file scope. Only modify test configuration or test setup files necessary to achieve clean compilation.
4. DO NOT delete, disable, or weaken existing tests to achieve passing status.
5. Define exact gate commands: `npm run test` (executed from `MasarkFront/MasarkFront-main`) must pass with exit code 0.
6. Provide a comprehensive '## TEST PLAN' detailing:
   - Target test suites to execute
   - Expected component test coverage
   - Failure triage criteria
7. Provide an implementer brief for Antigravity under '## ANTIGRAVITY BRIEF'.

