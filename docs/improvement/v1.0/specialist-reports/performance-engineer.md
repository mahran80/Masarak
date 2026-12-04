# Specialist Investigation Report: Performance Optimization Engineer (`performance-engineer`)

## Invocation & Verification Telemetry

| Field | Value |
|---|---|
| **RoleId** | `performance-engineer` |
| **Display Name** | Performance Optimization Engineer |
| **Engine / CLI** | agy |
| **Model** | `` |
| **Lane** | `implementation` |
| **Access Mode** | `READ_ONLY_EVIDENCE` (`--read-only`) |
| **Loaded SKILL.md** | `.agents/skills/masarak-performance-optimization-engineer/SKILL.md` |
| **Skill SHA-256** | `C5B83D3055915F84761C08707CC15644B0A1874143217D8ED5B5B0BDB39796E5` |
| **Session / Conversation ID** | `d29af966-573f-47fe-9171-9b43a6eac351` |
| **Relay Status** | `completed` (`readOnly=True`, `readOnlyViolation=True`) |
| **Runner (`run-readonly.ps1`) Exit Code** | `1` |
| **Git Tree Diff Before vs After Run** | Unchanged during run: `True` (pre-existing ENR-01 dirty tree causes Runner readOnlyViolation flag even with 0 edits by agent) |
| **Artifact Directory** | `C:\Users\Geny\AppData\Local\Temp\masarak-workflow-20261203-030118-126` |

---

# Masarak Concurrency, Transactions & Performance Investigation Report (COLLAB-01)

> **Mode:** Strictly Read-Only Static & Architectural Analysis (no files modified, no benchmarks or servers executed).  
> **Role:** Performance Optimization Engineer (`masarak-performance-optimization-engineer`)

---

## Executive Summary

