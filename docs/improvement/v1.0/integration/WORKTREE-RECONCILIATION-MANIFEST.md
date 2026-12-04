# COLLAB-01-B3 Worktree Reconciliation Manifest

**Status:** Proposed file dispositions. Main and Publish columns refer to working copies on `9133194` and `c5a4ad2`. **YES** requires human-reviewed selection, editing, or integration as described. **NO** means retain or select the specified version directly and apply the named gate. Dispositions grant no edit permission.

The saved [clean source text](../../../../../scratch/collab01-preflight/clean-source-code-diff.txt) contains 176 rows, and the requested companion CSV is absent. This manifest enumerates those 176 and adds the three ENR test sources present in the [raw comparison](../../../../../scratch/collab01-preflight/worktree-source-diff.csv). The core total is **179**. `M` and `P` mark the present Main and Publish versions, `M+` and `P+` identify additions relative to the other worktree, and `—` means absent from the counterpart in the comparison. For paired `M` and `P` rows with `WS`, the working-copy diff had no hunks after ignoring whitespace and blank lines. Retain Publish and apply the indicated gate, including rendered assertions for whitespace-sensitive templates. `S0` means the comparison exposed no source-level security delta for that row. `A`, `B`, and `C` are Operations, Assessment, and Platform custodians. `SQL`, `SEC`, `NG`, `RTL`, and `INT-01` through `INT-06` refer to the migration, security, Angular, viewport, and connected gates in this directory.

## Repository, API, domain, and persistence

