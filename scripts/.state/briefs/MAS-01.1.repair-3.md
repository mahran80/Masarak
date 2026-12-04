TASK: MAS-01.1 — Angular Unit Test Compilation Repair, v1.1

WORKSPACE:
D:\ITI\MVC\final project\Masarak\Masarak

FRONTEND:
MasarkFront\MasarkFront-main

AUTHORIZATION AND WORKFLOW:
Execute only after the developer explicitly approves this implementation.
Follow repository AGENTS.md. Be the sole editing agent; Codex remains a
read-only reviewer. Work on the current branch. Preserve all existing
uncommitted changes. Do not commit, push, merge, rebase, switch branches,
install dependencies, or dispatch additional agents.

OBJECTIVE:
Repair eight stale Angular spec files without changing production code.
Keep all 34 existing spec files and all existing test cases. Add meaningful
isolated assertions for the repaired guards, service, landing page, and App.

VERIFIED TOOLCHAIN:
package.json: Angular ^21.2.0, TypeScript ~5.9.2, Vitest ^4.0.8,
JSDOM ^28.0.0. npm test invokes ng test.
angular.json: @angular/build:unit-test, default Vitest/JSDOM.
tsconfig.spec.json includes src/**/*.spec.ts and vitest/globals.
Angular strictTemplates is enabled. Plain tsc does not check HTML templates.

ALLOWED MODIFICATIONS — EXACTLY THESE EXISTING FILES:
MasarkFront/MasarkFront-main/src/app/core/guards/auth-guard-guard.spec.ts
MasarkFront/MasarkFront-main/src/app/core/guards/guest-guard-guard.spec.ts
MasarkFront/MasarkFront-main/src/app/core/guards/parent-guard-guard.spec.ts
MasarkFront/MasarkFront-main/src/app/core/guards/student-guard-guard.spec.ts
MasarkFront/MasarkFront-main/src/app/core/guards/teacher-guard-guard.spec.ts
MasarkFront/MasarkFront-main/src/app/core/services/signalr.spec.ts
MasarkFront/MasarkFront-main/src/app/features/landing/landing.spec.ts
MasarkFront/MasarkFront-main/src/app/app.spec.ts

All other files are read-only. Do not create/delete/move/rename source files.
Do not change production exports, templates, configuration, package files,
lockfiles, documentation, or other specs. Keep helpers local to these specs.
Do not read credentials or .env files.

BASELINE:
Record git status --short and git diff --name-only before editing.
Verify there are 34 src/**/*.spec.ts files.
Use docs/improvement/MAS-00-Discovery-v1.0.md and MASTER_PLAN-v1.0.md
for context; inspect only relevant production files for behavior.

PHASE 1 — FIVE GUARDS:
Replace these nonexistent imports AND invocations:
authGuardGuard -> authGuard
guestGuardGuard -> guestGuard
parentGuardGuard -> parentGuard
studentGuardGuard -> studentGuard
teacherGuardGuard -> teacherGuard
Keep the existing import file paths. Update describe labels.

Keep CanActivateFn wrappers and TestBed.runInInjectionContext.
Provide provideRouter([]) and a fresh AuthStateService useValue double
per test. Use vi.fn boolean predicates; do not instantiate the real
localStorage-backed authentication service.

Use {} as ActivatedRouteSnapshot and
{ url: '/protected-test' } as RouterStateSnapshot for invocation.
Use actual Router.serializeUrl and UrlTree checks for redirects.
Spy createUrlTree: allowed branches make no redirect; denied branches
receive the precise command array.

Required cases:
auth: authenticated => true; unauthenticated => /auth/login.
guest: unauthenticated => true; authenticated => /dashboard.
parent/student/teacher:
authenticated + matching role => true;
authenticated + nonmatching role => /dashboard;
unauthenticated + role false OR true => /auth/login.
Role predicate must short-circuit when unauthenticated.
For every guard, invoke twice with changed auth/role double values and
assert the second decision reflects current state.
Preserve each existing "should be created" test and strengthen its body
to execute an allowed branch. Add denial/boundary/isolation cases.

PHASE 2 — SIGNALR:
In signalr.spec.ts replace ChatService with ChatSignalRService in import,
service type, and TestBed.inject; update suite label. Preserve creation test.

Mock @microsoft/signalr locally with vi.mock and vi.hoisted.
Provide a constructible HubConnectionBuilder mock whose withUrl and
withAutomaticReconnect return the builder and build returns a fake hub.
Fake hub: on/start/invoke/stop. Capture handlers in a typed map.
Fresh mock implementations and handler state per test. No real transport.

