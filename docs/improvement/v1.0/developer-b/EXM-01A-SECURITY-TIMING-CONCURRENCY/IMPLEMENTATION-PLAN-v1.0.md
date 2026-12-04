# EXM-01A Implementation Plan v1.0

## ANTIGRAVITY BRIEF

Implement the backend assessment lifecycle as Eng. Ahmed Mehran against the accepted ENR-02 handoff and the sealed ENR migration snapshot. Verify the inherited PLAT private download contract and the ENR registration of `TimeProvider.System`.

1. Use ENR-02 `AcademicSubjectEligibility` with `requireLiveClass: false` on assessment operations. Apply nested exam/question, assigned teacher and student attempt ownership checks at actual entry points. Keep teacher draft detail owner-scoped. Support offset-bearing timestamps, canonical UTC, half-open entry/write windows and immutable per-attempt expiry. Freeze definition fields after the first attempt, keep one attempt per key and preserve early-close continuation.
2. Use direct `Context` queries in `AssessmentService` for ordered lock acquisition. `IExamRepository.cs` and `IStudentExamRepository.cs` remain outside the write set; repositories may adjust existing interface method bodies. Inside every SQL execution-strategy delegate clear tracking before beginning the transaction, then acquire `WITH (UPDLOCK, ROWLOCK)` in global exam/attempt/answer order. Bound SQL lock wait and restore session timeout settings before returning a pooled connection. Map `1222` to retryable `503`; on expected `2601`/`2627` roll back and re-read canonical state in a fresh scope. Keep one tracked change set and save for the mutation. Eliminate graph overwrites from the affected flow.
3. Implement 64-bit revision compare-and-swap with lossless strings in API JSON. Clearing advances the revision and keeps the canonical answer row. Return safe conflicts, avoid scoring losing writes, and recheck time after locks. Keep submit retries terminal and idempotent. Apply the EXM-D2 receipt/grade/event safeguards in A so an isolated runtime has no early key or score exposure through these routes.
4. Keep the assignment workflow from PLAT. Reject non-null multipart exam files and FileUpload creation, bank copy and publication. Preserve protected authorized legacy retrieval. Compare imported `Masarak.Tests` call sites before freeze. Retain compatible overloads and default trailing DTO parameters where appropriate. If a legacy expectation conflicts with approved behavior and its test lies outside the lease, report it for a separate disposition. Reuse ENR's `TryAddSingleton(TimeProvider.System)` registration.
5. Scaffold revision-only migration and verify actual upgrade and legacy revision zero. Wire the one EXM test project and run backend gates. Hand off raw safe schemas and code boundaries to EXM-01B with scope hashes, exact results and outstanding cases.

### Allowed Files:

- `Masarak.Domain/Entities/Exam.cs`
- `Masarak.Domain/Entities/StudentExam.cs`
- `Masarak.Domain/Entities/StudentAnswer.cs`
- `Masarak.Domain/Services/ExamTimerEnforcer.cs`
- `Masarak.Application/DTOs/AssessmentDTOs.cs`
- `Masarak.Application/Interfaces/IAssessmentService.cs`
- `Masarak.API/Controllers/TeacherAssessmentController.cs`
- `Masarak.API/Controllers/StudentAssessmentController.cs`
- `Masarak.Infrastructure/Services/AssessmentService.cs`
- `Masarak.Infrastructure/Persistence/Repositories/ExamRepository.cs`
- `Masarak.Infrastructure/Persistence/Repositories/StudentExamRepository.cs`
- `Masarak.Infrastructure/Persistence/Context.cs`
- `Masarak.Infrastructure/Persistence/Migrations/ContextModelSnapshot.cs`
- `Masarak.Infrastructure/Persistence/Migrations/20261203000000_AddExamAnswerRevision.cs`
- `Masarak.Infrastructure/Persistence/Migrations/20261203000000_AddExamAnswerRevision.Designer.cs`
- `Masarak.slnx`
- `Masarak.Tests.ExamLifecycle/Masarak.Tests.ExamLifecycle.csproj`
- `Masarak.Tests.ExamLifecycle/ExamLifecycleFixture.cs`
- `Masarak.Tests.ExamLifecycle/ExamLifecycleTests.cs`
- `Masarak.Tests.ExamLifecycle/ExamLifecycleSqlTests.cs`

Run from the candidate root. Require every exit 0, accurate migration parity and every A backend ID. Full release requires B and connected evidence.

### Gate Commands:

- `git diff --check`
- `dotnet build Masarak.slnx --configuration Release`
- `dotnet test Masarak.Tests.ExamLifecycle/Masarak.Tests.ExamLifecycle.csproj --configuration Release --no-build --logger trx`
- `dotnet test Masarak.Tests/Masarak.Tests.csproj --configuration Release --no-build --logger trx`
- `dotnet ef migrations has-pending-model-changes --project Masarak.Infrastructure/Masarak.Infrastructure.csproj --startup-project Masarak.API/Masarak.API.csproj --context Context --configuration Release --no-build`
- `dotnet ef migrations script 20261121000000_AddHybridEnrollment 20261203000000_AddExamAnswerRevision --project Masarak.Infrastructure/Masarak.Infrastructure.csproj --startup-project Masarak.API/Masarak.API.csproj --context Context --configuration Release --no-build`