| Exact file path | Main version | Publication version | Functional difference | Security difference | Candidate | Manual | Owner | Verification |
|---|---|---|---|---|---|---|---|---|
| `.gitignore` | M dirty | P hygiene rules | Different artifact and tooling exclusions | Preserve exclusion of runtime and user artifacts | P plus approved targeted rules | YES | C | Tracked-path and `git check-ignore` gates |
| `AGENTS.md` | M+ local governance | — | Repository agent workflow | Defines approval and credential boundaries | Reviewed M sanitized copy | YES | C | Owner review and secret scan |
| `Masarak.API/Controllers/AcademicAdminController.cs` | M ENR | P legacy | Delegates unenrollment and adds ENR admin operations | Admin policy, seat holds, and versioned resolution | P with M actions and repaired rules | YES | A/C | INT-02/06 |
| `Masarak.API/Controllers/SecuredControllers.cs` | M caller-aware verify | P legacy verify | Parent return passes caller identity | Validate purchaser plus current link. Preserve parent grade boundary | P with repaired M actions | YES | C/A/B | INT-02/04/06 |
| `Masarak.API/Controllers/StudentAcademicController.cs` | M PerSubject projection | P dirty SEC repair | Courses filter teaching assignments by entitlement | Class/year/subject and safe denial | P dirty plus M target filtering | YES | A/C | INT-03/05 |
| `Masarak.API/Controllers/SubscriptionController.cs` | M hybrid endpoints | P legacy endpoints | Options, checkout, verification, review responses | Validate role and linked child, sanitize responses | P with repaired M actions | YES | A | INT-02/03 |
| `Masarak.API/Extensions/GlobalExceptionMiddleware.cs` | M generic catch | P dirty dedicated 403 | Dedicated unauthorized exception mapping | Constant safe 403 without exception text | P dirty | NO | C | SEC constant envelope |
| `Masarak.API/Extensions/ServiceCollectionExtensions.cs` | M hybrid DI | P JWT validation | Different service composition and startup validation | Require fail-fast signing validation | P plus M DI | YES | C/A | SEC, container resolution |
| `Masarak.API/Extensions/SubscriptionAccessMiddleware.cs` | M verification exemptions | P legacy whitelist | Checkout return can run before activation | Exempt only intended endpoints, retain target checks | P with reviewed exemptions | YES | C/A | INT-02/03 |
| `Masarak.API/Hubs/LiveSessionHub.cs` | M ENR checks, older lifecycle | P dirty room repair | Room state, join, whiteboard, and departure behavior differ | Empty entitlement bypass and pending generation races | P dirty plus reviewed repair and target check | YES | C/A | SEC barriers and INT-05 |
| `Masarak.API/Masarak.API.csproj` | M project | P dirty friend assembly | Test access to internal hooks | Keep room reset internal and test-scoped | P dirty | NO | C | Release build and SEC discovery |
| `Masarak.API/Program.cs` | M direct migration/seeding | P SEC startup wiring | P distinguishes relational startup and supplies secure seeding configuration | Preserve safe startup and verify SQL target | P baseline | NO | C | SQL and startup validation |
| `Masarak.Application/DTOs/AcademicDTOs.cs` | M reserved seat fields | P legacy class DTO | Reserved and available seat counts | S0 | M reviewed API contract | YES | A | INT-02/06 serialization |
| `Masarak.Application/DTOs/SubscriptionDTOs.cs` | M ENR request, status and result types | P legacy DTOs | Child, selection, review and checkout shapes | IDs give no access by themselves | M with contract review | YES | A/C | INT-02 response snapshots |
| `Masarak.Application/Interfaces/IStripeService.cs` | M metadata and expiry overloads | P legacy | Adds correlation and idempotency inputs | Keep signature and strict authoritative verification | M with reviewed implementation | YES | A | SEC payment and INT-02 |
| `Masarak.Application/Interfaces/ISubscriptionService.cs` | M caller-aware and hybrid methods | P legacy | Adds options, verify, list and resolution | Remove unsafe caller-less verification from exposed flow | M reconciled | YES | A/C | Build, INT-02 |
| `Masarak.Domain/Entities/HybridEnrollmentRequest.cs` | M+ ENR entity | — | Request, hold, rowversion and state | Terminal `Refunded`, legal transitions | M repaired | YES | A/DB | SQL and payment replay |
| `Masarak.Domain/Entities/StudentClassSubject.cs` | M | P | WS | S0 | P | NO | A | SQL placement subjects |
| `Masarak.Domain/Entities/SubjectCategory.cs` | M | P | WS | S0 | P | NO | A | Build |
| `Masarak.Domain/Entities/SubscriptionSubject.cs` | M | P | WS | S0 | P | NO | A | SQL purchase subjects |
| `Masarak.Domain/Entities/TeacherSubject.cs` | M | P | WS | S0 | P | NO | A | SQL teacher assignment |
| `Masarak.Domain/Enums/EnrollmentType.cs` | M | P | WS | S0 | P | NO | A | Preserve enum values |
| `Masarak.Domain/Enums/Phase6Enums.cs` | M hybrid states and notification | P legacy | New states and review notice | Verify terminal state and event semantics | M reviewed | YES | A/C | SQL, INT-02/05 |
| `Masarak.Infrastructure/Persistence/Context.cs` | M ENR mapping | P ProfileFields | ENR entity, keys and relationships | Enforce one open request and rowversion | Atomic ENR package | YES | DB | SQL |
| `Masarak.Infrastructure/Persistence/Migrations/20261121000000_AddHybridEnrollment.cs` | M+ untracked migration | — | ENR schema delta | Review constraints and upgrade safety | Atomic ENR package | YES | DB | Blank and upgrade SQL |
| `Masarak.Infrastructure/Persistence/Migrations/20261121000000_AddHybridEnrollment.Designer.cs` | M+ untracked target model | — | ENR designer metadata | S0 | Atomic ENR package | YES | DB | Target model equals snapshot |
| `Masarak.Infrastructure/Persistence/Migrations/ContextModelSnapshot.cs` | M dirty ENR | P committed ProfileFields | ENR snapshot model | Schema drift gate | Atomic ENR package | YES | DB | Unsuppressed model parity |
| `Masarak.Infrastructure/Persistence/Seeders/DatabaseSeeder.cs` | M default admin seeding | P secure initial admin | Different bootstrap behavior | P rejects unsafe default admin provisioning | P | NO | C | Seeder security tests |
| `Masarak.Infrastructure/Services/AcademicService.cs` | M seat lock and holds | P legacy capacity | Serialized placement and capacity operations | Maintain hold while provider can collect | P plus repaired M | YES | A/DB | INT-02/06 last-seat race |
| `Masarak.Infrastructure/Services/AttendanceService.cs` | M class and placement subject checks | P legacy | Filters attendance by placement | Intersect purchased subjects on reads and writes | P plus repaired M | YES | A | INT-03/05 |
| `Masarak.Infrastructure/Services/HybridEnrollmentService.cs` | M+ ENR orchestration | — | Reservation, payment, review, and refund | Repair proof, ownership, expiry, retries and terminal state | M repaired | YES | A | INT-02 and SQL races |
| `Masarak.Infrastructure/Services/SessionService.cs` | M PerSubject query changes | P dirty SEC | Schedule and session detail logic differ | Preserve assigned class, safe denial, and empty-subject denial | P dirty plus M filtering | YES | C/A | INT-03/05 detail and token |
| `Masarak.Infrastructure/Services/StripeService.cs` | M gateway extensions | P legacy | Checkout metadata, expiry and provider retrieval paths | Signature, correlation, and authoritative cancellation checks | P with repaired M | YES | A | Payment approval matrix |
| `Masarak.Infrastructure/Services/SubscriptionAccessService.cs` | M positive-only cache fast path | P cached Boolean | `false` rechecks SQL on M | Revocation and outage handling, account-level scope | M semantics plus approved cache resilience | YES | A/C | INT-02/03 cache matrix |
| `Masarak.Infrastructure/Services/SubscriptionService.cs` | M hybrid settlement and caller checks | P legacy | Routes settlement between hybrid and legacy | Fail closed on missing payment proof and ownership | P plus repaired M | YES | A/C | INT-02 concurrent settlement |
| `Masarak.slnx` | M adds ENR tests | P missing general test entry | Neither contains both required suites | Security suite must execute | P plus both approved test entries | YES | C | Solution membership, direct test gates |