Use synthetic token "unit-test-token", room 7, content "hello".
Expected URL uses the imported environment.apiUrl expression:
environment.apiUrl.replace('/api', '') + '/hubs/chat'.
Assert accessTokenFactory returns the synthetic token, automatic reconnect
is configured, three handlers register, and start is called once.

Verify initial messages$/userJoined$/userLeft$ emissions are null.
Invoke captured ReceiveMessage/UserJoined/UserLeft callbacks and assert
only the matching subject changes. Use synthetic message
{roomId:7, content:'hello'} and usernames student-test/teacher-test.
Unsubscribe test subscriptions.

Assert exact public forwarding and resolved results:
joinRoom(7) => invoke('JoinRoom', 7)
leaveRoom(7) => invoke('LeaveRoom', 7)
sendMessage(7, 'hello') => invoke('SendMessage', 7, 'hello')
stopConnection() => stop()
Before connection, these four methods return undefined without transport.
Await rejected start, each invoke method, and stop; verify error propagation.
Check empty token/content and room 0 are forwarded unchanged.
Do not add validation or production behavior.

PHASE 3 — LANDING:
Replace the entire obsolete decorated MasarakComponent declaration in
landing.spec.ts with tests importing LandingPageComponent from './landing'.
The current file contains no tests. Use imports:[LandingPageComponent],
provideRouter([]), and the real template. No copied implementation,
template override, schemas, or compiler suppressions.

Default browser fixture:
Stub matchMedia with a complete MediaQueryList-shaped object, returning
matches:true for prefers-reduced-motion.
Before detectChanges, install an inert test-owned element with ID
masarak-landing-fonts so production lifecycle skips external font injection.
Preserve any pre-existing matching element.
Create fixture; detectChanges; destroy before restoring globals.
Clean only owned DOM and restore globals even after assertion failures.

Assert:
- actual LandingPageComponent instance;
- host dir=rtl and data-theme=light;
- .ml-hero-title includes current slide title and highlight;
- .ml-hero-slide-image count/src values match media.heroImages;
- .ml-burger click opens/closes .ml-mobile-panel and updates aria-expanded;
- initial FAQ 0 toggles closed, FAQ 1 opens with matching DOM state;
- previous image from 0 wraps to last, next wraps back to 0.

Add one non-reduced-motion lifecycle test with fake IntersectionObserver
(observe/unobserve/disconnect), inert requestAnimationFrame, and Vitest
fake timers. Advance to 5000 ms for image change and 6500 ms total for text
slide change. Destroy fixture; assert observer disconnect and owned timer
count returns to baseline. Restore timers/globals in afterEach.
Use Vitest timers, not Angular fakeAsync.

PHASE 4 — APP:
Preserve app creation test and correct the existing render test in place.
Add provideRouter([]) to TestBed.
After detectChanges/whenStable assert presence of router-outlet,
app-toast-container, and app-loading-overlay.
Remove the obsolete h1 "Hello, LMS-Frontend" expectation.
Use actual App and imported overlays with their root-provided services.

PHASE 5 — VALIDATION:
From repository root, run these exact gates independently:
cmd /c "cd /d MasarkFront\MasarkFront-main && npx tsc -p tsconfig.spec.json --noEmit"
cmd /c "cd /d MasarkFront\MasarkFront-main && npm test -- --watch=false"
cmd /c "cd /d MasarkFront\MasarkFront-main && npm run build"

Capture each exit code immediately. All must be 0 for acceptance.
Run git diff --check and compare final status/diff with the baseline.
Confirm 34 spec files remain and full-suite discovery includes all 34.

Do not skip, delete, exclude, focus, or weaken tests to pass.
Do not change configuration or dependencies to resolve failures.
Fix runtime fixture errors only inside the eight allowed specs.
For failures outside scope, record file/test/stack/command and report a
blocker requiring a separately approved repair. A failed full-suite gate
means the task is incomplete even if targeted specs pass.

DELIVERABLE:
Report summary, exactly which files changed, test cases added/preserved,
all gate commands and exit codes, suite totals, scope-check results,
and known failures/risks. Do not claim unexecuted checks passed.
Stop after this approved task; do not commit or continue unrelated work.

