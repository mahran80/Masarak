# ENR-02 Implementation Plan v1.0

## ANTIGRAVITY BRIEF

On the accepted ENR-01R SHA, close ENR-R4 and the room barriers, then deliver the bounded operations UI. Use a single approved Developer A write lane. Match exact read and write roles to the task-specific leases.

1. Build `AcademicSubjectEligibility` with `bool requireLiveClass = false` and projected no-tracking SQL predicates. Check active placement and subscription, current year, exact assignment and subject, and both applicable selective sets. Use the current eligible row with latest end and stable key. Only live operations pass `true`. Hand off passing non-live and empty-set cases to EXM-01A.
2. Make `SubscriptionAccessService` tolerate Redis misses, old false strings, malformed values and read/write unavailability. Cap positive TTL at `min(10m, EndDate - UtcNow)`, skip negative writes and use authoritative SQL for target checks. Keep query counts constant with roster size, and constrain absence candidates by `ScheduledAt` and eligibility in SQL. Preserve existing consumer semantics and deduplicate scheduled notices and attendance processing.
3. Preserve the sealed SEC generation-specific group, exact-instance lease and internal reset. Only join allocates. Bind draw, grant and revoke before the authorization await and validate exact generation, membership and grants again before applying or sending. Release gates and leases on errors and preserve the `UserLeft` payload.
4. At `ParentReportsController.GetStudentSchedule`, authorize the active link and construct `ParentWeeklyScheduleDto` with the existing weekly schedule and authoritative placement/teacher metadata using `Context`. Preserve student `WeeklyScheduleDto`, the `ISessionService` signature and the student's route. Resolve parent subject labels with existing subject lookup or ID. Discard stale child/week responses.
5. Use bounded zoneless signals and `takeUntilDestroyed` plus distinct route-query changes in checkout. Preserve test-facing getters. Use a default-off 401 continuation context for the owned verification request, replay the original session once on the local return and propagate the error. Keep review/pending/ready in Plans and CheckoutSuccess. Remove misleading empty-options feedback on errors, show persistent Arabic retry controls, and keep native checkout for ordinary plans. Use OnPush plus signals, actual academic year and radio keyboard behavior in the picker. Type capacity fields as a local extension of `ClassDto` in `academic-management.ts`. Use the approved ARIA and RTL contract in the feature spec.
6. Extend only the exercised route/verb fixtures in `mock-api.ts` and keep unknown traffic audited. Include parent schedule, subscribed checkout/continuation and admin queue/action routes where exercised. Other known paths must remain precise, including downstream history and assignments if used. Add no broad wildcard responder. Hand the helper and interceptor to STU-01 only after release. Run the test-plan IDs and report mock, connected and external proof independently.

### Allowed Files:

- `Masarak.API/Controllers/ParentReportsController.cs`
- `Masarak.API/Controllers/StudentAcademicController.cs`
- `Masarak.API/Hubs/LiveSessionHub.cs`
- `Masarak.Infrastructure/Messaging/Phase6NotificationConsumers.cs`
- `Masarak.Infrastructure/Persistence/Repositories/SubscriptionRepository.cs`
- `Masarak.Infrastructure/Services/AbsentMarkingBackgroundJob.cs`
- `Masarak.Infrastructure/Services/AcademicSubjectEligibility.cs`
- `Masarak.Infrastructure/Services/AttendanceService.cs`
- `Masarak.Infrastructure/Services/SessionService.cs`
- `Masarak.Infrastructure/Services/SubscriptionAccessService.cs`
- `Masarak.Tests.HybridEnrollment/HybridEnrollmentTests.cs`
- `Masarak.Tests/IntegrationTests/Security/LiveSessionAuthorizationTests.cs`
- `MasarkFront/MasarkFront-main/src/app/core/interceptors/error.interceptor.ts`
- `MasarkFront/MasarkFront-main/src/app/core/models/subscription.model.ts`
- `MasarkFront/MasarkFront-main/src/app/core/services/subscription-api-service.ts`
- `MasarkFront/MasarkFront-main/src/app/features/admin/components/academic-management/academic-management.html`
- `MasarkFront/MasarkFront-main/src/app/features/admin/components/academic-management/academic-management.ts`
- `MasarkFront/MasarkFront-main/src/app/features/auth/login/login.ts`
- `MasarkFront/MasarkFront-main/src/app/features/parent/pages/parent-schedule/parent-schedule.html`
- `MasarkFront/MasarkFront-main/src/app/features/parent/pages/parent-schedule/parent-schedule.ts`
- `MasarkFront/MasarkFront-main/src/app/features/parent/pages/subscriptions/parent-subscriptions.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/parent/pages/subscriptions/parent-subscriptions.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/parent/services/parent.service.ts`
- `MasarkFront/MasarkFront-main/src/app/features/subscription/components/checkout-success-component/checkout-success-component.html`
- `MasarkFront/MasarkFront-main/src/app/features/subscription/components/checkout-success-component/checkout-success-component.spec.ts`
- `MasarkFront/MasarkFront-main/src/app/features/subscription/components/checkout-success-component/checkout-success-component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/subscription/components/class-schedule-picker/class-schedule-picker.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/subscription/components/class-schedule-picker/class-schedule-picker.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/subscription/components/plans-component/plans-component.html`
- `MasarkFront/MasarkFront-main/src/app/features/subscription/components/plans-component/plans-component.ts`
- `MasarkFront/MasarkFront-main/tests/e2e/specs/enr-01.spec.ts`
- `MasarkFront/MasarkFront-main/tests/e2e/helpers/mock-api.ts`

Run from the candidate root with candidate and SQL preflight. Require exit 0 and nonzero execution of the full five-size matrix parameterized in the ENR spec. Preserve the default config and existing baseline snapshots.

### Gate Commands:

- `git diff --check`
- `dotnet build Masarak.slnx --configuration Release`
- `dotnet test Masarak.Tests.HybridEnrollment/Masarak.Tests.HybridEnrollment.csproj --configuration Release --no-build --logger trx`
- `dotnet test Masarak.Tests/Masarak.Tests.csproj --configuration Release --no-build --logger trx`
- `dotnet ef migrations has-pending-model-changes --project Masarak.Infrastructure/Masarak.Infrastructure.csproj --startup-project Masarak.API/Masarak.API.csproj --context Context --configuration Release --no-build`
- `npm --prefix MasarkFront/MasarkFront-main run build`
- `npm --prefix MasarkFront/MasarkFront-main run test -- --watch=false`
- `cd /d MasarkFront\MasarkFront-main && npx --no-install playwright test --config=playwright.config.ts tests/e2e/specs/enr-01.spec.ts --project=chromium --list`
- `cd /d MasarkFront\MasarkFront-main && npx --no-install playwright test --config=playwright.config.ts tests/e2e/specs/enr-01.spec.ts --project=chromium --retries=0`