## Backend tests

| Exact file path | Main version | Publication version | Functional difference | Security difference | Candidate | Manual | Owner | Verification |
|---|---|---|---|---|---|---|---|---|
| `Masarak.Tests/Domain/AutoGradingServiceTests.cs` | — | P+ | Auto-grading suite | S0 | P | NO | B | Direct general test gate |
| `Masarak.Tests/Integration/ExamLifecycleIntegrationTests.cs` | — | P+ | Lifecycle regression suite | Baseline coverage for future release gates | P | NO | B | Direct general test gate |
| `Masarak.Tests/Integration/Phase3ApiIntegrationTests.cs` | — | P+ | Phase 3 API regression suite | API boundary coverage | P | NO | C | Direct general test gate |
| `Masarak.Tests/IntegrationTests/Security/LiveSessionAuthorizationTests.cs` | — | P+ dirty | Room and authorization tests | Add deterministic coverage of overlapping leases and sends | P dirty plus repair tests | YES | C | SEC room cases, zero skips |
| `Masarak.Tests/Masarak.Tests.csproj` | — | P+ | General test project | Security suite discovery | P | NO | C | Build and nonzero run |
| `Masarak.Tests/UnitTest1.cs` | — | P+ | Scaffold baseline test | S0 | P | NO | C | Discovery, exclude from required-case count |
| `Masarak.Tests/UnitTests/Security/DatabaseSeederSecurityTests.cs` | — | P+ | Admin startup cases | Default privileged seeding regression coverage | P | NO | C | SEC seeding gate |
| `Masarak.Tests/UnitTests/Security/JwtValidationTests.cs` | — | P+ | Signing configuration cases | Fail-fast regression coverage | P | NO | C | SEC JWT gate |
| `Masarak.Tests.HybridEnrollment/HybridEnrollmentFixture.cs` | M+ | — | SQL fixture and provider setup | Hard-coded instance, suppressed model warning and swallowed cleanup in saved fixture | M with approved fixture corrections | YES | A/DB | Safe target, SQL parity and cleanup |
| `Masarak.Tests.HybridEnrollment/HybridEnrollmentTests.cs` | M+ | — | ENR fixture tests | Extend payment, access, and concurrency cases from release review | M plus repair regressions | YES | A | Direct ENR test gate |
| `Masarak.Tests.HybridEnrollment/Masarak.Tests.HybridEnrollment.csproj` | M+ | — | ENR test project | S0 | M | NO | A/C | Project references and nonzero run |

## Angular shell, core, and authentication

