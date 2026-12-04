# Decisions and Release Blockers

All decisions below await the applicable founder sign-off. Record decision, approvers, scope, SHA, verification and fallback in the ADR.

| Blocker | Owner | Required closure |
|---|---|---|
| `ENR-R1` | Developer A, ENR-01R | Payable or indeterminate checkout retains its seat. Verify final-seat race and authoritative expiry. |
| `ENR-R2` | Developer A, ENR-01R | Correlated `PaidReview` proof, full verified refund, recurring cancellation where applicable and terminal `Refunded`. |
| `ENR-R3` | Developer A, ENR-01R | Require affirmative payment completion, amount/currency and beneficiary or original purchaser plus current link. Remove or make unreachable any verification entry using `callerUserId: 0`. |
| `ENR-R4` | Developer A, ENR-02 | Empty required subject sets deny every target. Prove class/subject intersection for session, token, room, whiteboard, attendance and rosters. ENR-01R may hand off into ENR-02 on the isolated line. Shared feature release and EXM-01A require ENR-02 closure. |
| `SEC-WB` | PLAT provenance, ENR-02 closure | Preserve sealed room safeguards and prove `T_SEC_ROOM_10`-`12` on the combined SHA. |
| `PLAT-STARTUP` | Plan C, PLAT-01 | Import SEC-01A/B from the reviewed publication line. Reject invalid JWT startup, and prove no predictable seed credential or unapproved privileged account. |
| `PLAT-AUTH` / `PLAT-DEV` | Plan C, PLAT-01 | Public role allowlist, bounded `/api/auth/*` rate limiting, and Development-only authorized Dev actions. |
| `PLAT-ERR` | Plan C, PLAT-01 | Safe ParentReports envelopes and `SecuredControllers.cs:171` Stripe sanitization, with the ENR verification caller and linkage checks preserved. |
| `PLAT-UPLOAD` / `PLAT-CONTENT` | Plan C, PLAT-01 | Verified private cutover for assignments, exam answers and `content-documents`. Inventory local and Azure legacy locations, close static/public delivery and validate type, size and signature before private storage. Authorize content delivery by exact role and target. Keep public avatars on their approved path. Require INT Stage-1 `T_PLAT_UPL_UI_01` before upload/storage cutover promotion. |
| `PLAT-ANALYTICS` | Plan C with Ahmed | Verify teacher assignment, parent linkage and target scope before cache, read or provider call. Require closure across the PLAT boundary and EXM-01B release projections before affected workflows release. |
| `EXM-FILE` | Plan C and Ahmed | Approve legacy inventory and access before enabling affected workflows. Preserve the assignment-submission workflow strictly after PLAT-01 private storage cutover. Legacy exam review uses protected downloads for recoverable file references, with ambiguous legacy files held for disposition. |
| `EXM-GRD-ENTRY` | Eng. Ahmed Mehran | **High · OPEN.** Blocks production grading release until the connected `GradingDashboard` to `ExamGrader` gate proves navigation to the selected `studentExamId` on the release candidate. [Closure criteria](#grading-production-release-hold) |
| `BRAND-01` | Both founders | Holds P14 and brand rollout. Approved bounded A/B functional delivery proceeds with provisional styling. Freeze global CSS, typography, palette, `index.html` brand metadata, `angular.json`, `BrandLogoComponent` and logo assets. Signed direction/logo ADR, legal clearance and Visual Design handoff unlock C-016 after approval. |
| Shell RTL and a11y | Plan C | C-015 takes the bounded `border-r-4` to `border-s-4` correction, visible focus, Escape and focus restoration for drawer/user menu/notification panel, and panel containment at 390px. Apply the C-016 visual freeze throughout. |
| `PUBLICATION` | Both founders and release custodian | Approve option, disposition historical artifacts, rotate exposed credentials and sign exact private destination and outgoing refs. [Security audit](integration/PUBLICATION-SECURITY-AUDIT.md) |

## Assessment P0 crosswalk

The six IDs correspond to the `P0-1` through `P0-6` findings in the original diagnostics. The requirements and evidence below refer to the existing EXM-01A and EXM-01B packages. All closure evidence remains `NOT_RUN`. [Diagnostics](../../EXM-01-DIAGNOSTICS-v1.0.md) · [EXM-01A traceability](developer-b/EXM-01A-SECURITY-TIMING-CONCURRENCY/REQUIREMENT-TEST-TRACEABILITY.csv) · [EXM-01B traceability](developer-b/EXM-01B-GRADING-RELEASE-UI/REQUIREMENT-TEST-TRACEABILITY.csv)

| Finding | Requirement IDs | Tests and required closure |
|---|---|---|
| `EXM-P0-1` · Missing enrollment and PerSubject authorization | `REQ_EXM01A_20`, `REQ_EXM01A_21`, `REQ_EXM01A_18`, `REQ_EXM01B_21` | `T_EXM_01`, `T_EXM_17` and `T_EXM_18` own exam eligibility, linkage and entitlement proof. Scope discovery and start to the eligible class, year and subject. Deny empty or mismatched required sets and post-admission public mutations. `T_UPL_SEC_01_LOCAL` owns assignment target-authorization evidence for `SubmitAssignmentAsync` at the PLAT handoff. `T_EXM_A_CONTRACT_01` owns the assignment workflow contract regression in EXM-01A. Closure requires both named assignment cases as well as the exam evidence. |
| `EXM-P0-2` · Cross-exam `QuestionId` on save and submit | `REQ_EXM01A_20`, `REQ_EXM01A_27`, `REQ_EXM01B_25` | `T_EXM_02`, `T_EXM_12`, `T_EXM_13`, `T_EXM_14`. Deny foreign questions and attempts with zero mutation. Finalize from committed answers belonging to the attempt’s exam and exclude invalid legacy associations. |
| `EXM-P0-3` · Premature key and result disclosure | `REQ_EXM01A_22`, `REQ_EXM01A_30`, `REQ_EXM01B_22`, `REQ_EXM01B_30` | `T_EXM_10`, `T_EXM_11`, `T_EXM_15`, `T_EXM_16`, `T_EXM_17`, `E2E_EXM_04`. Verify raw responses, projections and user-visible delivery before release. At equality, expose results only for graded attempts to currently authorized recipients. |
| `EXM-P0-4` · Cross-subject question-bank cloning | `REQ_EXM01A_20` | `T_EXM_01`, `T_EXM_02`. Require the owning teacher and an exact subject match. Reject a mixed valid and invalid selection with zero cloned questions. |
| `EXM-P0-5` · Missing start-window and submission-deadline enforcement | `REQ_EXM01A_28`, `REQ_EXM01B_28` | `T_EXM_03`, `T_EXM_09`, `T_EXM_SQL_03`, `E2E_EXM_03`. Check discovery and start at the UTC window boundaries, cap the persisted deadline, deny voluntary writes at expiry equality, and verify one finalization with the persisted deadline. |
| `EXM-P0-6` · Premature publication and mutation after attempts | `REQ_EXM01A_19`, `REQ_EXM01A_27` | `T_EXM_03`, `T_EXM_A_CONTRACT_01`, `T_EXM_SQL_01`. Begin in Draft, reject empty or invalid publication, verify repeat publish/close, and force first-start versus definition mutation to prove that protected fields freeze once an attempt exists. |

## Grading production release hold

`EXM-GRD-ENTRY` is a P1 follow-up owned by Eng. Ahmed Mehran. Its task status is `BLOCKED` pending the accepted EXM-01B handoff and separate implementation approval. Its release status is `OPEN` at High severity. The pending grading list currently routes with the exam's `examId`. The existing grader route and review request consume the selected attempt's `studentExamId`. The follow-up must provide an authorized attempt selection and preserve the existing route parameter. [Frontend review](reviews/cross-review-frontend-developer.md) · [Task tracker](11_TASK_TRACKER.md)

Close the hold only after `EXM-GRD-ENTRY-01` and `EXM-GRD-ENTRY-02` pass in the connected suite at all five required viewports on the exact proposed production SHA. `EXM-GRD-ENTRY-01` starts at the Teacher Grading Dashboard, selects both pending attempts in turn from an exam with deliberately distinct IDs, and verifies that the URL, review request and rendered record identify the exact selected `studentExamId`. `EXM-GRD-ENTRY-02` verifies foreign-teacher and wrong-target denial, zero data disclosures and zero grade writes. Retain the native Playwright results, redacted request evidence and independent Codex verdict. Record the founder, peer founder and Plan C approvals on that SHA. EXM-01B's direct `E2E_EXM_04` and grader `RouterLink` return checks provide component and connected integration evidence. The grading production hold requires its own list-entry evidence. [EXM-01B test plan](developer-b/EXM-01B-GRADING-RELEASE-UI/TEST-PLAN-v1.0.md#grading-list-release-gate)

## Assessment decisions

| Decision | Proposed rule and user experience | Evidence |
|---|---|---|
| `EXM-D1` | Early close stops new starts. Eligible in-flight attempts keep their deadline and scheduled release. Proposed Arabic copy: «أُغلق بدء الاختبار، ويمكنك متابعة محاولتك الحالية حتى موعد انتهائها». | Window, close, resume and expiry at exact equality. |
| `EXM-D2` | Send status and timing until `Graded && utcNow >= Exam.EndTime`. Apply to `SubmitExamAsync`, `GetStudentExamResultAsync`, `GetStudentExamGradesAsync`, parent grades, cached reports and `ExamFullyGradedEvent` exposure. Distinguish «ستظهر النتيجة بعد انتهاء وقت الاختبار» and «الإجابة قيد المراجعة». | Inspect raw JSON, event delivery, DOM and projections immediately before and at release. |
| `EXM-D3` | One attempt per exam/student. Recheck current entitlement and child link for history. Archive, retakes, delete and reopening require a separate decision. | Unique keys, expired and wrong-subject fixtures, formerly linked parent. |
| `EXM-D4` | Blank manual answers contribute zero and create no review work. Use «لم تتم الإجابة — ٠» in applicable released views. Nonblank legacy files remain manual work behind protected delivery. | Mixed totals, blank and legacy fixtures, concurrent final grade. |
| `EXM-D5` | Pause new exam FileUpload writes and publication. Explain the disabled teacher option with «رفع ملفات الاختبار متوقف مؤقتًا». Preserve the assignment workflow with validated private storage and authorized downloads after PLAT-01 cutover. | Create, bank, publish and multipart rejection, authorized legacy retrieval, denial and assignment regression. |
| `EXM-D6` | Commit grades independently of delivery. Record the proposed crash-window trade-off. Keep an in-page status and manual refresh so an unavailable notification does not prevent viewing a released grade. | Worker and publisher outage, duplicate delivery and replay convergence. |

The BRAND-01 handoff records chosen marks, licensed assets and fonts, approved Cairo/Amiri usage where selected, design tokens, 8-point spacing, RTL behavior and WCAG AA verification. A separately reviewed pilot precedes wider rollout. [Visual design report](specialist-reports/visual-design-specialist.md)
