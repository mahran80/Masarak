# Shared Contracts and Dependencies

## A — Target entitlement

Resolve the exact student, active class placement, assignment, subject, academic year and current subscription/plan at one UTC instant. Apply each selective restriction independently. An empty required `StudentClassSubjects` or `SubscriptionSubjects` set authorizes zero targets. Use the current eligible subscription with latest `EndDate` and deterministic key tie-breaker. Preserve supported FullClass/FullCurriculum and legacy Monthly behavior.

ENR-02 owns `AcademicSubjectEligibility` with `bool requireLiveClass = false`. Agora token, room and live-session operations pass `true`. Exam discovery, attempt and grade paths reuse the helper with `false`. Attendance and schedule use the flag appropriate to the target operation. PLAT-01 merges SEC room and authorization changes while retaining ENR PerSubject checks in `StudentAcademicController`, `SessionService` and `LiveSessionHub`. ENR-02 closes the empty-set, attendance and roster regressions before EXM-01A.

`SubscriptionAccessService` uses a positive account-access hint. Cap its TTL at `min(10m, EndDate - UtcNow)` and omit expired/nonpositive entries. Treat negative, missing, malformed or unavailable Redis results as SQL fallback and skip new negative writes. Preserve cancellation, fail closed on SQL failure and invalidate supported cache keys after committed access changes. Require zero account-lookup SQL on a valid warm hit, zero Redis-only `500`s with healthy SQL and bounded query counts. Authoritative class, subject, time and plan checks run on protected actions even with a positive account hint.

## B — Parent identity and schedule

Parent route `childId` or `studentId` denotes `StudentUserId`. Check current linkage before report cache access, data reads or mutations. Resolve the domain Student ID explicitly where required. Checkout `childStudentId` follows its own published DTO contract. Verification requires the beneficiary or initiating purchaser with a current link.

ENR-02 builds the existing `ParentWeeklyScheduleDto` inside `ParentReportsController.GetStudentSchedule` after linkage validation. Keep placement and `SectionTeacherDto(SubjectId, TeacherName)` metadata for an empty placed week. Resolve display names from existing subject data or the subject ID. `ISessionService` and `/api/student/schedule` keep their existing contracts.

## C — Academic year

Use canonical start year and the September 1 UTC boundary. Compatibility parsing of supported year ranges belongs at the input seam. Compare resolved class, assignment and academic year before aggregating. Preserve linked-child and historical-access policy after year normalization.

## D — Assessment release and SQL order

`Graded && utcNow >= Exam.EndTime` gates score, key, marks and feedback across `SubmitExamAsync`, result, `GetStudentExamGradesAsync`, parent aggregates, analytics and any consumer-facing `ExamFullyGradedEvent` payload. Before release use status/timing only. A durable grade remains authoritative if notification delivery fails. Keep internal post-commit events restricted to identifiers and necessary state. Recheck release for delivery and projection.

Use `Exam → StudentExam → StudentAnswer` lock order where those rows participate. Lock tracked canonical rows using `WITH (UPDLOCK, ROWLOCK)`, bound lock wait and recheck time and state after acquisition. Clear the tracker **inside** every execution strategy attempt before transaction and reload. Avoid `DbSet.Update(graph)` for lifecycle writes. Reconcile expected SQL `2601`/`2627` races after rollback in a fresh scope. An answer's `Revision` provides answer CAS only. Commit exam auto-close before per-attempt finalization. Select at most 100 ordered due IDs per sweep, with fresh scopes and split loading for multiple collections. Keep projection and notification work after commit.

## E — Placement and Stripe

Use transaction-owned `Masarak:AcademicPlacement` for seat and placement writes. Placement transactions acquire no exam/attempt locks. Exam transactions acquire no placement application lock and perform no placement writes. Keep provider I/O, notifications and projection outside both lock graphs. Under lock use SQL counts and bounded projected no-tracking reads. Clear the tracker within the retry delegate and revalidate current durable state.

Count a held seat while checkout is payable or provider evidence is indeterminate. Create/bind in separate phases with a durable idempotency key and frozen provider inputs. Verify signed webhook input, affirmative paid/completed status, exact durable correlation, amount and currency; require full refund and recurring cancellation where applicable. `Refunded` is terminal. Preserve one durable outcome across browser verification, webhook, worker and admin replay.

## F — SignalR and notifications

Only join allocates a room. Pin generation before authorization awaits, retain a valid exact-instance lease through delivery, and keep lifecycle, grant and group semantics. No send to a replacement room from an obsolete operation. Preserve `UserLeft` string payload and existing Agora fields. Denied requests create zero groups, tokens, attendance or messages. Replayed scheduling and absence processing produce zero duplicate side effects.

## G — Auth and error envelope

Use stable safe responses for `400` validation/signature, `401` unauthenticated, `402 SUBSCRIPTION_REQUIRED`, `403` forbidden, applicable `404`, `409` business/concurrency conflict, `429` auth throttling, and `503` transient contention or provider outage. Placement contention uses `503 PLACEMENT_BUSY` with bounded retry guidance. Exam SQL lock timeout also uses a safe retryable `503`, with its own policy code. Report unexpected failures through safe middleware. `SecuredControllers.cs:171` and other Stripe/error catches use controlled messages and preserve verification caller checks. PLAT applies rate limits to `/api/auth/*` and verifies ordinary valid traffic still succeeds.

## H — Angular scopes and frozen design

| Surface | Contract |
|---|---|
| Subscription HTTP and model | Preserve checked route aliases, typed child selection, review and verification outcomes. `/me` does not expose purchased subject lists or a reliable `PaidReview` flag. |
| `error.interceptor.ts` | ENR-02 `C-014-ENR02` uses a default-off context for feature-owned checkout continuation `401`, suppressing global redirect and duplicate toast for that request and propagating the error. STU-01 `C-014-STU` uses a separate default-off context for recognized placement `404` and `402 SUBSCRIPTION_REQUIRED`. Preserve all unflagged behavior, unrelated errors and the earlier context when adding the later one. |
| Role routes and shared shell | Keep existing registered entries and guards. Scope shared RTL/a11y fixes to C-015. A/B use approved component-local paths. |
| C-016 / BRAND-01 | Freeze `BrandLogoComponent`, logo/favicons, `tailwind.config.js`, `src/styles.css`, `angular.json`, and brand metadata/fonts in `src/index.html`. Keep current shell visuals even during C-015 functional fixes. Every new or changed Plan A/B view uses existing provisional utilities and styles. Add zero new palette values, hardcoded colors or fonts. Require a signed ADR, legal clearance and Visual Design token, typography, RTL and WCAG handoff before unfreezing. |

[Lease register](integration/shared-file-leases.csv) · [Gate register](08_TESTING_AND_ACCEPTANCE_GATES.md) · [Migration plan](integration/MIGRATION-SEQUENCING-PLAN.md)
