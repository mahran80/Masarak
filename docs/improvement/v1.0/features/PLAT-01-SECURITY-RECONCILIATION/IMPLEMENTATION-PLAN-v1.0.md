# PLAT-01 Implementation Plan v1.0

## ANTIGRAVITY BRIEF

As the appointed Plan C security implementer, work only from the founder-approved isolated candidate and sealed path manifest. The local runner owns provenance and Git actions. Record each gate and blocker on the candidate SHA.

1. Compare the six signed working-copy overlay files and committed Publish inputs against current ENR. Preserve SEC seeding and JWT startup checks, room lifecycle and generation-specific delivery, safe errors, friend-test access and `UserLeft` string. In `StudentAcademicController.cs`, `SessionService.cs` and `LiveSessionHub.cs`, reconcile approved hunks and never overwrite ENR-01 PerSubject checks. Carry the remaining empty-set and attendance closure into ENR-02. Import the sealed existing `Masarak.Tests` project as a baseline provisioning step and register it once. Accept the PLAT backend/API/Angular-unit handoff before ENR-01R coding on the isolated integration branch. Require the connected INT Stage-1 upload case after both slices are wired and before cutover promotion.
2. Apply exact public signup role allowlist and bounded `/api/auth/*` throttling with stable `429` responses. Retain normal valid-auth flow. Exclude Dev controller discovery outside Development and require Admin inside it. Ensure no predictable credential is returned or logged. Preserve SEC startup and seeder controls from the approved base.
3. Sanitize `ParentReportsController` and parent Stripe/error branches including `SecuredControllers.cs:171`. Keep current child linkage, ENR verification caller, initiating purchaser and beneficiary checks, and known business conflict codes. Use safe `403` envelopes.
4. Use private storage and validate type, size and signature. Keep current public avatars on their approved path. Block legacy static paths and aliases for assignment, exam and content files. Require a signed legacy object inventory, checksum-preserving private copies and provider ACL disposition before rollout. Route assignment and exam downloads by exact teacher/resource identity and protected relative reference, with attachment, no-store and nosniff. Compensate failed writes and preserve prior references until committed. Check linked/eligible content roles against exact class, year and subject. Owner approval is required if another content consumer needs a path outside this scope.
5. Use authenticated Angular Blob retrieval, an attachment-scoped grader error signal and object URL cleanup. Surface assignment download errors through the existing view and clean up subscriptions. Separate authenticated and audit/no-token Angular fixture setup, restore storage and verify expected HTTP and hub calls per case. Keep existing screen appearance and add only narrow runtime ignores.
6. Verify isolated SQL and storage before hosted commands. Run the package test plan, report actual exit codes and close scopes after bounded repairs. Stop before shared schema edits, remote actions, file migrations and runtime credential changes. Evidence from both independent history scanners and runtime gates is required for publication.

### Allowed Files:

- `.gitignore`
- `Masarak.API/Controllers/AuthController.cs`
- `Masarak.API/Controllers/ContentController.cs`
- `Masarak.API/Controllers/DevController.cs`
- `Masarak.API/Controllers/ParentReportsController.cs`
- `Masarak.API/Controllers/SecuredControllers.cs`
- `Masarak.API/Controllers/StudentAcademicController.cs`
- `Masarak.API/Controllers/StudentAssessmentController.cs`
- `Masarak.API/Controllers/TeacherAnalyticsController.cs`
- `Masarak.API/Controllers/TeacherAssessmentController.cs`
- `Masarak.API/Extensions/GlobalExceptionMiddleware.cs`
- `Masarak.API/Hubs/LiveSessionHub.cs`
- `Masarak.API/Masarak.API.csproj`
- `Masarak.API/Program.cs`
- `Masarak.Application/Interfaces/IAssessmentService.cs`
- `Masarak.Application/Interfaces/IContentService.cs`
- `Masarak.Application/Interfaces/IFileStorageService.cs`
- `Masarak.Infrastructure/Services/AI/AiAnalyticsService.cs`
- `Masarak.Infrastructure/Services/AssessmentService.cs`
- `Masarak.Infrastructure/Services/AzureBlobStorageService.cs`
- `Masarak.Infrastructure/Services/ContentService.cs`
- `Masarak.Infrastructure/Services/LocalFileStorageService.cs`
- `Masarak.Infrastructure/Services/SessionService.cs`
- `Masarak.Tests/IntegrationTests/Security/LiveSessionAuthorizationTests.cs`
- `Masarak.Tests/IntegrationTests/Security/PlatformBoundaryTests.cs`
- `Masarak.slnx`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/pages/assessment/assignment-submissions/assignment-submissions.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/pages/assessment/exam-grader/exam-grader.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/pages/assessment/exam-grader/exam-grader.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/services/teacher-assessment.service.ts`
- `MasarkFront/MasarkFront-main/src/app/layouts/dashboard-layout/dashboard-layout.spec.ts`

Use the approved isolated candidate root and fixture settings. Verify the repository-relative Node scanner against its sealed digest before execution. Use an approved outgoing-only repository for the full-ref scan. Require exit 0, all named cases and exact ignore matches. The linked connected and external proofs remain required for release.

### Gate Commands:

- `git diff --check`
- `dotnet sln Masarak.slnx list`
- `dotnet build Masarak.slnx --configuration Release`
- `dotnet test Masarak.Tests/Masarak.Tests.csproj --configuration Release --no-build --logger trx`
- `npm --prefix MasarkFront/MasarkFront-main run build`
- `npm --prefix MasarkFront/MasarkFront-main run test -- --watch=false`
- `node scripts/security/scan-secrets.mjs .`
- `gitleaks dir --redact=100 --exit-code 1 .`
- `gitleaks git --redact=100 --exit-code 1 --log-opts=--all .`
- `trufflehog git file://. --no-verification --fail`
- `git check-ignore --no-index Masarak.API/App_Data/private-assessment/fixture.pdf Masarak.API/wwwroot/uploads/exam-answers/fixture.pdf scripts/ai-workflow/.state/fixture.json`
