# COLLAB-01 EF Core Migration Sequencing and Custody

| Order | Migration | Acceptance |
|---|---|---|
| 1 | `20260712013526_AddProfileFields` | Verify the shared committed baseline on a blank disposable database. Preserve established history. |
| 2 | `20261121000000_AddHybridEnrollment` | Plan C seals the model, designer, migration and snapshot after PLAT-01 and before the ENR-01R handoff. Verify a fresh database and upgrade from ProfileFields, preserved IDs, `rowversion`, unique provider links and one open request per student/year. |
| 3 | `20261203000000_AddExamAnswerRevision` | Ahmed receives C-002 only after C-001 closes and ENR-02 hands off the accepted ENR SHA, head and snapshot hash. Add one `student_answers.Revision bigint NOT NULL DEFAULT 0`. Existing rows start at zero and existing exam/student and attempt/question unique keys survive. |
| 4 | Measurement-verified post-EXM indexes | Reserve the next eligible migration slot immediately after the revision migration. C-003 requires an independently approved exact migration pair, actual execution plans, tested rollout and recovery. |

The schema import and application implementation have separate leases. PLAT-01 fully hands off before Plan A begins. Verify old and new target models from the same SQL provider and require `HasPendingModelChanges() == false` with the warning unsuppressed. Resolve effective startup and design-time SQL before invocation; `Program.cs` can migrate and seed. Use disposable fixture databases for fresh, ProfileFields upgrade and ENR upgrade. Record head, snapshot hash, actual DDL, ordered history and seed preservation.

## Locking and provider contracts

- Placement uses transaction-owned `Masarak:AcademicPlacement`. Exam writes use `Exam → StudentExam → StudentAnswer` ordering. The lock graphs are disjoint. Provider and bus calls happen outside locks.
- Clear EF tracking inside every retry delegate before opening a fresh transaction and reloading. Use tracked scalar changes and bounded reads without `DbSet.Update(graph)`. `StudentExam` lacks an optimistic revision token, so ordered row locks protect its transitions.
- Map placement contention to `503 PLACEMENT_BUSY`. Bound exam row lock waits and map SQL `1222` to a safe retryable `503`. Reconcile expected `2601` and `2627` in fresh scopes.
- `ExamAutoExpireJob` commits exam close separately, selects at most 100 ordered due attempt IDs in a no-tracking query and uses each attempt's own scope and lock sequence. Use `AsSplitQuery()` for overlapping question/answer collections and verify zero future candidates and no graph overwrite.
- Redis failures use the SQL fallback. Cap positive account-cache TTL at `min(10m, EndDate - UtcNow)`, omit negative writes and preserve authoritative target eligibility. The scoped Angular 401 continuation and placement 402/404 rules are defined in [Section H](../07_SHARED_CONTRACTS_AND_DEPENDENCIES.md#h--angular-scopes-and-frozen-design).

## Priority index measurements

| Table | Candidate indexes and proof |
|---|---|
| `student_exams` | Expiry `(Status, ExpiresAt)` with filtered `WHERE [Status] = 'InProgress'` verified against the string enum mapping. Measure `(StudentId, Status, SubmittedAt DESC)` for grades. |
| `hybrid_enrollment_requests` | Seat lookup `(ClassId, HoldUntilUtc)` and due hold `(HoldUntilUtc, RequestId)`, with `ConsumesSeat = 1 AND IsOpen = 1` where the verified query can use the filter. |
| `student_performance` | `(ClassId, SubjectId, AcademicYear)` for class/report reads. Preserve the existing student/subject/year unique projection key. |
| `student_classes` | `(ClassId, IsActive) INCLUDE (StudentId, EnrollmentType)` for occupancy and absence reads. Preserve student/year uniqueness. |

Compare logical reads, query plans, runtime and write costs under representative cardinalities. Capture p95 expiry discovery and finalization for a 200-row due backlog, processed in batches of 100 or fewer. The proposed post-index target is p95 below 1,500 ms per batch on the approved fixture. Pin hardware and seed, investigate misses before promotion, and retain measurements for the independent review.

### Gate Commands:

From the candidate root with EF Core 9 tooling and the run-scoped fixture connection already verified. Each applicable command must exit `0`.

```powershell
dotnet build Masarak.slnx --configuration Release
dotnet ef migrations list --no-connect --project Masarak.Infrastructure/Masarak.Infrastructure.csproj --startup-project Masarak.API/Masarak.API.csproj --context Context --configuration Release --no-build
dotnet ef migrations has-pending-model-changes --project Masarak.Infrastructure/Masarak.Infrastructure.csproj --startup-project Masarak.API/Masarak.API.csproj --context Context --configuration Release --no-build
dotnet ef migrations script 20260712013526_AddProfileFields 20261121000000_AddHybridEnrollment --project Masarak.Infrastructure/Masarak.Infrastructure.csproj --startup-project Masarak.API/Masarak.API.csproj --context Context --configuration Release --no-build
dotnet ef migrations script 20261121000000_AddHybridEnrollment 20261203000000_AddExamAnswerRevision --project Masarak.Infrastructure/Masarak.Infrastructure.csproj --startup-project Masarak.API/Masarak.API.csproj --context Context --configuration Release --no-build
```

Use the approved fixture's startup or migration runner to prove blank-head creation and the seeded stepwise upgrades. Quarantine an ambiguous SQL failure and recreate from the last verified state. For a released schema, prefer compatible application recovery and retain the additive revision and all payment history. Shared-data rollback, restore and migration-history reconciliation require separate owner approval.
