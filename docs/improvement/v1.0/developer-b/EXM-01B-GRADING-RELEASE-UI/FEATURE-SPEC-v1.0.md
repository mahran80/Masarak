# EXM-01B - Exam grading, release and UI

| # | Requirement | Mandatory field | Specification |
|---|---|---|---|
| 01 | `REQ_EXM01B_01` | Task ID | `EXM-01B`, COLLAB-01 Plan B. |
| 02 | `REQ_EXM01B_02` | Feature title | Exam grading, release and functional UI. |
| 03 | `REQ_EXM01B_03` | Version and date | v1.0, 2026-12-03 UTC. |
| 04 | `REQ_EXM01B_04` | Release status | Proposed, pending accepted EXM-01A handoff. Production grading release is held under `EXM-GRD-ENTRY`. All new tests are `PLANNED / NOT EXECUTED`. |
| 05 | `REQ_EXM01B_05` | Accountable owner and plan | Eng. Ahmed Mehran, Plan B, source WP-2, WP-3 and WP-4. |
| 06 | `REQ_EXM01B_06` | Reviewers and affected owners | Plan C parent, QA and entitlement custodians, Developer A for linked-child and ENR compatibility, independent Codex and human owner. |
| 07 | `REQ_EXM01B_07` | Source requirements | [EXM plan](../../../../EXM-01-IMPLEMENTATION-PLAN-v1.0.md), [frontend review](../../specialist-reports/frontend-developer.md), [QA review](../../specialist-reports/qa-e2e-engineer.md), [unit review](../../specialist-reports/unit-test-engineer.md), [UI audit](../../specialist-reports/ui-ux-auditor.md). |
| 08 | `REQ_EXM01B_08` | Baseline | Observed `ai/sequential-setup` at `9133194adcf1c19de1d92ff7fb198cca40228af4`, with local modifications. Implement from the newly sealed accepted EXM-01A digest and EXM migration head. |
| 09 | `REQ_EXM01B_09` | Problem statement | Expiry diverges from submit, pending grades and answer data can leak, Angular draft and attempt workflows lose or misrepresent state, and the teacher grading list passes an exam ID to a grader that requires an attempt ID. |
| 10 | `REQ_EXM01B_10` | Current implementation | `AssessmentService`, `ExamAutoExpireJob`, `StudentExamRepository`, `PerformanceRecalculator`, `AiAnalyticsService`, `SecuredControllers.GetChildGrades` and existing teacher and student components, including `GradingDashboard` and `ExamGrader`. |
| 11 | `REQ_EXM01B_11` | Verified root cause | Expiry omits answer question navigation and grading notification, blank manual work can deadlock review, year keys disagree, and autosave cancellation, zero fallback and unrendered FillInBlank break the client. The grading-list link supplies `exam.examId` for `:studentExamId`. |
| 12 | `REQ_EXM01B_12` | Goal and success metric | One grading transition, expected `5/5` and `8/12` fixtures, zero prerelease disclosures, zero duplicate draft creates, recoverable saves and exact `00:00`. |
| 13 | `REQ_EXM01B_13` | Personas and roles | Teacher author and grader, eligible Student, linked and unlinked Parent API clients, expiry worker and event consumer. |
| 14 | `REQ_EXM01B_14` | Preconditions | Accepted EXM-01A contracts and SQL lock helpers, inherited PLAT private attachment contract, approved assessment decisions, granted leases and INT-GATE-01 fixture readiness. Isolate test SQL and loopback processes. |
| 15 | `REQ_EXM01B_15` | Primary user journey | Reopen and publish one draft, take and submit an exam, review eligible responses, then see the released student result and linked parent aggregate. Package acceptance opens the grader with a real authorized attempt URL and verifies its return link. Production acceptance also requires the natural list-to-attempt journey in `EXM-GRD-ENTRY`. |
| 16 | `REQ_EXM01B_16` | Alternate and negative journeys | Cover lost response, offline save, reload, stale edit, deadline, blank and invalid legacy keys, bad manual marks, unlinked parent and publisher outage. Verify safe denial of foreign attempts and unsafe legacy references. |
| 17 | `REQ_EXM01B_17` | In-scope behavior | Shared finalizer, worker, post-commit event, release projection, year normalization, released-only AI inputs, the listed Angular repairs and connected harness. Include FillInBlank key editing in `question-editor.component.html` and grader return navigation through `RouterLink`. |
| 18 | `REQ_EXM01B_18` | Out-of-scope behavior | `EXM-GRD-ENTRY` owns the grading dashboard list-contract and link correction. The `GradingDashboard` → `ExamGrader` entry using `exam.examId` for `:studentExamId` is held out of release until `EXM-GRD-ENTRY` lands. `grading-dashboard.component.html` and `teacher-assessment.model.ts` stay outside this write set. BRAND-01, new Parent UI, a new upload system, outbox, extra migrations, provider changes and global Playwright changes are separate scopes. |
| 19 | `REQ_EXM01B_19` | Business invariants | Voluntary submit and timed expiry use the same canonical score logic. Blank manual work contributes zero. Only nonblank manual answers require review. A legacy FileUpload answer with a nonblank `FileBlobName` or `FileUrl` counts as nonblank manual work even with null `AnswerText`, subject to safe protected-reference validation. Identical grading replay is idempotent and changed terminal replay conflicts. |
| 20 | `REQ_EXM01B_20` | Authorization and ownership | Owning teacher only for review, authorized owning student for results and a currently linked Parent via exact child User ID with year and target entitlement. Validate exact attempt and answer association before opening the protected attachment. |
| 21 | `REQ_EXM01B_21` | Entitlement and linkage | Apply EXM-01A's target policy to authorized public reads and writes. Expiry can finalize a previously admitted attempt after entitlement loss. |
| 22 | `REQ_EXM01B_22` | API and error contracts | Reuse the submit/result mapper. Before `Graded && utcNow >= Exam.EndTime`, expose status and timing with nullable scores, no answer rows, keys, marks or feedback. Apply the release rule to submit, result, student grades, Parent grades, analytics and user-visible events. Preserve grades envelopes and normalize valid `YYYY-YYYY+1` queries. `PendingAnswerDto.FileUrl` remains the PLAT protected route. |
| 23 | `REQ_EXM01B_23` | UI and navigation | Preserve `/dashboard/teacher/exams` and `/dashboard/teacher/assessment/exams/create`. Reuse `draftId` and restore keys and options. Restore the InProgress attempt, current question index, acknowledged answers and timer on reload. `selectExam()` confirms before discarding an active attempt. Autosave shows an Arabic error or offline banner with «إعادة المحاولة». Support FillInBlank in the editor and student input. Legacy attachment resume shows a saved reference or safe error, and disabled new FileUpload shows the approved explanation. Render receipt, pending and released states and wire grader completion and return navigation. |
| 24 | `REQ_EXM01B_24` | Accessibility and RTL | At `1440x900`, `1280x800`, `768x1024`, `767x800` and `390x844`, verify computed RTL, zero header or horizontal overflow, the 768/767 transition, keyboard reachability and visible focus. Submit, question-editor and bank modals need accessible names, `aria-modal`, focus trap, Escape and focus return. Initial submit focus is the keep-working action. Label controls with linked labels or accessible names. Use `role="alert"` for autosave and grading errors, `aria-live="off"` for timer ticks and in-page Arabic grading completion status. Require zero serious or critical findings from unsuppressed axe. |
| 25 | `REQ_EXM01B_25` | Data model | Reuse attempts, answers and the performance key. Finalize all scores and `Graded` together. Preserve legacy `FileBlobName` and `FileUrl` values through finalization, grading, replay and authorized resume. Exclude invalid legacy associations with sanitized diagnostics and serve valid references through PLAT's protected route. |
| 26 | `REQ_EXM01B_26` | Migration and persisted data | Use accepted EXM-01A migration `20261203000000_AddExamAnswerRevision` over `20261121000000_AddHybridEnrollment`. EXM-01B adds zero schema changes. |
| 27 | `REQ_EXM01B_27` | Concurrency and idempotency | Attempt locks govern transitions. Projection recomputes by existing key and converges to one row under replay. Queue sends only dirty writes in order and reconciles against canonical revision. |
| 28 | `REQ_EXM01B_28` | Time and timezone | Expiry `SubmittedAt` equals the persisted deadline. Release requires `Graded` and `utcNow >= Exam.EndTime`. Parent default switches September 1 UTC. The client uses monotonic elapsed time and renders zero. |
| 29 | `REQ_EXM01B_29` | Integration contracts | Emit the existing `ExamFullyGradedEvent` as an identifier-only internal event after commit and gate user-visible delivery on release. Use canonical class and year and preserve released assignments and their weighted contribution. Authoritative grade reads work with worker and bus paused. |
| 30 | `REQ_EXM01B_30` | Security and secrets | Keep prerelease scores, marks, correctness, feedback and keys out of public reads and newly generated analytics. Recheck target and linkage before cache or provider access. Render results with safe bindings and deny unsafe legacy references. |
| 31 | `REQ_EXM01B_31` | Privacy, retention and logging | Keep only pending scalar edits in identity-scoped session storage. Clear at confirmed terminal state or identity switch. Record the disposition of legacy cache, persisted reports and URLs before release. |
| 32 | `REQ_EXM01B_32` | Performance and reliability | Use batched grade queries, fresh worker scopes, bounded lock waits and dirty-only autosave. Capture query counts and committed results through failures. |
| 33 | `REQ_EXM01B_33` | Compatibility | Keep existing routes and guards, assignment auto-close and protected file retrieval. Accept the valid legacy year alias. Release API and Angular together after the applicable release holds close. |
| 34 | `REQ_EXM01B_34` | Dependencies and sequence | Require EXM-01A handoff, WP-2 backend, WP-3 Angular and WP-4 connected verification. Transfer `student.service.ts` at the accepted SHA to STU-01 with the assessment signatures, dashboard-only method boundary and regression results. Production grading remains held until `EXM-GRD-ENTRY` passes. |
| 35 | `REQ_EXM01B_35` | Shared-file leases | Apply `C-011-EXMB` after the ENR API predecessor to parent, analytics and projection paths, `C-010-EXMB` to assessment paths, `C-017-EXMB` to the isolated connected harness and `C-020-EXMB` to the leased frontend paths. Preserve the PLAT download seam and release `student.service.ts` serially to STU-01. Treat `Context.cs`, the snapshot, `ServiceCollectionExtensions.cs` and `Masarak.slnx` as inherited evidence. [Lease register](../../integration/shared-file-leases.csv). |
| 36 | `REQ_EXM01B_36` | Decisions and architecture deviations | Six source decisions and clock approval remain pending. The proposed in-memory bus delivery gap requires sign-off. [Decisions](../../12_DECISIONS_AND_RELEASE_BLOCKERS.md). |
| 37 | `REQ_EXM01B_37` | Risks and release blockers | P0 risks include prerelease leakage, incomplete rollup, notification loss, retroactive disclosure from cache, unsafe legacy files and timezone provenance. `EXM-GRD-ENTRY` is an open grading release hold owned by Eng. Ahmed Mehran, dependent on EXM-01B and subject to separate human approval. Close it only when a connected test starts at the grading list, selects the intended attempt with deliberately distinct exam and attempt IDs, and reaches and authorizes that exact `studentExamId`. |
| 38 | `REQ_EXM01B_38` | Acceptance and evidence matrix | Execute `T_EXM_13`–`T_EXM_18`, `T_EXM_SQL_04`, `E2E_EXM_01`–`E2E_EXM_04`, `T_EXM_B_UI_01` and every EXM-01A case on the combined candidate. Run connected E2E against real loopback API and disposable SQL at all five viewports in row 24. Require ARIA and RTL evidence, unsuppressed axe, zero browser errors and authorized legacy-download proof for both `FileBlobName` and `FileUrl` fixtures. `E2E_EXM_04` uses a real authorized attempt URL and asserts `RouterLink` return navigation. The separate release gate requires the grading-list entry in row 37. [Gate commands](IMPLEMENTATION-PLAN-v1.0.md#gate-commands), [connected test plan](TEST-PLAN-v1.0.md), [traceability](REQUIREMENT-TEST-TRACEABILITY.csv). |
| 39 | `REQ_EXM01B_39` | Rollout and rollback | Deploy one API/UI candidate after recovery proof, legacy dispositions and closure of applicable release holds. Pause exam workflows if rollback would expose keys. Restore the approved patch baseline and retain the additive column. |
| 40 | `REQ_EXM01B_40` | Required sign-offs and artifact links | Ahmed, Plan C custodians, Developer A, independent Codex and the human owner approve one candidate. [Plan](IMPLEMENTATION-PLAN-v1.0.md), [tests](TEST-PLAN-v1.0.md), [checklist](DELIVERY-CHECKLIST-v1.0.md), [ownership](FILE-OWNERSHIP.csv), [traceability](REQUIREMENT-TEST-TRACEABILITY.csv). |

### Allowed Files:

**MODIFY**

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
- `MasarkFront/MasarkFront-main/src/app/features/student/components/answer-input/answer-input.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/components/exam-timer/exam-timer.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/pages/exams/exams.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/pages/exams/exams.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/student/pages/exam-result/exam-result.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/pages/exam-result/exam-result.component.html`
- `Masarak.Tests.ExamLifecycle/ExamLifecycleFixture.cs`
- `Masarak.Tests.ExamLifecycle/ExamLifecycleTests.cs`
- `Masarak.Tests.ExamLifecycle/ExamLifecycleSqlTests.cs`

**CREATE**

- `Masarak.Tests.ExamLifecycle/ExamLifecycleConnectedTests.cs`
- `MasarkFront/MasarkFront-main/src/app/features/student/services/exam-attempt.store.spec.ts`
- `MasarkFront/MasarkFront-main/tests/exam-lifecycle/playwright.config.ts`
- `MasarkFront/MasarkFront-main/tests/exam-lifecycle/exam-lifecycle.spec.ts`

**DELETE** None.