| Exact file path | Main version | Publication version | Functional difference | Security difference | Candidate | Manual | Owner | Verification |
|---|---|---|---|---|---|---|---|---|
| `MasarkFront/MasarkFront-main/package.json` | M axe dependency | P baseline | Main adds `@axe-core/playwright` | Review pinned dependency and lockfile | P until approved paired QA dependency import | YES | C | `npm ci`, NG |
| `MasarkFront/MasarkFront-main/src/app/app.config.ts` | M | P | WS | S0 | P | NO | C | NG interceptor order |
| `MasarkFront/MasarkFront-main/src/app/app.html` | M | P | WS | S0 | P | NO | C | NG, RTL |
| `MasarkFront/MasarkFront-main/src/app/app.spec.ts` | M router-aware spec | P title expectation | Main tests root shell with router provider | S0 | M | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/app.ts` | M | P | WS | S0 | P | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/core/guards/admin-guard-guard.spec.ts` | M | P | WS | S0 | P | NO | C | NG, INT-01 |
| `MasarkFront/MasarkFront-main/src/app/core/guards/auth-guard-guard.spec.ts` | M explicit fixtures | P older spec | Realistic router/auth guard inputs | Guard regression coverage | M | NO | C | NG, INT-01 |
| `MasarkFront/MasarkFront-main/src/app/core/guards/can-deactivate.guard.ts` | M | P | WS | S0 | P | NO | C | NG, INT-05 |
| `MasarkFront/MasarkFront-main/src/app/core/guards/guest-guard-guard.spec.ts` | M explicit fixtures | P older spec | Guest router/auth guard inputs | Redirect regression coverage | M | NO | C | NG, INT-01 |
| `MasarkFront/MasarkFront-main/src/app/core/guards/guest-guard-guard.ts` | M | P | WS | S0 | P | NO | C | INT-01 |
| `MasarkFront/MasarkFront-main/src/app/core/guards/parent-guard-guard.spec.ts` | M explicit fixtures | P older spec | Parent router/auth guard inputs | Wrong-role regression coverage | M | NO | C | NG, INT-01 |
| `MasarkFront/MasarkFront-main/src/app/core/guards/student-guard-guard.spec.ts` | M explicit fixtures | P older spec | Student router/auth guard inputs | Wrong-role regression coverage | M | NO | C | NG, INT-01 |
| `MasarkFront/MasarkFront-main/src/app/core/guards/teacher-guard-guard.spec.ts` | M explicit fixtures | P older spec | Teacher router/auth guard inputs | Wrong-role regression coverage | M | NO | C | NG, INT-01 |
| `MasarkFront/MasarkFront-main/src/app/core/interceptors/auth.interceptor.ts` | M | P | WS | S0 | P | NO | C | INT-01 |
| `MasarkFront/MasarkFront-main/src/app/core/interceptors/cache.interceptor.ts` | M | P | WS | S0 | P | NO | C | Switch identities and verify cache isolation |
| `MasarkFront/MasarkFront-main/src/app/core/interceptors/loading.interceptor.ts` | M | P | WS | S0 | P | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/core/models/subscription.model.ts` | M ENR types | P legacy types | Adds states and payloads | Match server review and entitlement semantics | M with reviewed DTO alignment | YES | A/C | INT-02/03, NG |
| `MasarkFront/MasarkFront-main/src/app/core/services/ai-analytics.service.ts` | M | P | WS | S0 | P | NO | C/B | INT-06 |
| `MasarkFront/MasarkFront-main/src/app/core/services/auth-api-service.spec.ts` | M | P | WS | S0 | P | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/core/services/auth-state-service.spec.ts` | M | P | WS | S0 | P | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/core/services/loading.service.ts` | M | P | WS | S0 | P | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/core/services/signalr.spec.ts` | M service and hub-builder mocks | P older test | Exercises `ChatSignalRService` with matching fixture | Authenticated lifecycle regression coverage | M | NO | C | NG and separate INT-05 |
| `MasarkFront/MasarkFront-main/src/app/core/services/signalr.ts` | M | P | WS | S0 | P | NO | C | INT-05 |
| `MasarkFront/MasarkFront-main/src/app/core/services/subscription-api-service.spec.ts` | M | P | WS | S0 | P until ENR API assertions are added | YES | A | NG request and error cases |
| `MasarkFront/MasarkFront-main/src/app/core/services/subscription-api-service.ts` | M hybrid methods | P legacy client | Adds options, verify, list, resolve | Preserve review statuses and caller identity boundaries | M with repaired API alignment | YES | A/C | NG, INT-02/03 |
| `MasarkFront/MasarkFront-main/src/app/core/services/toast.service.ts` | M | P | WS | S0 | P | NO | C | NG single error display |
| `MasarkFront/MasarkFront-main/src/app/features/admin/adminComponent/admin.spec.ts` | M HTTP/router fixtures | P scaffold spec | Test providers and initialization | S0 | M | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/features/admin/components/academic-management/academic-management.css` | M | P | WS | S0 | P | NO | A | INT-06 RTL |
| `MasarkFront/MasarkFront-main/src/app/features/admin/components/admin-performance/admin-performance.css` | M | P | WS | S0 | P | NO | C | RTL |
| `MasarkFront/MasarkFront-main/src/app/features/admin/components/admin-plans/admin-plans.html` | M | P | WS | S0 | P | NO | A | NG, RTL |
| `MasarkFront/MasarkFront-main/src/app/features/admin/components/admin-plans/admin-plans.ts` | M | P | WS | S0 | P | NO | A | NG |
| `MasarkFront/MasarkFront-main/src/app/features/admin/components/content-moderation/content.mock.ts` | M | P | WS | S0 | P | NO | C | Synthetic fixture audit |
| `MasarkFront/MasarkFront-main/src/app/features/admin/components/subscriptions/subscriptions.mock.ts` | M | P | WS | S0 | P | NO | A | Synthetic fixture audit |
| `MasarkFront/MasarkFront-main/src/app/features/admin/components/user-management/user-management.spec.ts` | M | P | WS | S0 | P | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/features/auth/change-password-component/change-password-component.html` | M | P | WS | S0 | P | NO | C | NG, RTL |
| `MasarkFront/MasarkFront-main/src/app/features/auth/change-password-component/change-password-component.spec.ts` | M | P | WS | S0 | P | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/features/auth/change-password-component/change-password-component.ts` | M | P | WS | S0 | P | NO | C | NG auth flow |
| `MasarkFront/MasarkFront-main/src/app/features/auth/forgot-password-component/forgot-password-component.spec.ts` | M HTTP fixtures | P scaffold spec | Test module provides HTTP and routing | S0 | M | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/features/auth/forgot-password-component/forgot-password-component.ts` | M | P | WS | S0 | P | NO | C | NG auth flow |
| `MasarkFront/MasarkFront-main/src/app/features/auth/login/login.spec.ts` | M HTTP fixtures | P scaffold spec | Test module provides HTTP and routing | S0 | M | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/features/auth/reset-password-component/reset-password-component.spec.ts` | M HTTP fixtures | P scaffold spec | Test module provides HTTP and routing | S0 | M | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/features/auth/reset-password-component/reset-password-component.ts` | M | P | WS | S0 | P | NO | C | NG auth flow |
| `MasarkFront/MasarkFront-main/src/app/features/auth/signup/signup.spec.ts` | M HTTP fixtures | P scaffold spec | Test module provides HTTP and routing | Add separate permitted-role assertions when PLAT lands | M fixture | NO | C | NG, INT-01 |

