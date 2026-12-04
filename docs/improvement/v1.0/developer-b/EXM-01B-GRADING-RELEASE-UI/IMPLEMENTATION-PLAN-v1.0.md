# EXM-01B Implementation Plan v1.0

## ANTIGRAVITY BRIEF

Implement EXM-01B against the accepted EXM-01A SHA and the inherited PLAT private attachment seam. Use the approved EXM decisions, ENR-02 eligibility helper and INT fixture contract. Seal the exact paths below before agy runs.

1. Share deterministic scoring and finalization for submit and expiry. Blank manual responses award zero without review work. A legacy file reference in `FileBlobName` or `FileUrl` constitutes nonblank manual work only through the PLAT validated protected route. Keep owning-teacher authorization, exact attempt/answer association, safe local/Azure lookup and assignment validation. Grade with the applicable `Exam → StudentExam → StudentAnswer` order and lock attempt before answer. Reject active, foreign, out-of-range and changed terminal replay writes.
2. Query due IDs directly through `Context`, deterministically ordered by expiry and ID, projecting at most 100 due attempts per sweep. Commit exam auto-close separately before the attempt loop. For each due attempt use a fresh scope; clear tracking inside the execution strategy delegate, acquire ordered locks and use split queries for Questions plus StudentAnswers. Recheck current state and time, finalize from the committed snapshot, and keep the deadline as `SubmittedAt` on expiry. Bound timer and lock waits, avoid graph updates, and measure sweep p95 on a 200-due-row fixture.
3. Guard submit, results, grades, parent projections and analytics with `Graded && utcNow >= Exam.EndTime`. Recheck link and exact target before cache/read/provider access. Use identifier-only post-commit internal events and gate user delivery. Preserve authoritative reads during broker outage. In `PerformanceRecalculationConsumer`, use `Context` for canonical locked recalculation/upsert, reset empty exam/assignment averages before recalculation, and reconcile `UX_student_performance_Student_Subject_Year` collisions after rollback using fresh state and a bounded retry. Project released inputs without per-student query loops. Leave broader analytics optimization to the measured follow-up.
4. Keep `IExamRepository.cs`, `IStudentExamRepository.cs` and performance repository/entity interfaces read-only. Existing repository method changes are constrained to current signatures. Reuse ENR's `TryAddSingleton(TimeProvider.System)` registration and inject a fixture clock for deadline tests.
5. Reuse `?draftId=` via `ActivatedRoute` and owner detail. Restore saved keys/options and allow FillInBlank key edits in `question-editor.component.html`. Recover current question and canonical attempt on reload, make save ordering explicit with `concatMap` and per-request error recovery, handle lost acknowledgments, guard discard, keep zero monotonic and submit once after pending saves. Render Arabic errors and fallback safely. Add `RouterLink` only to the grader for return navigation. Preserve the protected attachment control and isolate its error from the grading form. For `E2E_EXM_04`, enter `ExamGrader` directly with the seeded authorized `studentExamId` and verify its `RouterLink` back to the grading dashboard.
6. Prove keyboard and named modal contracts, exact five widths, unsafe route denials, zero browser errors and unsuppressed axe. Record protected download and one finalization race. At handoff record the accepted SHA, assessment method signatures and the distinct dashboard method boundary in `student.service.ts`.
7. Carry `EXM-GRD-ENTRY` as a separate, open production release hold for the `GradingDashboard` to `ExamGrader` entry. The pending list currently supplies `examId` while the route and review request expect `studentExamId`. The follow-up begins after accepted EXM-01B handoff and requires its own approved list-to-attempt contract, paths and leases. Keep the dashboard template, pending-list model and route configuration outside this package's write scope. Before production grading release, require the connected grading-list-to-attempt gate on the exact release SHA. Mark the direct-grader and return-link evidence against EXM-01B. Record the open hold at handoff until the separate gate passes and its approvals are recorded. [Release hold](../../12_DECISIONS_AND_RELEASE_BLOCKERS.md#grading-production-release-hold) · [Connected test](TEST-PLAN-v1.0.md#grading-list-release-gate)

### Allowed Files:

- `Masarak.Domain/Entities/StudentExam.cs`
- `Masarak.Application/DTOs/AssessmentDTOs.cs`
- `Masarak.Application/Interfaces/IAssessmentService.cs`
- `Masarak.API/Controllers/StudentAssessmentController.cs`
- `Masarak.API/Controllers/SecuredControllers.cs`
- `Masarak.Infrastructure/Services/AssessmentService.cs`
- `Masarak.Infrastructure/Services/ExamAutoExpireJob.cs`
- `Masarak.Infrastructure/Services/AI/AiAnalyticsService.cs`
- `Masarak.Infrastructure/Persistence/Repositories/StudentExamRepository.cs`
- `Masarak.Infrastructure/Messaging/PerformanceRecalculationConsumer.cs`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/components/teacher-exams/teacher-exams.html`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/pages/assessment/exam-creator/exam-creator.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/pages/assessment/exam-creator/exam-creator.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/pages/assessment/question-editor/question-editor.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/pages/assessment/question-editor/question-editor.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/pages/assessment/exam-grader/exam-grader.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/pages/assessment/exam-grader/exam-grader.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/services/teacher-assessment.service.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/models/student-exam.model.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/services/student.service.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/services/exam-attempt.store.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/services/exam-attempt.store.spec.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/components/answer-input/answer-input.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/components/exam-timer/exam-timer.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/pages/exams/exams.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/pages/exams/exams.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/student/pages/exam-result/exam-result.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/pages/exam-result/exam-result.component.html`
- `Masarak.Tests.ExamLifecycle/ExamLifecycleFixture.cs`
- `Masarak.Tests.ExamLifecycle/ExamLifecycleTests.cs`
- `Masarak.Tests.ExamLifecycle/ExamLifecycleSqlTests.cs`
- `Masarak.Tests.ExamLifecycle/ExamLifecycleConnectedTests.cs`
- `MasarkFront/MasarkFront-main/tests/exam-lifecycle/playwright.config.ts`
- `MasarkFront/MasarkFront-main/tests/exam-lifecycle/exam-lifecycle.spec.ts`

Run from the candidate root with the approved connected host supervised for Playwright. The connected supervisor and direct browser command use one run-owned fixture per invocation. Record exit 0, required native evidence, and every expected case and viewport.

### Gate Commands:

- `git diff --check`
- `dotnet build Masarak.slnx --configuration Release`
- `dotnet test Masarak.slnx --configuration Release --no-build --logger trx`
- `dotnet test Masarak.Tests.ExamLifecycle/Masarak.Tests.ExamLifecycle.csproj --configuration Release --no-build --logger trx`
- `npm --prefix MasarkFront/MasarkFront-main run build`
- `npm --prefix MasarkFront/MasarkFront-main run test -- --watch=false`
- `cd /d MasarkFront\MasarkFront-main && npx --no-install playwright test --config=tests/exam-lifecycle/playwright.config.ts --list`
- `cd /d MasarkFront\MasarkFront-main && npx --no-install playwright test --config=tests/exam-lifecycle/playwright.config.ts --retries=0 --workers=1`