| Domain | Critical Findings | Current Risk |
|---|---|---|
| **Plan A Locking (`Masarak:AcademicPlacement`)** | `sp_getapplock` is correctly shared between [HybridEnrollmentService.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L736-L779) and [AcademicService.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AcademicService.cs#L499-L542) with external Stripe calls kept outside the transaction. However, `DbContext` change-tracker mutations leak across `ExecutionStrategy` retries, non-SQL Server fallback uses two *separate* `SemaphoreSlim`s without checking `WaitAsync` return values, and SQL `50001` lock timeouts map to HTTP `500`. | **High** |
| **Plan B Locking (`Exam` / `StudentExam` + CAS `Revision`)** | **Not yet implemented.** [AssessmentService.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs) and [ExamAutoExpireJob.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/ExamAutoExpireJob.cs) run with zero transactions, zero `ExecutionStrategy`, zero row locks, and no `Revision` column on [StudentExam.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Domain/Entities/StudentExam.cs). `DbSet.Update(attempt)` overwrites full entity graphs during concurrent saves/submissions/auto-expiry. | **Critical** |
| **Query & Index Performance** | Multi-way `Include` Cartesian explosions in enrollment/AI context, N+1 loops in class enrollment counts, `BuildSubjectAttendance`, `StudentClassSubjects` checks, and `GenerateParentReportAsync`. Missing critical indexes on `student_exams (Status, ExpiresAt)`, `student_performance (ClassId, ...)`, `student_classes (ClassId, IsActive)`, and `hybrid_enrollment_requests` (`IsOpen`/`HoldUntilUtc` mismatch). | **High** |
| **Caching & Background Jobs** | [SubscriptionAccessService.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/SubscriptionAccessService.cs) crashes on Redis outage (no fallback), bypasses negative cache (`"False"`), and omits `EndDate` checks. [ExamAutoExpireJob.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/ExamAutoExpireJob.cs) mixes `DateTime.UtcNow` against local `DateTime.Now` `ExpiresAt`. **No HybridEnrollment hold-reaper worker is registered** in [Program.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.API/Program.cs#L28-L30). MassTransit runs `UsingInMemory` and events are published *before* `SaveChangesAsync`. | **Critical** |

---

## 1. Transaction Boundary & SQL Server Locking Analysis

### 1.1 Plan A: `sp_getapplock` `"Masarak:AcademicPlacement"`

**Where it is acquired:**
- [HybridEnrollmentService.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L221-L251) (`InitiateHybridCheckoutAsync` Phase 1A reservation)
- [HybridEnrollmentService.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L736-L779) (`ExecuteUnderPlacementLockAsync` → `SettleHybridEnrollmentAsync`, `ExpireFromWebhookAsync`, `ResolveAdminReviewAsync`, `AdminManualActivateHybridAsync`)
- [AcademicService.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AcademicService.cs#L499-L542) (`ExecuteUnderPlacementLockAsync` → `UpdateClassAsync`, `EnrollStudentAsync`, `UnenrollStudentAsync`)

**Observed Locking Mechanics:**
1. Both services use identical lock parameters: `@Resource = 'Masarak:AcademicPlacement'`, `@LockMode = 'Exclusive'`, `@LockOwner = 'Transaction'`, `@LockTimeout = 5000`, throwing SQL error `50001` when `@res < 0`.
2. External Stripe HTTP I/O (`CreateCheckoutSessionAsync`, `GetSessionAsync`, `VerifyRefundAndCancellationAsync`) is explicitly staged **outside** the SQL transaction/applock boundary ([HybridEnrollmentService.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L273-L295), [L616](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L616), [L1040-L1058](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L1040-L1058)), preventing network latency from stalling the placement lock.

**Identified Defects & Bottlenecks in Plan A:**
1. **Global Lock Contention Across Unrelated Grades/Years:** `'Masarak:AcademicPlacement'` is a single cluster-wide mutex. Every checkout start, Stripe webhook settlement/expiration, admin manual activation, and class capacity edit across all grades serializes behind one lock with a `5,000 ms` timeout. (Partitioning by `(GradeId, AcademicYear)` or `ClassId` in canonical ID order is the natural bounded refinement if throughput requires it, though `AdminManualActivateHybridAsync` and `InitiateHybridCheckoutAsync` without `PreferredClassId` evaluate all classes in the student's `GradeId + AcademicYear`, making `Masarak:AcademicPlacement:{GradeId}:{AcademicYear}` the cleanest natural partition key—except `AcademicService.UnenrollStudentAsync` / `UpdateClassAsync` would also need the class's `GradeId` + `AcademicYear`).
2. **Broken Non-SQL Server Fallback (`SemaphoreSlim`):**
   - `HybridEnrollmentService` declares `private static readonly SemaphoreSlim _inMemoryLock = new(1, 1)` ([HybridEnrollmentService.cs#L23](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L23)), whereas `AcademicService` declares a **different** `private static readonly SemaphoreSlim _inMemoryPlacementLock = new(1, 1)` ([AcademicService.cs#L29](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AcademicService.cs#L29)). They do not serialize against each other in non-SQL Server runs.
   - Neither service inspects the `bool` return value of `await _inMemoryLock.WaitAsync(5000, ct)`. On timeout, execution enters the critical section unlocked and `finally { Release(); }` risks `SemaphoreFullException` or releasing another thread's permit.
3. **Unlocked Compensating & Mismatch Writes:**
   - On Stripe session creation failure ([HybridEnrollmentService.cs#L296-L306](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L296-L306)) and currency/amount mismatch ([L638-L670](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L638-L670)), `SaveChangesAsync(ct)` executes **outside** `ExecuteUnderPlacementLockAsync` and without `ExecutionStrategy`. Although `HybridEnrollmentRequest.Version` is configured with `.IsRowVersion()` ([Context.cs#L1055](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Persistence/Context.cs#L1055)), `DbUpdateConcurrencyException` is uncaught and bubbles to [GlobalExceptionMiddleware.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.API/Extensions/GlobalExceptionMiddleware.cs#L41-L53) as HTTP `500`.
4. **Error `50001` HTTP Mapping:** [GlobalExceptionMiddleware.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.API/Extensions/GlobalExceptionMiddleware.cs#L23-L53) catches `InvalidOperationException` (`400`) and `KeyNotFoundException` (`404`), but SQL `THROW 50001` raises `SqlException`, returning `500 Internal Server Error` instead of `409 Conflict` / `503 Service Unavailable`.

---

### 1.2 Plan B: Exam Row Lock Before Attempt Row Lock + CAS `Revision` Column

**Current Codebase Gap Analysis:**
Plan B is **not yet implemented** in [AssessmentService.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs), [ExamAutoExpireJob.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/ExamAutoExpireJob.cs), [StudentExam.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Domain/Entities/StudentExam.cs), or [Context.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Persistence/Context.cs):
- Neither `Exam` nor `StudentExam` defines a `Revision` column or rowversion token.
- `AssessmentService` executes zero explicit transactions (`BeginTransactionAsync`), zero `ExecutionStrategy` wrappers, and zero row locks.
- **Active Concurrency Races Observed:**
  1. `StartExamAttemptAsync` ([AssessmentService.cs#L640-L669](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs#L640-L669)): Concurrent `POST /start` requests both observe `attempt == null` and both insert `StudentExam`, causing the second to fail on `UX_student_exams_Exam_Student` (`500`). It also races with `CloseExamAsync` and `ExamAutoExpireJob` closing the parent `Exam`.
  2. `SaveAnswerAsync` ([AssessmentService.cs#L671-L700](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs#L671-L700)):
     - Concurrent saves for the same `QuestionId` both see `answer == null` and hit `UX_student_answers_Exam_Question`.
     - Calls `_studentExamRepo.UpdateAsync(attempt, ct)` ([StudentExamRepository.cs#L70-L74](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Persistence/Repositories/StudentExamRepository.cs#L70-L74)), which calls `_context.StudentExams.Update(attempt)`—marking the **entire loaded graph** (`StudentExam`, `Exam`, `Questions`, `Student`, `StudentAnswers`) as `Modified`. A concurrent `SubmitExamAsync` or `ExamAutoExpireJob` transitioning `Status` to `Submitted`/`Graded`/`AutoExpired` can be **silently overwritten back to `InProgress`** by a slow `SaveAnswerAsync`!
  3. `SubmitExamAsync` vs `ExamAutoExpireJob` ([AssessmentService.cs#L702-L742](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs#L702-L742) vs [ExamAutoExpireJob.cs#L77-L120](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/ExamAutoExpireJob.cs#L77-L120)): Both check `Status == InProgress` in memory and write independently; `ExamAutoExpireJob` also calls `_studentExamRepo.UpdateAsync(attempt)` (`DbSet.Update`) and **does not publish** `ExamFullyGradedEvent`.
  4. `GradeStudentAnswerAsync` ([AssessmentService.cs#L561-L590](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs#L561-L590)): Concurrent manual grading of two essay questions in the same `StudentExam` loads `StudentAnswer` first and races on `!examAnswers.Any(PendingReview)` and `FinalizeMixedGrading`.

---

### 1.3 Compatibility & Deadlock Prevention Between Plan A and Plan B

1. **Lock Resource Disjointness (Plan A ↔ Plan B):**
   - **Plan A** holds `'Masarak:AcademicPlacement'` and writes to `classes`, `student_classes`, `student_class_subjects`, `hybrid_enrollment_requests`, `subscriptions`, `subscription_subjects`, `payments`, `notifications` (with one read on `sessions` at [HybridEnrollmentService.cs#L1198](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L1198)). It **never** touches `exams`, `questions`, `student_exams`, or `student_answers`.
   - **Plan B** locks `exams` row → `student_exams` row → `student_answers` rows. It **never** acquires `'Masarak:AcademicPlacement'` or locks `student_classes` / `classes` for update.
   - **Verdict:** Plan A and Plan B have **disjoint lock graphs**. No cross-plan deadlock cycle exists as long as neither transaction type nests inside the other and `ExamFullyGradedEvent` / `PerformanceRecalculator` continues to run asynchronously outside the Plan B SQL transaction.
2. **Mandatory Canonical Lock Order Within Plan B (To Prevent Intra-Plan Deadlocks):**
   - Every Plan B write path touching `Exam` and `StudentExam` must strictly enforce **`Exam` row lock (`WITH (UPDLOCK, ROWLOCK)`) → `StudentExam` row lock (`WITH (UPDLOCK, HOLDLOCK, ROWLOCK)`) → `StudentAnswer`**.
   - **Critical Deadlock Trap to Avoid:** `ExamAutoExpireJob` currently runs Step 1 (updating `exams.Status = Closed`) and Step 3 (updating `student_exams.Status = AutoExpired`) in the same method. In Plan B, Step 1 (`Close` expired `exams`) must commit in its own short transaction **before** Step 3, and each Step 3 attempt batch must lock `Exam` (if checked/locked) *before* `StudentExam`. Similarly, `GradeStudentAnswerAsync` currently queries `StudentAnswers` first; under Plan B it must acquire the lock on `StudentExam` (after `Exam` if needed) **before** updating `StudentAnswers` and checking remaining `PendingReview` rows.
   - **CAS `Revision` Column Semantics:** Adding `Revision` (`int`, concurrency token incremented on every state transition) on `StudentExam` protects against lost updates across detached HTTP calls or between `SaveAnswerAsync`, `SubmitExamAsync`, `ExamAutoExpireJob`, and `GradeStudentAnswerAsync` (e.g., `UPDATE student_exams SET ..., Revision = Revision + 1 WHERE StudentExamId = @id AND Revision = @expectedRevision AND Status = @expectedStatus`), returning `0` rows affected → `409 Conflict` (or idempotent read if already in target state) cleanly without holding long locks across file uploads (`_fileStorage.UploadAsync`).

---

### 1.4 EF Core `ExecutionStrategy` Discipline

[Program.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.API/Program.cs#L14-L20) enables `SqlServerRetryingExecutionStrategy` (`maxRetryCount: 3`, `maxRetryDelay: 5s`).
- **Violation 1 (ChangeTracker Pollution on Retry):** In [HybridEnrollmentService.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L221-L251), [L781-L962](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L781-L962), and [L1322-L1479](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L1322-L1479), entities are added/mutated and **multiple** `SaveChangesAsync` calls execute inside `strategy.ExecuteAsync(...)`. If a transient SQL error occurs on a later `SaveChangesAsync` or `CommitAsync`, `SqlServerRetryingExecutionStrategy` re-invokes the delegate on the **same `Context` instance** whose `ChangeTracker` still retains previously `Added` (with newly generated `Guid.NewGuid()` or `SubscriptionId`) or `Modified` entities! Calling `_context.ChangeTracker.Clear()` at the start of every `strategy.ExecuteAsync` delegate and collapsing to a single `SaveChangesAsync` per transaction (using navigation properties so EF orders inserts) is required for safe retries.
- **Violation 2 (Phase 1C Mutation Inside Retry):** In [HybridEnrollmentService.cs#L312-L332](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L312-L332), `reqEntity` and `subscription` tracked from Phase 1A are mutated inside `strategy.ExecuteAsync`; if `CommitAsync` retries, `reqEntity` is already marked `Unchanged` from `SaveChangesAsync` at line 324.
- **Violation 3 (Plan B Missing Strategy):** When adding transactions to `AssessmentService` and `ExamAutoExpireJob`, any `BeginTransactionAsync` *must* be wrapped inside `_context.Database.CreateExecutionStrategy().ExecuteAsync(...)`, with external file uploads (`_fileStorage.UploadAsync`) and MassTransit publishing occurring **outside** the retryable transaction block.

---

## 2. Query Performance, N+1 Risks & Indexing Audit

### 2.1 Enrollment (`HybridEnrollmentService` & `AcademicService`)

| Location | Issue | Impact |
|---|---|---|
| [HybridEnrollmentService.cs#L74-L82](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L74-L82) (`GetCheckoutOptionsAsync`) | 3-way collection `.Include(TeachingAssignments).ThenInclude(Sessions)` + `.Include(StudentClasses)` without `.AsSplitQuery()` or `.AsNoTracking()`. | **Cartesian explosion** (`T × S × E` rows per class) + full `StudentClass` entity materialization just for `.Count`. |
| [HybridEnrollmentService.cs#L382-L386](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L382-L386), [L1115-L1118](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L1115-L1118), [L1347-L1351](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L1347-L1351) | 2-way collection `.Include(TeachingAssignments)` + `.Include(StudentClasses)` inside global `sp_getapplock`. | Inflates lock hold time under `Masarak:AcademicPlacement` by pulling all student enrollment rows instead of SQL `COUNT(*)`. |
| [HybridEnrollmentService.cs#L85-L89](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L85-L89), [L388-L392](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L388-L392), [L1353-L1357](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L1353-L1357) | `activeHolds` groups all open holds across the entire table without filtering `ClassId` to the grade's candidate `classes`. | Unnecessary table/index aggregation across unrelated grades/years. |
| [HybridEnrollmentService.cs#L934-L946](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L934-L946), [L1214-L1220](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L1214-L1220), [L1417-L1423](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L1417-L1423) | Loops over `subjectIds` and runs `await _context.StudentClassSubjects.AnyAsync(...)` per subject inside `sp_getapplock`, even though `StudentClassSubjects` was already `.Include`d. | **N+1** DB round trips while holding the global exclusive placement lock. |
| [AcademicService.cs#L83-L88](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AcademicService.cs#L83-L88), [L190-L195](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AcademicService.cs#L190-L195) | Loops `foreach (var c in classes)` calling `_classRepo.GetEnrollmentCountAsync(c.ClassId)`. | **N+1** count queries per class in grade. |

### 2.2 Attendance & Absences (`AbsentMarkingBackgroundJob` & `AttendanceService`)

| Location | Issue | Impact |
|---|---|---|
| [AbsentMarkingBackgroundJob.cs#L65-L75](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AbsentMarkingBackgroundJob.cs#L65-L75) | Queries `Status != Cancelled && Status != Completed` with `.Include(Class).ThenInclude(StudentClasses).ThenInclude(Student)` **without** a SQL `ScheduledAt` filter; filters `ScheduledAt.AddMinutes(DurationMinutes).Add(GracePeriod) < now` **in memory**. | Loads **every future scheduled session for the entire year** and all enrolled `Student` graphs every 5 minutes; prevents seek on `IX_sessions_Status_ScheduledAt`. |
| [AbsentMarkingBackgroundJob.cs#L81-L122](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AbsentMarkingBackgroundJob.cs#L81-L122) | Per-session `GetStudentsWithoutAttendanceAsync` + `BulkAddAbsentAsync` (`SaveChangesAsync` per session). Also ignores `EnrollmentType.PerSubject` (`StudentClassSubjects`). | **N+1** round trips per expired session + erroneously marks `PerSubject` students absent for non-enrolled subjects. |
| [AttendanceService.cs#L192-L230](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AttendanceService.cs#L192-L230) (`BuildSubjectAttendance`) | Loops over `teachingAssignments`, calling `_context.Subjects.FindAsync` (already included by `TeachingAssignmentRepository.GetByClassIdAsync`), `_sessionRepo.GetByTeachingAssignmentIdAsync` (loads full `Session` rows just for `.Count`), and `_attendanceRepo.GetByStudentAndSubjectAsync` (loads full `Attendance` + `Session` + `TeachingAssignment` rows just to count statuses). | **2N+1 queries** per student/parent attendance view; materializes full entity graphs for simple counts. |

### 2.3 Exam Auto-Expire Batch (`ExamAutoExpireJob` & `StudentExamRepository`)

| Location | Issue | Impact |
|---|---|---|
| [StudentExamRepository.cs#L44-L52](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Persistence/Repositories/StudentExamRepository.cs#L44-L52) (`GetExpiredInProgressAsync`) | `.Include(se => se.Exam).ThenInclude(e => e.Questions)` + `.Include(se => se.StudentAnswers)` with **no `.Take(batchSize)`** and **no `.AsSplitQuery()`**. | Unbounded memory/Cartesian load (`Attempts × Questions × Answers`) when a large exam expires simultaneously. |
| [ExamAutoExpireJob.cs#L56-L74](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/ExamAutoExpireJob.cs#L56-L74) | `expiredParentExams` and `expiredAssignments` are unmaterialized `IQueryable`s enumerated in `foreach` and re-queried via `.Any()` at line 71. | **4 queries** instead of 2 (or 2 `ExecuteUpdateAsync` statements). |
| [ExamAutoExpireJob.cs#L117](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/ExamAutoExpireJob.cs#L117) | Calls `await studentExamRepo.UpdateAsync(attempt, ct)` inside `foreach` (`_context.StudentExams.Update(attempt)`). | **N+1** updates + marks entire loaded `Exam` and `Questions` graph as `Modified`, issuing redundant `UPDATE`s on `exams` and `questions`. |

### 2.4 Parent/Student Grades & Performance Aggregation

| Location | Issue | Impact |
|---|---|---|
| [AssessmentService.cs#L90-L95](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs#L90-L95), [L766-L783](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs#L766-L783) | `GetStudentIdAsync` runs an extra query on almost every student method; `GetStudentExamGradesAsync` loads full `Exam` + `TeachingAssignment` + `Subject` entities without `.AsNoTracking()` or projection. | Unnecessary tracking overhead and payload transfer (`Instructions` `nvarchar(max)`). |
| [PerformanceRecalculationConsumer.cs#L15-L56](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Messaging/PerformanceRecalculationConsumer.cs#L15-L56) & [StudentPerformanceRepository.cs#L40-L65](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Persistence/Repositories/StudentPerformanceRepository.cs#L40-L65) | Loads all graded `StudentExams` and `Submissions` without filtering by `AcademicYear` or `ClassId`; queries `StudentPerformances` twice (once in `RecalculateForStudentAsync`, again in `UpsertAsync`); hardcodes `"2026-2027"` while the rest of the platform uses `int` year strings like `"2026"`. | Extra round trip + academic-year key mismatch (`"2026-2027"` vs `"2026"`) so `GetStudentPerformanceAsync` / `AiAnalyticsService` may not find recalculated rows! |
| [AiAnalyticsService.cs#L137-L233](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AI/AiAnalyticsService.cs#L137-L233) (`GenerateParentReportAsync`) | Per-subject loop executes DB queries, invokes `GenerateWeaknessAnalysisAsync` (which calls `BuildStudentSubjectContextAsync` + external AI API), then calls `BuildStudentSubjectContextAsync` **a second time** (3-way collection join without split query), then calls external AI API again. | Severe **N+1 DB + N×2 sequential LLM latency** inside an HTTP request. |
| [AiAnalyticsService.cs#L125-L131](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AI/AiAnalyticsService.cs#L125-L131), [L408-L424](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AI/AiAnalyticsService.cs#L408-L424) | `GetParentReportAsync` uses `r.Payload.Contains(reportMonth)` (`LIKE '%...%'` on `nvarchar(max)`); `GetGradeHeatmapAsync` queries `StudentPerformances` per class in a loop. | Table/index scan on `Payload` + **N+1** per class. |

### 2.5 Indexing Audit ([Context.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Persistence/Context.cs))

| Table / Entity | Existing Indexes Observed in `Context.cs` | Missing / Mismatched Indexes & Recommendation |
|---|---|---|
| `student_classes` (`StudentClass`) | `UX_student_classes_Student_Year` `(StudentId, AcademicYear)`; EF convention FK index on `ClassId` | **Missing:** Filtered/covering index `(ClassId, IsActive) INCLUDE (StudentId, EnrollmentType)` for `GetEnrollmentCountAsync`, `GetByClassIdAsync`, and `AbsentMarkingBackgroundJob`. |
| `hybrid_enrollment_requests` (`HybridEnrollmentRequest`) | `UX_..._Student_Year_Open` `(StudentId, AcademicYear) WHERE [IsOpen] = 1`; `UX_..._SubscriptionId`; `UX_..._StripeSessionId`; `IX_..._Class_ConsumesSeat_State` `(ClassId, ConsumesSeat, State)` | **Mismatch:** Capacity hold queries filter `(ConsumesSeat, IsOpen, ClassId, HoldUntilUtc)`, *not* `State`. Replace/supplement with filtered index `(ClassId, HoldUntilUtc) WHERE [ConsumesSeat] = 1 AND [IsOpen] = 1`. Also add index `(UpdatedAtUtc DESC)` or `(State, UpdatedAtUtc DESC)` for admin paging. |
| `student_exams` (`StudentExam`) | `UX_student_exams_Exam_Student` `(ExamId, StudentId)`; EF convention FK index on `StudentId` | **Missing (Critical):** Filtered index `(ExpiresAt) INCLUDE (ExamId, StudentId) WHERE [Status] = 'InProgress'` for `GetExpiredInProgressAsync` (currently full scan). **Missing:** Filtered index `(HasPendingManualGrading) WHERE [HasPendingManualGrading] = 1` for teacher pending dashboard; `(StudentId, Status, SubmittedAt DESC)` for `GetStudentExamGradesAsync`. |
| `student_answers` (`StudentAnswer`) | `UX_student_answers_Exam_Question` `(StudentExamId, QuestionId)`; `IX_student_answers_GradingStatus` `WHERE [GradingStatus] = 'PendingReview'`; EF FK index on `QuestionId` | `UX_student_answers_Exam_Question` covers per-attempt lookups; consider `INCLUDE (MarksAwarded, GradingStatus)` on `(StudentExamId)` if needed for large exams. |
| `student_performance` (`StudentPerformance`) | `UX_student_performance_Student_Subject_Year` `(StudentId, SubjectId, AcademicYear)`; EF FK index on `SubjectId` | **Missing (Critical):** `ClassId` has **no FK and no index at all** ([Context.cs#L594-L620](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Persistence/Context.cs#L594-L620)). `GetByClassAndSubjectAsync`, `GetClassAnalyticsAsync`, and `GetGradeHeatmapAsync` perform full table scans. Add `(ClassId, SubjectId, AcademicYear)` (and `(StudentId, AcademicYear)` is already prefix-covered by the unique index). |
| `attendance` (`Attendance`) | `UX_attendance_Session_Student` `(SessionId, StudentUserId)`; EF FK index on `StudentUserId` | **Recommended:** `(StudentUserId, SessionId) INCLUDE (Status)` to avoid key lookups during `GetByStudentAndSubjectAsync`. |

---

## 3. Caching & Background Job Reliability

### 3.1 `SubscriptionAccessService` & Caching ([SubscriptionAccessService.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/SubscriptionAccessService.cs))

1. **No Redis Failure Fallback (Single Point of Failure):**
   - When `ConnectionStrings:Redis` is configured, [SubscriptionAccessMiddleware.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.API/Extensions/SubscriptionAccessMiddleware.cs#L93) invokes `HasActiveSubscriptionAsync` on **every** authenticated student API request. Neither `GetStringAsync` nor `SetStringAsync` has `try/catch` around Redis I/O—a Redis outage or timeout fails every student request with `500` instead of degrading to SQL Server.
2. **Broken Negative Caching:**
   - Line 34 caches `hasActive.ToString()` (`"False"` or `"True"`) for 10 minutes, **but line 24 checks `&& isActive`**! Thus `"False"` is written to Redis on every request for an unsubscribed student, read back on the next request, ignored, and hits SQL Server anyway.
3. **Stale Positive Cache & Missing `EndDate` Check:**
   - [SubscriptionRepository.cs#L25-L33](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Persistence/Repositories/SubscriptionRepository.cs#L25-L33) (`GetActiveByUserIdAsync`) checks `s.Status == SubscriptionStatus.Active` without checking `s.EndDate >= DateTime.UtcNow`.
   - Furthermore, [SubscriptionExpiryJob.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/SubscriptionExpiryJob.cs) is **not registered** in [Program.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.API/Program.cs#L28-L30), so expired subscriptions remain `Active` in SQL and cached as `True` indefinitely. Even if registered, a 10-minute fixed TTL (`CacheDuration`) should be capped by `Min(10 min, activeSub.EndDate - UtcNow)`.
4. **Process-Local Fallback in Dev/Empty Config:** [appsettings.json](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.API/appsettings.json#L4) has `"Redis": ""`, causing [ServiceCollectionExtensions.cs#L166](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.API/Extensions/ServiceCollectionExtensions.cs#L166) to register `AddDistributedMemoryCache()`. Multi-instance deployments without Redis configured will experience cross-instance cache incoherency.

### 3.2 `ExamAutoExpireJob` ([ExamAutoExpireJob.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/ExamAutoExpireJob.cs))

- **Clock Mismatch Bug (`UtcNow` vs `DateTime.Now`):** [StudentExam.Begin](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Domain/Entities/StudentExam.cs#L39) sets `ExpiresAt = DateTime.Now.AddMinutes(durationMinutes)` (local time) and [ExamTimerEnforcer.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Domain/Services/ExamTimerEnforcer.cs#L15) checks `DateTime.Now < attempt.ExpiresAt`, whereas `ExamAutoExpireJob` queries `se.ExpiresAt <= DateTime.UtcNow`. In UTC+2, expired attempts wait 2 extra hours before auto-submission; in negative UTC offsets, active attempts would be prematurely auto-expired!
- **No Distributed Leader Lock / Concurrency Guard:** Runs on a 5-minute `Task.Delay` in every instance; multiple replicas race on the same `StudentExam` rows.
- **Missing Event Dispatch & Per-Item Isolation:** Does not publish `ExamFullyGradedEvent` (line 119 `// Future`), leaving `StudentPerformance` stale after auto-expiry; a single exception aborts the remaining attempts in the sweep.
- **Manual-Grading Detection Discrepancy:** Line 93-104 checks `attempt.StudentAnswers` instead of `attempt.Exam.Questions.Any(q => !q.IsAutoGraded)`. If a student left all essay questions unanswered, `ExamAutoExpireJob` marks the attempt `Graded` with `HasPendingManualGrading = false`, whereas `SubmitExamAsync` ([AssessmentService.cs#L714](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs#L714)) marks it `Submitted` with `HasPendingManualGrading = true`.

### 3.3 `HybridEnrollment` Worker (Missing Active Hold Reaper)

- **No `HybridEnrollment` background worker exists or is registered** in [Program.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.API/Program.cs#L28-L30).
- **Operational Impact:** While seat-count queries exclude holds with `HoldUntilUtc <= now`, expired rows stay `IsOpen = true`, `ConsumesSeat = true`, and `State = AwaitingPayment / CreatingCheckout` if Stripe's `checkout.session.expired` webhook is missed or fails.
- Because `UX_hybrid_enrollment_requests_Student_Year_Open` enforces one `IsOpen = 1` row per `(StudentId, AcademicYear)` and `ExecuteReservationUnderLockAsync` ([HybridEnrollmentService.cs#L353-L378](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/HybridEnrollmentService.cs#L353-L378)) rejects non-matching packages with `409 CHECKOUT_IN_PROGRESS` **without checking `HoldUntilUtc > UtcNow`**, students whose checkout hold timed out are **permanently blocked** from initiating a new checkout with different subjects/plan/section, and their `Subscription` remains `Pending` indefinitely.
- Any introduced hold-reaper worker must poll in bounded batches (`TOP N`), acquire `sp_getapplock 'Masarak:AcademicPlacement'` for DB transitions, and call `StripeService.ExpireSessionAsync` outside the DB transaction/lock.

### 3.4 `AbsentMarkingBackgroundJob` ([AbsentMarkingBackgroundJob.cs](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AbsentMarkingBackgroundJob.cs))

- **Non-Atomic Split Persistence:** Calls `BulkAddAbsentAsync` (`SaveChangesAsync`) inside the per-session loop (line 109), while `session.Complete()` is only persisted in a single `SaveChangesAsync` at line 124 after the loop. A crash or failure leaves `Absent` rows committed while `Session.Status` remains `Scheduled`/`Live`.
- **Race with `RecordAttendanceAsync`:** Check-then-insert (`GetStudentsWithoutAttendanceAsync` → `BulkAddAbsentAsync`) across multiple replicas or near the join-window cutoff can collide on `UX_attendance_Session_Student` (`SqlException` 2601/2627).
- **PerSubject False Absences:** Marks all active `StudentClasses` in `session.Class` absent without filtering `EnrollmentType.PerSubject` students by `StudentClassSubjects` for `session.TeachingAssignment.SubjectId`.

### 3.5 MassTransit `UsingInMemory` Non-Durability & Out-of-Order Publishing Risk

- [Program.cs#L61-L64](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.API/Program.cs#L61-L64) configures `x.UsingInMemory(...)` and [Masarak.API.csproj](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.API/Masarak.API.csproj) has only `MassTransit 8.3.3` (no `MassTransit.RabbitMQ` or EF Core Transactional Outbox package).
- **Three Concrete Failure Modes:**
  1. **RAM-Only Queue Loss:** Process restarts, crashes, or deployments drop all queued `ExamFullyGradedEvent`, `AssignmentGradedEvent`, `PerformanceRecalculatedEvent`, `AlertCreatedEvent`, `ParentReportReadyEvent`, and Phase 6 notification events—leaving `StudentPerformance` and notification inboxes permanently inconsistent.
  2. **Pre-Commit Publish Race (Active Bug):** Both [GradeStudentAnswerAsync](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs#L582-L589) and [SubmitExamAsync](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/Masarak.Infrastructure/Services/AssessmentService.cs#L728-L740) call `await _publishEndpoint.Publish(new ExamFullyGradedEvent(...))` **before** `SaveChangesAsync` / `UpdateAsync`! With `UsingInMemory`, `ExamGradedConsumer` executes immediately on a thread-pool thread and queries `StudentExams` in SQL Server *before* the grade/status is committed, reading stale state.
  3. **Duplicate Consumer Upsert Race:** `PerformanceRecalculator` → `StudentPerformanceRepository.UpsertAsync` uses check-then-insert without handling `UX_student_performance_Student_Subject_Year` collisions when two graded events for the same `(StudentId, SubjectId)` run concurrently.

---

## 4. Measurable Concurrency & Latency Acceptance Tests

All acceptance tests below run strictly against isolated `localhost` loopback API + local SQL Server `MasarakDB` (with EF Core `Database.Command` logging enabled and ≥30 warm samples for latency percentiles).

### 4.1 Plan A Concurrency & Retry Acceptance Suite (`HybridEnrollment` + `AcademicService`)

| Test ID | Scenario & Workload | Pass / Fail Acceptance Gate |
|---|---|---|
| **PERF-ACC-A1** | **Last-Seat Contention:** Class `MaxCapacity = 2`, 1 existing active student; fire 20 concurrent `POST /api/subscriptions/checkout` (PerSubject) + 2 concurrent `EnrollStudentAsync` calls. | Exactly `1` seat reserved/enrolled; remaining requests receive `202 Accepted` (`AdminReview`) or `409 CAPACITY_EXCEEDED`; `ActiveStudentClasses + OpenSeatHolds <= 2`; **0** SQL deadlocks (error 1205); **0** HTTP `500`. |
| **PERF-ACC-A2** | **Dual-Settlement Idempotency:** Fire 10 concurrent `POST /api/subscriptions/webhook` (`checkout.session.completed`) + `POST /api/subscriptions/verify` requests for the same `StripeSessionId`. | Exactly `1` `Subscription (Active)`, `1` `Payment (Completed)`, `1` `StudentClass`; all calls succeed idempotently; **0** `UX_student_classes_Student_Year` or `UX_hybrid_enrollment_requests_...` errors. |
| **PERF-ACC-A3** | **`ExecutionStrategy` & Applock Timeout Discipline:** Simulate a 6s lock hold on `Masarak:AcademicPlacement` during checkout and a transient SQL failure before commit. | Lock timeout returns deterministic `409`/`503` (not `500`); transient retry leaves **0** duplicate `HybridEnrollmentRequest` or `Subscription` rows from `ChangeTracker` retention. |

### 4.2 Plan B Concurrency & Cross-Plan Deadlock Suite (`Assessment` + `ExamAutoExpireJob`)

| Test ID | Scenario & Workload | Pass / Fail Acceptance Gate |
|---|---|---|
| **PERF-ACC-B1** | **Submit vs. Auto-Expire Race:** Seed 100 `InProgress` `StudentExam` rows at `ExpiresAt <= UtcNow`; run `ExamAutoExpireJob` concurrently with 100 parallel `POST /api/student/assessment/student-exams/{id}/submit` requests. | **0** SQL deadlocks (error 1205); **0** HTTP `500`; every attempt terminates in exactly one state (`Graded`/`Submitted` or `AutoExpired`); CAS `Revision` conflicts return deterministic `409`; `ExamFullyGradedEvent` emitted once per fully auto-graded attempt. |
| **PERF-ACC-B2** | **Concurrent `SaveAnswer` + `SubmitExam`:** Fire 10 parallel `POST .../answers` (including duplicate `QuestionId` bursts) overlapping with `POST .../submit`. | **0** `UX_student_answers_Exam_Question` unique-key exceptions (`500`); **0** status reversions from `Submitted`/`Graded` back to `InProgress`. |
| **PERF-ACC-B3** | **Concurrent Manual Grading (`GradeStudentAnswer`):** Grade 2 `PendingReview` answers for the same `StudentExam` simultaneously in 2 parallel requests across 20 attempts. | `FinalizeMixedGrading` sets `TotalManualScore = q1 + q2` on 100% of attempts (0 lost updates); `ExamFullyGradedEvent` emitted **after** DB commit. |
| **PERF-ACC-B4** | **Cross-Plan Deadlock Isolation:** Run Plan A burst (20 concurrent checkouts/settlements) + Plan B burst (50 concurrent exam starts/answers/submits + `ExamAutoExpireJob`) for 60 seconds. | SQL Server `Deadlocks/sec == 0`; Plan B p95 latency delta vs. isolated Plan B baseline `< 10%`. |

### 4.3 Query, Caching & Background Job Latency Acceptance Suite (≥30 Warm Samples)

| Test ID | Target Workflow & Dataset | Pass / Fail Acceptance Gate |
|---|---|---|
| **PERF-ACC-Q1** | **Checkout Options (`GET /api/subscriptions/checkout/options`):** 10 classes × 6 subjects × 30 students × 20 sessions per assignment (30 warm samples). | SQL queries per request `<= 4` (no N+1, no 3-way Cartesian row explosion); **p95 < 150 ms**. |
| **PERF-ACC-Q2** | **Subscription Middleware (`HasActiveSubscriptionAsync`):** 100 warm requests for (a) active student, (b) unsubscribed student, (c) Redis stopped/unreachable. | (a) & (b): **0 SQL queries** on cache hit, **p95 < 20 ms**; (c): **0 HTTP 500s** (graceful SQL fallback returning `200`/`402`, **p95 < 100 ms**). |
| **PERF-ACC-Q3** | **Attendance Aggregation & `AbsentMarkingBackgroundJob`:** 500 sessions (450 future/completed, 50 newly expired × 30 students) + 30 warm `GET /api/student/attendance` calls. | Job loads **0** future sessions; PerSubject students not falsely marked absent; job completes `< 1,000 ms`; `GET /api/student/attendance` uses `<= 4` SQL queries with **p95 < 120 ms**. |
| **PERF-ACC-Q4** | **`ExamAutoExpireJob` Sweep:** 5,000 `StudentExam` rows with 200 expired `InProgress` attempts (30 questions each). | Execution plan uses Index Seek on `(Status, ExpiresAt)` (0 table/clustered scans); bounded batch (`<= 100`/batch) completes `< 1,500 ms`; consistent UTC `ExpiresAt` timing verified. |
| **PERF-ACC-Q5** | **Grades & Class Performance Aggregation:** 1,000 `student_performance` rows across 10 classes × 5 subjects; 30 warm calls to `GetStudentPerformanceAsync`, `GetStudentExamGradesAsync`, and `GetClassPerformanceReportAsync`. | `GetClassPerformanceReportAsync` uses Index Seek on `(ClassId, SubjectId, AcademicYear)`; **p95 < 100 ms**; `PerformanceRecalculator` `AcademicYear` key matches query year (`"2026"` vs `"2026-2027"` reconciled). |