## Angular role surfaces and shared UI

| Exact file path | Main version | Publication version | Functional difference | Security difference | Candidate | Manual | Owner | Verification |
|---|---|---|---|---|---|---|---|---|
| `MasarkFront/MasarkFront-main/src/app/features/landing/components/features-list/features-list.html` | M | P | WS | S0 | P | NO | C | RTL |
| `MasarkFront/MasarkFront-main/src/app/features/landing/components/features-list/features-list.spec.ts` | M | P | WS | S0 | P | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/features/landing/components/features-list/features-list.ts` | M | P | WS | S0 | P | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/features/landing/components/hero/hero.html` | M | P | WS | S0 | P | NO | C | RTL |
| `MasarkFront/MasarkFront-main/src/app/features/landing/components/hero/hero.spec.ts` | M | P | WS | S0 | P | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/features/landing/components/hero/hero.ts` | M | P | WS | S0 | P | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/features/landing/components/landing-footer/landing-footer.html` | M | P | WS | S0 | P | NO | C | RTL |
| `MasarkFront/MasarkFront-main/src/app/features/landing/components/landing-footer/landing-footer.spec.ts` | M | P | WS | S0 | P | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/features/landing/components/landing-footer/landing-footer.ts` | M | P | WS | S0 | P | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/features/landing/components/navbar/navbar.html` | M | P | WS | S0 | P | NO | C | RTL, keyboard |
| `MasarkFront/MasarkFront-main/src/app/features/landing/components/navbar/navbar.spec.ts` | M | P | WS | S0 | P | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/features/landing/components/navbar/navbar.ts` | M | P | WS | S0 | P | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/features/landing/components/pricing/pricing.html` | M | P | WS | S0 | P | NO | A | INT-02 RTL |
| `MasarkFront/MasarkFront-main/src/app/features/landing/components/pricing/pricing.spec.ts` | M | P | WS | S0 | P | NO | A | NG |
| `MasarkFront/MasarkFront-main/src/app/features/landing/components/pricing/pricing.ts` | M | P | WS | S0 | P | NO | A | NG |
| `MasarkFront/MasarkFront-main/src/app/features/landing/landing.spec.ts` | M component spec | P embedded component code | Main restores a test harness | S0 | M | NO | C | NG, landing routes |
| `MasarkFront/MasarkFront-main/src/app/features/parent/pages/parent-schedule/parent-schedule.html` | M | P | WS | S0 | P | NO | A/C | INT-06 RTL |
| `MasarkFront/MasarkFront-main/src/app/features/parent/pages/parent-schedule/parent-schedule.ts` | M | P | WS | S0 | P | NO | A/C | INT-06 child switch |
| `MasarkFront/MasarkFront-main/src/app/features/signalR/Component/chat/chat.spec.ts` | M | P | WS | S0 | P | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/features/signalR/models/message.ts` | M | P | WS | S0 | P | NO | C | NG typecheck |
| `MasarkFront/MasarkFront-main/src/app/features/signalR/services/chat-api-service.spec.ts` | M | P | WS | S0 | P | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/features/student/components/attendance-summary/attendance-summary.component.ts` | M | P | WS | S0 | P | NO | A | INT-03/05 |
| `MasarkFront/MasarkFront-main/src/app/features/student/components/course-card/course-card.component.ts` | M | P | WS | S0 | P | NO | A | INT-03 |
| `MasarkFront/MasarkFront-main/src/app/features/student/components/dashboard-cards/dashboard-cards.component.ts` | M | P | WS | S0 | P | NO | A | INT-03 |
| `MasarkFront/MasarkFront-main/src/app/features/student/components/performance-table/performance-table.component.html` | M | P | WS | S0 | P | NO | B | INT-03/04 RTL |
| `MasarkFront/MasarkFront-main/src/app/features/student/components/performance-table/performance-table.component.ts` | M | P | WS | S0 | P | NO | B | INT-03/04 |
| `MasarkFront/MasarkFront-main/src/app/features/student/components/schedule-card/schedule-card.component.ts` | M | P | WS | S0 | P | NO | A | INT-03 |
| `MasarkFront/MasarkFront-main/src/app/features/student/index.ts` | M | P | WS | S0 | P | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/features/student/models/index.ts` | M | P | WS | S0 | P | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/features/student/models/student-assignment.model.ts` | M | P | WS | S0 | P | NO | B | NG DTO check |
| `MasarkFront/MasarkFront-main/src/app/features/student/models/student-attendance.model.ts` | M | P | WS | S0 | P | NO | A | INT-05 DTO check |
| `MasarkFront/MasarkFront-main/src/app/features/student/models/student-class.model.ts` | M | P | WS | S0 | P | NO | A | INT-03 DTO check |
| `MasarkFront/MasarkFront-main/src/app/features/student/models/student-content.model.ts` | M | P | WS | S0 | P | NO | B | NG DTO check |
| `MasarkFront/MasarkFront-main/src/app/features/student/models/student-course.model.ts` | M | P | WS | S0 | P | NO | A | INT-03 DTO check |
| `MasarkFront/MasarkFront-main/src/app/features/student/models/student-dashboard.model.ts` | M | P | WS | S0 | P | NO | A | INT-03 DTO check |
| `MasarkFront/MasarkFront-main/src/app/features/student/models/student-grade.model.ts` | M | P | WS | S0 | P | NO | B | INT-04 DTO check |
| `MasarkFront/MasarkFront-main/src/app/features/student/models/student-id.model.ts` | M | P | WS | S0 | P | NO | C | Distinct IDs in INT-06 |
| `MasarkFront/MasarkFront-main/src/app/features/student/models/student-performance.model.ts` | M | P | WS | S0 | P | NO | B | INT-03/04 DTO check |
| `MasarkFront/MasarkFront-main/src/app/features/student/models/student-profile.model.ts` | M | P | WS | S0 | P | NO | C | NG DTO check |
| `MasarkFront/MasarkFront-main/src/app/features/student/models/student-schedule.model.ts` | M | P | WS | S0 | P | NO | A | INT-03 DTO check |
| `MasarkFront/MasarkFront-main/src/app/features/student/pages/assignments/assignments.component.ts` | M | P | WS | S0 | P | NO | B | Assignment regression |
| `MasarkFront/MasarkFront-main/src/app/features/student/pages/attendance/attendance.component.html` | M | P | WS | S0 | P | NO | A | INT-05 RTL |
| `MasarkFront/MasarkFront-main/src/app/features/student/pages/attendance/attendance.component.ts` | M | P | WS | S0 | P | NO | A | INT-05 |
| `MasarkFront/MasarkFront-main/src/app/features/student/pages/courses/courses.component.ts` | M | P | WS | S0 | P | NO | A | INT-03 |
| `MasarkFront/MasarkFront-main/src/app/features/student/pages/profile/profile.component.html` | M | P | WS | S0 | P | NO | C | NG, RTL |
| `MasarkFront/MasarkFront-main/src/app/features/student/pages/profile/profile.component.ts` | M | P | WS | S0 | P | NO | C | Profile identity regression |
| `MasarkFront/MasarkFront-main/src/app/features/student/pages/schedule/schedule.component.html` | M | P | WS | S0 | P | NO | A | INT-03 RTL |
| `MasarkFront/MasarkFront-main/src/app/features/subscription/components/checkout-cancel-component/checkout-cancel-component.html` | M | P | WS | S0 | P | NO | A | INT-02 RTL |
| `MasarkFront/MasarkFront-main/src/app/features/subscription/components/checkout-cancel-component/checkout-cancel-component.spec.ts` | M HTTP fixtures | P scaffold spec | Main provides component dependencies | S0 | M | NO | A | NG |
| `MasarkFront/MasarkFront-main/src/app/features/subscription/components/checkout-cancel-component/checkout-cancel-component.ts` | M | P | WS | S0 | P | NO | A | INT-02 cancellation |
| `MasarkFront/MasarkFront-main/src/app/features/subscription/components/checkout-success-component/checkout-success-component.html` | M status UI | P placeholder | Renders verification, confirmation and review states | Never present pending as confirmed | M with reviewed state mapping | YES | A | INT-02 RTL |
| `MasarkFront/MasarkFront-main/src/app/features/subscription/components/checkout-success-component/checkout-success-component.spec.ts` | M HTTP fixtures | P scaffold spec | Main supplies test dependencies | Assert failure and review branch behavior | M with ENR assertions | YES | A | NG, INT-02 |
| `MasarkFront/MasarkFront-main/src/app/features/subscription/components/checkout-success-component/checkout-success-component.ts` | M hybrid verifier | P legacy verification | Maps server states and redirects | Server verifies purchaser, client avoids false success | M with route and retry fixes | YES | A | INT-02 |
| `MasarkFront/MasarkFront-main/src/app/features/subscription/components/class-schedule-picker/class-schedule-picker.component.css` | M+ | — | Picker layout | S0 | M | NO | A | RTL at 768 and 767 |
| `MasarkFront/MasarkFront-main/src/app/features/subscription/components/class-schedule-picker/class-schedule-picker.component.html` | M+ | — | Renders section and schedule options | Safely renders server labels and availability | M | NO | A | INT-02 RTL |
| `MasarkFront/MasarkFront-main/src/app/features/subscription/components/class-schedule-picker/class-schedule-picker.component.ts` | M+ | — | Section selection component | Server remains authoritative for capacity | M with checkout integration | YES | A | INT-02 |
| `MasarkFront/MasarkFront-main/src/app/features/subscription/components/my-subscription-component/my-subscription-component.spec.ts` | M | P | WS | S0 | P | NO | A | NG |
| `MasarkFront/MasarkFront-main/src/app/features/subscription/components/plans-component/plans-component.html` | M hybrid flow | P legacy plan UI | Adds subject and section selection | Avoid misleading purchase and review state | M plus embedded-parent fix | YES | A | INT-02 RTL |
| `MasarkFront/MasarkFront-main/src/app/features/subscription/components/plans-component/plans-component.spec.ts` | M | P | WS | S0 | P plus approved hybrid cases | YES | A | NG |
| `MasarkFront/MasarkFront-main/src/app/features/subscription/components/plans-component/plans-component.ts` | M picker and option loading | P legacy | Introduces hybrid checkout and known parent embedding gap | Send correct child identity, show options failure | M repaired | YES | A | INT-02 |
| `MasarkFront/MasarkFront-main/src/app/features/subscription/pages/checkout-cancel/checkout-cancel.component.ts` | M | P | WS | S0 | P | NO | A | INT-02 route |
| `MasarkFront/MasarkFront-main/src/app/features/subscription/pages/checkout-success/checkout-success.component.ts` | M | P | WS | S0 | P | NO | A | INT-02 route |
| `MasarkFront/MasarkFront-main/src/app/features/subscription/pages/my-subscription/my-subscription.component.ts` | M | P | WS | S0 | P | NO | A | INT-02 route |
| `MasarkFront/MasarkFront-main/src/app/features/subscription/pages/plans/plans.component.ts` | M | P | WS | S0 | P | NO | A | INT-02 route |
| `MasarkFront/MasarkFront-main/src/app/features/teacher/components/parent-summary/parent-summary.component.html` | M | P | WS | S0 | P | NO | B | RTL |
| `MasarkFront/MasarkFront-main/src/app/features/teacher/components/parent-summary/parent-summary.component.scss` | M | P | WS | S0 | P | NO | C | RTL |
| `MasarkFront/MasarkFront-main/src/app/features/teacher/components/parent-summary/parent-summary.mock.ts` | M | P | WS | S0 | P | NO | B | Synthetic fixture audit |
| `MasarkFront/MasarkFront-main/src/app/features/teacher/components/performance-analysis/performance-analysis.component.html` | M | P | WS | S0 | P | NO | B | INT-04 RTL |
| `MasarkFront/MasarkFront-main/src/app/features/teacher/components/performance-analysis/performance-analysis.component.scss` | M | P | WS | S0 | P | NO | C | RTL |
| `MasarkFront/MasarkFront-main/src/app/features/teacher/components/teacher-courses/teacher-courses.spec.ts` | M | P | WS | S0 | P | NO | B | NG |
| `MasarkFront/MasarkFront-main/src/app/features/teacher/components/teacher-students/teacher-students.spec.ts` | M | P | WS | S0 | P | NO | B | NG |
| `MasarkFront/MasarkFront-main/src/app/features/teacher/teacherComponent/teacher.css` | M | P | WS | S0 | P | NO | C | RTL |
| `MasarkFront/MasarkFront-main/src/app/features/teacher/teacherComponent/teacher.spec.ts` | M HTTP/router fixtures | P scaffold spec | Main initializes role shell with test providers | S0 | M | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/models/academic.model.ts` | M | P | WS | S0 | P | NO | A | NG DTO check |
| `MasarkFront/MasarkFront-main/src/app/models/notification.model.ts` | M | P | WS | S0 | P | NO | C | INT-05 payload |
| `MasarkFront/MasarkFront-main/src/app/shared/components/breadcrumb/breadcrumb.component.ts` | M | P | WS | S0 | P | NO | C | RTL navigation |
| `MasarkFront/MasarkFront-main/src/app/shared/components/button/button.component.ts` | M | P | WS | S0 | P | NO | C | RTL keyboard |
| `MasarkFront/MasarkFront-main/src/app/shared/components/loading-overlay/loading-overlay.component.html` | M | P | WS | S0 | P | NO | C | NG, RTL |
| `MasarkFront/MasarkFront-main/src/app/shared/components/loading-overlay/loading-overlay.component.scss` | M | P | WS | S0 | P | NO | C | RTL |
| `MasarkFront/MasarkFront-main/src/app/shared/components/loading-overlay/loading-overlay.component.ts` | M | P | WS | S0 | P | NO | C | NG |
| `MasarkFront/MasarkFront-main/src/app/shared/components/notification-bell/notification-bell.component.scss` | M | P | WS | S0 | P | NO | C | RTL |
| `MasarkFront/MasarkFront-main/src/app/shared/components/notification-bell/notification-bell.component.ts` | M | P | WS | S0 | P | NO | C | INT-05 |
| `MasarkFront/MasarkFront-main/src/app/shared/components/notification-panel/notification-panel.component.scss` | M | P | WS | S0 | P | NO | C | RTL |
| `MasarkFront/MasarkFront-main/src/app/shared/components/toast-container/toast-container.component.html` | M | P | WS | S0 | P | NO | C | INT-03 RTL |
| `MasarkFront/MasarkFront-main/src/app/shared/components/toast-container/toast-container.component.ts` | M | P | WS | S0 | P | NO | C | INT-03 no toast loop |
| `MasarkFront/MasarkFront-main/src/environments/environment.development.ts` | M | P | WS on current copies | S0. Validate loopback routing and no bundled secrets | P | NO | C | Connected build routing |
| `MasarkFront/MasarkFront-main/src/environments/environment.ts` | M | P | WS on current copies | S0. Validate released API and hub origins | P | NO | C | Release build routing |
| `MasarkFront/MasarkFront-main/src/main.ts` | M | P | WS | S0 | P | NO | C | NG boot |
| `MasarkFront/MasarkFront-main/tests/acceptance/verify_app_shell.js` | — | P+ | Shell acceptance runner | Review test endpoints and redaction | P after prerequisites verified | NO | C | Direct runner, separate from connected gate |

## Additional input checks outside the 179-row core

The saved text omits the Main-only mocked QA source files below. The raw CSV and saved status substantiate them. Include them only through a separate QA import with individual path approvals. Runtime artifacts, auth state, upload payloads, screenshots and baseline snapshots have their own retention and promotion decisions.

| Exact file path | Main version | Publication version | Functional difference | Security difference | Candidate | Manual | Owner | Verification |
|---|---|---|---|---|---|---|---|---|
| `MasarkFront/MasarkFront-main/tests/e2e/.gitignore` | M+ | — | Local QA exclusions | Protect runtime auth and reports | Reviewed M rules | YES | C | Ignore checks |
| `MasarkFront/MasarkFront-main/tests/e2e/fixtures/auth.fixture.ts` | M+ | — | Mock auth state fixtures | Synthetic only. Keep generated state private | Reviewed M QA import | YES | C | Mock test discovery |
| `MasarkFront/MasarkFront-main/tests/e2e/helpers/mock-api.ts` | M+ | — | Mock response routing | Bounded to mocked suite | Reviewed M QA import | YES | C | No interception in connected suite |
| `MasarkFront/MasarkFront-main/tests/e2e/specs/auth.spec.ts` | M+ | — | Mock auth journey | Guard evidence only | Reviewed M QA import | YES | C | Mock browser gate |
| `MasarkFront/MasarkFront-main/tests/e2e/specs/enr-01.spec.ts` | M+ | — | Mock checkout journey | No proof of settlement authorization | Reviewed M QA import | YES | A/C | Mock browser gate |
| `MasarkFront/MasarkFront-main/tests/e2e/specs/role-access.spec.ts` | M+ | — | Mock role journeys | No proof of API authorization | Reviewed M QA import | YES | C | Mock browser gate |
| `MasarkFront/MasarkFront-main/tests/e2e/specs/visual-baseline.spec.ts` | M+ | — | Mock visual suite | Synthetic evidence only | Reviewed M QA import | YES | C | Approved baseline integrity |
| `MasarkFront/MasarkFront-main/package-lock.json` | M dirty | P lockfile | Main has substantive edits outside saved core list | Review lockfile with dependency delta | P unless paired QA import approved | YES | C | `npm ci` and lockfile review |
| `scripts/security/scan-secrets.mjs` | M+ untracked tool | — at committed P | Supplementary scan tool | Use a pinned local copy outside candidate contents until approved | External input to release gate | NO | C | Validate scanner version, exit and redaction |

Also compare Main’s dirty `Masarak.API/appsettings.json`, `Masarak.API/Controllers/SessionTeacherController.cs`, `Masarak.Application/Interfaces/IAgoraTokenService.cs`, `Masarak.Infrastructure/Services/AgoraTokenService.cs`, `MasarkFront/MasarkFront-main/playwright.config.ts`, `MasarkFront/MasarkFront-main/src/index.html`, `MasarkFront/MasarkFront-main/src/app/features/shared/components/live-room/live-room.component.ts`, and the four dashboard layout files listed in the lease register. A whitespace-insensitive comparison did not establish an additional substantive settings, Agora, entrypoint, Playwright config or live-room delta across the current copies. Keep P bytes where equivalent and pin the actual checkout copy and hash before accepting an import. Runtime and historical artifacts remain subject to the independent publication audit. [Worktree inventory](WORKTREE-INVENTORY.md), [Publication security audit](PUBLICATION-SECURITY-AUDIT.md)