## REPAIR REQUIRED (Attempt 1 of 3)
The independent gate commands failed with the following error output:
COMMAND: cmd /c "cd /d MasarkFront\MasarkFront-main && npx tsc -p tsconfig.spec.json --noEmit"
EXIT CODE: 2
OUTPUT:
src/app/core/guards/auth-guard-guard.spec.ts(4,10): error TS2305: Module '"./auth-guard-guard"' has no exported member 'authGuardGuard'.
src/app/core/guards/guest-guard-guard.spec.ts(4,10): error TS2724: '"./guest-guard-guard"' has no exported member named 'guestGuardGuard'. Did you mean 'guestGuard'?
src/app/core/guards/parent-guard-guard.spec.ts(4,10): error TS2724: '"./parent-guard-guard"' has no exported member named 'parentGuardGuard'. Did you mean 'parentGuard'?
src/app/core/guards/student-guard-guard.spec.ts(4,10): error TS2724: '"./student-guard-guard"' has no exported member named 'studentGuardGuard'. Did you mean 'studentGuard'?
src/app/core/guards/teacher-guard-guard.spec.ts(4,10): error TS2724: '"./teacher-guard-guard"' has no exported member named 'teacherGuardGuard'. Did you mean 'teacherGuard'?
src/app/core/services/signalr.spec.ts(3,10): error TS2305: Module '"./signalr"' has no exported member 'ChatService'.
--------------------------------------
COMMAND: cmd /c "cd /d MasarkFront\MasarkFront-main && npm test -- --watch=false"
EXIT CODE: 1
OUTPUT:
[1m[33m[33m▲ [43;33m[[43;30mWARNING[43;33m][0m [1mNG8103: NG8103: The `*ngIf` directive was used in the template, but neither the `NgIf` directive nor the `CommonModule` was imported. Use Angular's built-in control flow @if or make sure that either the `NgIf` directive or the `CommonModule` is included in the `@Component.imports` array of this component. Find more at https://v21.angular.dev/extended-diagnostics/NG8103[0m [1m[35m[plugin angular-compiler][0m
--------------------------------------
COMMAND: cmd /c "cd /d MasarkFront\MasarkFront-main && npm run build"
EXIT CODE: 1
OUTPUT:
[1m[33m[33m▲ [43;33m[[43;30mWARNING[43;33m][0m [1mNG8113: IconComponent is not used within the template of AdminScheduleComponent[0m [1m[35m[plugin angular-compiler][0m
--------------------------------------

Please inspect the failure and fix the code strictly within the allowed files. Do not skip or disable tests.


## REPAIR REQUIRED (Attempt 2 of 3)
The independent gate commands failed with the following error output:
COMMAND: cmd /c "cd /d MasarkFront\MasarkFront-main && npx tsc -p tsconfig.spec.json --noEmit"
EXIT CODE: 0
OUTPUT:

--------------------------------------
COMMAND: cmd /c "cd /d MasarkFront\MasarkFront-main && npm test -- --watch=false"
EXIT CODE: 1
OUTPUT:
[1m[33m[33m▲ [43;33m[[43;30mWARNING[43;33m][0m [1mNG8113: IconComponent is not used within the template of NotificationPanelComponent[0m [1m[35m[plugin angular-compiler][0m
--------------------------------------
COMMAND: cmd /c "cd /d MasarkFront\MasarkFront-main && npm run build"
EXIT CODE: 1
OUTPUT:
[1m[33m[33m▲ [43;33m[[43;30mWARNING[43;33m][0m [1mNG8113: IconComponent is not used within the template of AdminScheduleComponent[0m [1m[35m[plugin angular-compiler][0m
--------------------------------------

Please inspect the failure and fix the code strictly within the allowed files. Do not skip or disable tests.


## REPAIR REQUIRED (Attempt 3 of 3)
The independent gate commands failed with the following error output:
COMMAND: cmd /c "cd /d MasarkFront\MasarkFront-main && npx tsc -p tsconfig.spec.json --noEmit"
EXIT CODE: 0
OUTPUT:

--------------------------------------
COMMAND: cmd /c "cd /d MasarkFront\MasarkFront-main && npm test -- --watch=false"
EXIT CODE: 1
OUTPUT:
[1m[33m[33m▲ [43;33m[[43;30mWARNING[43;33m][0m [1mNG8113: IconComponent is not used within the template of NotificationPanelComponent[0m [1m[35m[plugin angular-compiler][0m
--------------------------------------
COMMAND: cmd /c "cd /d MasarkFront\MasarkFront-main && npm run build"
EXIT CODE: 1
OUTPUT:
[1m[33m[33m▲ [43;33m[[43;30mWARNING[43;33m][0m [1mNG8113: IconComponent is not used within the template of AdminScheduleComponent[0m [1m[35m[plugin angular-compiler][0m
--------------------------------------

Please inspect the failure and fix the code strictly within the allowed files. Do not skip or disable tests.
