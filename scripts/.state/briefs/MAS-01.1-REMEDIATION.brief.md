TASK: MAS-01.1 remediation implementation.

AUTHORIZATION:
Execute only after the human developer explicitly approves this remediation.
Only one agent may edit project files. Codex is the read-only reviewer.
Do not start if another implementer is editing.

REPOSITORY:
D:\ITI\MVC\final project\Masarak\Masarak
Frontend command directory:
D:\ITI\MVC\final project\Masarak\Masarak\MasarkFront\MasarkFront-main

OBJECTIVE:
Repair nine starter component specs with missing routing/HTTP providers,
and address three landing fixture isolation findings.
Historical full-suite result: 34 files, 25 passed, 9 failed;
62 tests, 53 passed, 9 failed. Original eight targeted specs passed 36/36.
These historical results do not satisfy the final gates.

ALLOWED SOURCE FILES, relative to repository root:
1. MasarkFront/MasarkFront-main/src/app/layouts/dashboard-layout/dashboard-layout.spec.ts
2. MasarkFront/MasarkFront-main/src/app/features/subscription/components/checkout-cancel-component/checkout-cancel-component.spec.ts
3. MasarkFront/MasarkFront-main/src/app/features/admin/adminComponent/admin.spec.ts
4. MasarkFront/MasarkFront-main/src/app/features/auth/forgot-password-component/forgot-password-component.spec.ts
5. MasarkFront/MasarkFront-main/src/app/features/auth/login/login.spec.ts
6. MasarkFront/MasarkFront-main/src/app/features/auth/reset-password-component/reset-password-component.spec.ts
7. MasarkFront/MasarkFront-main/src/app/features/auth/signup/signup.spec.ts
8. MasarkFront/MasarkFront-main/src/app/features/teacher/teacherComponent/teacher.spec.ts
9. MasarkFront/MasarkFront-main/src/app/features/subscription/components/checkout-success-component/checkout-success-component.spec.ts
10. MasarkFront/MasarkFront-main/src/app/features/landing/landing.spec.ts

SAFETY AND SCOPE:
Read applicable AGENTS.md instructions.
Preserve all existing changes, including existing landing tests.
Capture the current branch, full status, and a content baseline before editing.
Do not use HEAD alone to attribute this task's changes.
Zero production, package, lockfile, configuration, infrastructure, other test,
documentation, or runner-script edits.
No dependency installation or browser installation without separate approval.
No staging, commits, branch switching, reset, push, merge, or rebase.
Do not inspect credentials or .env files.
Do not send private project data to external AI providers without approval.
Keep execution local as authorized by the human's dispatch.
If an unexpected failure needs changes outside the allowlist, stop and report.

CHANGES TO ALL FIRST NINE SPECS:
Keep the existing component import, suite, and should-create assertion.
Import provideRouter from @angular/router.
Import provideHttpClient from @angular/common/http.
Import HttpTestingController and provideHttpClientTesting from
@angular/common/http/testing.
Configure providers in this order:
provideRouter([]), provideHttpClient(), provideHttpClientTesting().
Keep real components, child imports, and production templates.
Do not override templates or use NO_ERRORS_SCHEMA/CUSTOM_ELEMENTS_SCHEMA.

Creation sequence:
fixture = TestBed.createComponent(the existing concrete component class);
component = fixture.componentInstance;
fixture.detectChanges();
[flush the exact initialization requests below, where applicable]
fixture.detectChanges();
await fixture.whenStable();

Add afterEach:
TestBed.inject(HttpTestingController).verify();
Do not ignore cancelled requests or suppress errors.
Add one separate template test in each file as described below.

DASHBOARD:
Import NotificationHubService from
../../core/services/notification-hub.service.
Add its useValue provider with startConnection and stopConnection as
no-op functions returning undefined, preventing live SignalR.
Keep the actual notification service and notification bell.
Import environment from ../../../environments/environment.
Expect GET:
`${environment.apiUrl}/notifications?page=1&pageSize=50&unreadOnly=false`
and flush { items: [] } before awaiting fixture stability.
Template test: assert non-null [dir="rtl"], header,
app-notification-bell, and router-outlet within fixture.nativeElement.

CHECKOUT CANCEL:
No HTTP requests expected.
Template test: h1 trimmed text equals Checkout Cancelled;
anchors with href="/plans" and href="/dashboard" exist.
The active template is inline in the component TS file.

ADMIN:
Import environment from ../../../../environments/environment.
Expect GET `${environment.apiUrl}/admin/dashboard`.
Flush:
{ totalStudents: 0, activeTeachers: 0, totalRevenue: 0,
  recentActivities: [] }.
Template test: isLoading() is false; [dir="rtl"], h1, and
a[href^="/dashboard/admin/users"] exist.

FORGOT PASSWORD:
No submission and no HTTP request expected.
Template test: form, input[formControlName="email"], and
button[type="submit"] exist.

LOGIN:
No submission and no HTTP request expected.
Template test: form, input[formControlName="email"],
input[formControlName="password"], and button[type="submit"] exist.

RESET PASSWORD:
Use provideRouter([]) with empty query parameters.
No submission and no HTTP request expected.
Template test: form, input[formControlName="token"],
input[formControlName="newPassword"],
input[formControlName="confirmNewPassword"], and submit button exist.

SIGNUP:
Empty route data selects the current Parent mode.
No grades request or registration request is expected.
Template test: component.mode equals Parent; form,
input[formControlName="fullName"], input[formControlName="email"],
input[formControlName="password"], and submit button exist.

TEACHER:
Import environment from ../../../../environments/environment.
Expect GET `${environment.apiUrl}/teacher/dashboard/stats`.
Flush:
{ totalStudents: 0, activeCourses: 0,
  assignmentsToGrade: 0, averagePerformance: 0 }.
Expect GET `${environment.apiUrl}/teacher/dashboard/activities`;
flush [].
Expect one GET whose request.url equals
`${environment.apiUrl}/teacher/sessions` and whose params contain
from and to; flush [].
Do not hard-code today's date.
Template test: isLoadingStats() and isLoadingSessions() are false;
.tc-page[dir="rtl"], h1.tc-greeting, and .tc-stats-grid exist.

CHECKOUT SUCCESS:
Use empty query parameters; do not supply a checkout session.
No payment verification request or redirect timer is expected.
Template test: isVerifying and verificationSuccess are false;
h1 exists and has nonempty trimmed text; button exists.
The active template is inline in the component TS file.

LANDING:
Preserve all seven existing cases and their purposes.
Add preExistingFontParent: Node | null and
preExistingFontNextSibling: ChildNode | null.
Before each fixture, capture the existing masarak-landing-fonts element,
its parent, and its next sibling; temporarily detach that element.
The existing helpers then create their own marker link.
Do not delete unrelated Google Fonts links or clear document.head.

Replace afterEach so fixture?.destroy() is called in try/finally,
without a catch. In finally, null fixture, remove only the owned marker,
and restore the original marker to its original parent before its original
next sibling if that sibling still has the original parent; otherwise append
to the original parent. Use a nested finally to restore real timers,
matchMedia, IntersectionObserver, and requestAnimationFrame even if DOM
cleanup fails. Destruction errors must propagate visibly.

Replace the final reduced-motion test:
Enable vi.useFakeTimers() BEFORE setupReducedMotionFixture().
Capture its component and testOwnedFontElement.
Assert the owned element is non-null, is LINK, has no href, is connected,
and is the document marker by identity.
Assert activeHeroImage() and activeSlide() both equal 0.
Advance vi.advanceTimersByTime(6500), then fixture.detectChanges().
Assert both signals still equal 0 and the owned link still has no href.
Destroy the fixture, set shared fixture to null, and assert the captured
owned node is disconnected.
Remove global Google Fonts link-count assertions and unconditional
global marker-absence assertions.
Keep the existing normal-motion assertions for image advancement at
5000 ms, text advancement at 6500 ms, observer cleanup, and timer cleanup.

VALIDATION:
Run from the frontend directory, capturing complete output and exit codes:
npx tsc -p tsconfig.spec.json --noEmit
npm test -- --watch=false
npm run build
npx playwright test e2e/browser.smoke.spec.ts

All four must exit 0.
Unit suite: exactly 34 passing files, at least 62 passing tests,
0 failed, 0 skipped/todo/disabled, no focused tests or exclusions.
This design adds nine template cases, so 71 passing tests are expected.
Never replace the full-suite command with a filtered passing run.
Do not weaken assertions, suppress errors, delete cases, or alter discovery.
Run git diff --check and compare final content against the captured baseline.

The current Playwright smoke opens about:blank. It proves browser launch,
not application navigation. Run it unchanged and report that limitation.
Do not expand e2e scope.

COMPLETION:
Report summary, remediation-relative changed files, exact commands,
exit codes, file/test totals, skipped count, runtime errors, scope comparison,
and unresolved risks. Distinguish observed results from historical evidence.
Do not claim completion unless every mandatory condition passes.
Stop after this approved task and return control to the developer.