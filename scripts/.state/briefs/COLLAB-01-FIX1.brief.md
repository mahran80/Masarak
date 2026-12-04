Execute `COLLAB-01-FIX1` only after the human owner approves the exact six-block candidate and its documentation write scope. Apply one `MODIFY` operation to each of the six paths listed in the **COLLAB-01-FIX1 documentation handoff**. Obtain that approved bundle as input and validate its literal path delimiters before applying it. Treat the package-level allowlists as feature specifications. The generic single-plan extractor in `scripts/ai-workflow/codex-orchestrate.ps1` reads the first `### Allowed Files:` heading, so use the approved six-path manifest and a bundle-aware application step for this task.  Seal the before-state SHA-256 hashes and workspace inventory before any write. Use the feature-spec blocks in `scratch/collab01-batches/run-4.bundle.md` and `scratch/collab01-batches/run-5.bundle.md` as the complete field baselines. Reconcile all six against the sealed current specs and `docs/improvement/COLLAB-01/v1.0/reviews/COLLAB-01-PLAN-REVIEW-v1.0.md`. Preserve the approved bundle's 40 numbered fields and 40 `REQ_*` IDs per package. Keep the ENR-01R task leases and corrected review link, both STU-01 addendum links, EXM-01A's inherited clock and read-only DI file, and EXM-01B's question editor scope, attachment preservation, connected viewport and ARIA/RTL criteria, and `EXM-GRD-ENTRY` release hold.  Apply changes only to the six approved specs. Scope the execution to documentation, with zero source, test, ownership CSV, implementation-plan, tracker, runner, database or provider changes. The known EXM-01A CSV discrepancy belongs to the separate governance correction. Surface it as a parity failure and require a fresh successful gate after that correction. Keep runtime gate results marked planned. Run the documentation commands, execute the negative fixtures outside the candidate, capture native exit codes and before/after manifests, and return the exact paths, blocked items and candidate identity for independent review.  === END FILE === === FILE: docs/improvement/COLLAB-01/v1.0/developer-a/ENR-01R-PAYMENT-SEATS/FEATURE-SPEC-v1.0.md ===
# ENR-01R-PAYMENT-SEATS Feature Specification v1.0

The requirement IDs use `ENR01R` as the task token. Source lines refer to the inspected ENR working copy unless explicitly qualified. The table follows the 40 fields in the [feature-spec template](../../templates/FEATURE-SPEC-TEMPLATE.md).

| # | Field | Requirement ID | Specification and acceptance |
|---|---|---|---|
| 01 | Task ID | `REQ_ENR01R_01` | Deliver tracker task `ENR-01R-PAYMENT-SEATS` under `COLLAB-01-B4`. The implementation and test manifests use the same task ID. |
| 02 | Feature title | `REQ_ENR01R_02` | Deliver authoritative checkout, payment settlement, refunds and seat reservations. Close ENR-R1 through ENR-R3 from the [ENR release review](../../../../ENR-01-RELEASE-REVIEW-v1.0.md). ENR-02 owns ENR-R4 and closes it before shared feature release and EXM-01A. |
| 03 | Version and date | `REQ_ENR01R_03` | v1.0, 2026-12-03. Record this revision in the approval and runner record. |
| 04 | Release status | `REQ_ENR01R_04` | Proposed, blocked on the full PLAT-01 handoff, accepted ENR schema and signed scope. The source review verdict is `CHANGES_REQUESTED`. Require fresh evidence on the approved candidate. All new tests are `PLANNED / NOT EXECUTED`. |
| 05 | Accountable owner and plan | `REQ_ENR01R_05` | Developer A, Plan A. Owner accepts the payment and placement contract. |
| 06 | Reviewers and affected owners | `REQ_ENR01R_06` | Plan C reviews shared API, startup and database boundaries. Independent Codex reviews the final diff. The human owner approves implementation and release. |
| 07 | Source requirements | `REQ_ENR01R_07` | Carry forward the original `T_ENR_01`â€“`T_ENR_12` cases, the Plan A remediation ledger and the specialist refund and contention findings. [ENR plan](../../../../ENR-01-IMPLEMENTATION-PLAN-v1.0.md), [Plan A](../../03_DEVELOPER_A_PLAN.md), [test investigation](../../specialist-reports/unit-test-engineer.md). |
| 08 | Baseline | `REQ_ENR01R_08` | Inspected `ai/sequential-setup` at `9133194adcf1c19de1d92ff7fb198cca40228af4` plus working changes. Dispatch from the signed Plan C candidate with the approved ENR input already imported and head `20261121000000_AddHybridEnrollment`. Record the actual candidate SHA and sealed input hashes before edits. |
| 09 | Problem statement | `REQ_ENR01R_09` | A locally aged hold can stop consuming capacity while Stripe can collect. A completed local payment or incomplete Stripe payload can authorize placement. A browser return can accept the wrong parent. See `Masarak.Infrastructure/Services/HybridEnrollmentService.cs:215,287,581,623,1155`. |
| 10 | Current implementation | `REQ_ENR01R_10` | Canonical verify aliases and webhook are at `Masarak.API/Controllers/SubscriptionController.cs:94,163`. The parent alias is at `Masarak.API/Controllers/SecuredControllers.cs:174`. Admin resolution is at `Masarak.API/Controllers/AcademicAdminController.cs:255`. Verify the three entry routes and alias behavior through HTTP. |
| 11 | Verified root cause | `REQ_ENR01R_11` | Capacity queries use `HoldUntilUtc` as a release predicate. Reserve, bind and settle use separate retry paths, and the two services use separate in-process semaphores. Verify convergence on one placement serialization contract. See `Masarak.Infrastructure/Services/HybridEnrollmentService.cs:389,311,736` and `Masarak.Infrastructure/Services/AcademicService.cs:29,220,499`. |
| 12 | Goal and success metric | `REQ_ENR01R_12` | One final-seat winner, zero over-capacity commits, and one completed payment and placement per verified paid request across retries. |
| 13 | Personas and roles | `REQ_ENR01R_13` | Student beneficiary, initiating Parent with current link, Admin resolver, signature-validated Stripe webhook and internal worker. Test each actor and denied alternatives. |
| 14 | Preconditions | `REQ_ENR01R_14` | Use isolated SQL, fixed UTC time and synthetic identities. Validate one class holds the full active subject package for its grade and year. Test ineligible preferred sections explicitly. |
| 15 | Primary user journey | `REQ_ENR01R_15` | Reserve, create a Stripe session, commit binding, return the checkout URL, then settle exactly once on authoritative payment evidence. Assert the URL is withheld until binding commits. |
| 16 | Alternate and negative journeys | `REQ_ENR01R_16` | Open unpaid returns pending. Unknown provider outcome keeps the seat. Terminal unpaid expires it. Missing or contradictory evidence leaves placement and activation uncommitted. Track `AdminReview`, `ReadyForCheckout`, `AwaitingPayment`, `PaidReview`, `Confirmed`, terminal expiry and `Refunded` using the existing DTO semantics. |
| 17 | In-scope behavior | `REQ_ENR01R_17` | Apply the implementation allowlist to capacity and placement guards, retry and lock handling, authoritative payment and refund handling, browser verification, reconciliation and tests. |
| 18 | Out-of-scope behavior | `REQ_ENR01R_18` | Prohibit frontend production edits, new schema, dependency and configuration changes, provider credential changes and release operations. Manifest diff must contain zero such paths. |
| 19 | Business invariants | `REQ_ENR01R_19` | Occupancy counts active placements and open seat-consuming holds while payment remains possible or indeterminate, independent of due time. Existing compatible placement keeps its seat. Preserve current grade and year, eligible subjects, active teaching assignments and deterministic occupancy/class-ID ordering. Apply the same lock to administrative capacity, grade and placement changes, including protection of held classes and required coverage. |
| 20 | Authorization and ownership | `REQ_ENR01R_20` | All hybrid browser verification routes, including confirmed replays, permit only the beneficiary or recorded original Parent purchaser with a current link. The same safe `404` applies to a foreign caller, a second linked parent and an unlinked original purchaser for a known hybrid session. Recheck current ownership before committing browser settlement. Remove any reachable `callerUserId: 0` verification overload and preserve sanitization at `SecuredControllers.cs:171`. |
| 21 | Entitlement and linkage | `REQ_ENR01R_21` | Bind academic rows to `StudentId` and commercial rows to the beneficiary `UserId`. Preserve sticky placement and `FullClass` type. Successful settlement invalidates the beneficiary's account access cache after commit. |
| 22 | API and error contracts | `REQ_ENR01R_22` | Keep routes, aliases and existing success fields. Hybrid verify returns `200 Confirmed`, `202 AwaitingPayment` or `PaidReview`, `409 CHECKOUT_EXPIRED` or `REFUNDED`, and retryable `503` for provider or lock unavailability. Use `503 PLACEMENT_BUSY` for placement lock contention. Capacity and state conflicts remain business `409`. Admin proof failure is `409 PAYMENT_UNVERIFIED`. Provider outages and unexpected SQL failures expose generic responses. |
| 23 | UI and navigation | `REQ_ENR01R_23` | Supply typed-compatible return payloads for ENR-02. Regression-observe pending, expired, review and confirmed responses at the HTTP seam. |
| 24 | Accessibility and RTL | `REQ_ENR01R_24` | Browser UI implementation belongs to ENR-02. Developer A retains the original keyboard and RTL cases as cross-package release gates. |
| 25 | Data model | `REQ_ENR01R_25` | Reuse request correlation, `Version`, `IsOpen`, `ConsumesSeat`, and frozen amount and currency in `Masarak.Domain/Entities/HybridEnrollmentRequest.cs:32-55`. Verify one open request and at most one payable provider session per child and year, unique binding and exact per-attempt counts. |
| 26 | Migration and persisted data | `REQ_ENR01R_26` | Retain the existing ENR migration pair and snapshot as approved inputs. Rehearse fresh and `20260712013526_AddProfileFields` upgrade paths, with identical seeded IDs and enforced yearly placement uniqueness. |
| 27 | Concurrency and idempotency | `REQ_ENR01R_27` | Use one transaction-owned SQL lock and one shared non-SQL gate. Clear tracking inside each owned retry callback and requery by key. Compare current state under lock on bind, expiry, resolution and settlement. Reconcile lost provider responses with the same frozen inputs and idempotency key within the provider's supported idempotency scope. Assert no leaked permit, duplicate or overwritten terminal state. |
| 28 | Time and timezone | `REQ_ENR01R_28` | Normalize UTC. Register `TryAddSingleton(TimeProvider.System)` once for the shared clock. Equality at `HoldUntilUtc` makes the row due for reconciliation. At `T+31m`, before a `T+32m` gateway deadline, a payable hold still occupies the seat. |
| 29 | Integration contracts | `REQ_ENR01R_29` | Require signed webhook input and affirmative complete/paid state with matching session, request and applicable payer, payment and subscription identities, amount and currency for hybrid settlement. Preserve pending or review outcomes when proof is absent, indeterminate or mismatched. Require a full correlated refund and recurring cancellation where applicable. Verify these results through the production Stripe adapter. |
| 30 | Security and secrets | `REQ_ENR01R_30` | Reject invalid signatures, synthetic session IDs and contradictory evidence. Keep known denied hybrid requests within the hybrid denial contract without legacy fallback. Use synthetic fixtures and authorized Stripe test mode. |
| 31 | Privacy, retention and logging | `REQ_ENR01R_31` | Redact sessions, payment data, credentials and sensitive URLs from results. Ops logs use local case IDs, reason codes and retry outcomes. |
| 32 | Performance and reliability | `REQ_ENR01R_32` | Pass `PERF-ACC-A1`â€“`PERF-ACC-A3`. Keep provider I/O outside placement transactions and bound worker batch size and cadence. |
| 33 | Compatibility | `REQ_ENR01R_33` | Preserve valid monthly, FullCurriculum, manual activation, legacy owned return and grandfathered placement flows. Reject hybrid plan swaps with the existing conflict code. |
| 34 | Dependencies and sequence | `REQ_ENR01R_34` | Require full PLAT-01 acceptance, signed ENR import and migration parity before this package. Publish the HTTP contract, approved SHA and current migration to ENR-02, which owns UI, roster and attached ENR-R4 evidence. |
| 35 | Shared-file leases | `REQ_ENR01R_35` | Require `C-005-ENR01R` for startup and the worker, `C-008-ENR01R` for exact API paths including the grade-update boundary, `C-009-ENR01R` for payment and placement services, and `C-019-ENR01R` for the fixture and tests. Release the shared paths before successor writes. [Lease register](../../integration/shared-file-leases.csv), [ENR release review](../../../../ENR-01-RELEASE-REVIEW-v1.0.md). |
| 36 | Decisions and architecture deviations | `REQ_ENR01R_36` | Human approval covers UTC reconciliation, deterministic creation inputs, and `503` for error `50001` versus `409` for confirmed business conflicts. Legacy ambiguous creations enter operator reconciliation. |
| 37 | Risks and release blockers | `REQ_ENR01R_37` | Aged payable holds, ambiguous provider creates, unverified refunds and duplicate commits each block release until the corresponding named tests and review pass. Missing external Stripe test-mode proof blocks `RELEASE_READY`. Developer A owns recovery. |
| 38 | Acceptance and evidence matrix | `REQ_ENR01R_38` | The CSV covers all 40 IDs. Require native exit `0`, executed mandatory cases, independent real SQL contention, MVC/JWT, Stripe adapter and external Stripe test-mode evidence. Redact provider sign-off and follow the implementation plan's gate commands. [Traceability](REQUIREMENT-TEST-TRACEABILITY.csv), [gate commands](IMPLEMENTATION-PLAN-v1.0.md#gate-commands). |
| 39 | Rollout and rollback | `REQ_ENR01R_39` | Rehearse on the isolated candidate. If payment state becomes uncertain, pause affected checkout, reconcile paid, open and expired cases, and preserve pending holds before any cutback. |
| 40 | Required sign-offs and artifact links | `REQ_ENR01R_40` | Developer A, Plan C/database custodian, independent Codex and human owner sign the same SHA. [Implementation](IMPLEMENTATION-PLAN-v1.0.md), [tests](TEST-PLAN-v1.0.md), [checklist](DELIVERY-CHECKLIST-v1.0.md), [ownership](FILE-OWNERSHIP.csv). |

### Allowed Files:

**MODIFY**

- `Masarak.API/Controllers/AcademicAdminController.cs`
- `Masarak.API/Controllers/AdminUsersController.cs`
- `Masarak.API/Controllers/SecuredControllers.cs`
- `Masarak.API/Controllers/SubscriptionController.cs`
- `Masarak.API/Extensions/ServiceCollectionExtensions.cs`
- `Masarak.API/Extensions/SubscriptionAccessMiddleware.cs`
- `Masarak.API/Program.cs`
- `Masarak.Application/Interfaces/IStripeService.cs`
- `Masarak.Infrastructure/Services/AcademicService.cs`
- `Masarak.Infrastructure/Services/HybridEnrollmentService.cs`
- `Masarak.Infrastructure/Services/StripeService.cs`
- `Masarak.Infrastructure/Services/SubscriptionService.cs`
- `Masarak.Tests.HybridEnrollment/HybridEnrollmentFixture.cs`
- `Masarak.Tests.HybridEnrollment/HybridEnrollmentTests.cs`

**CREATE**

- `Masarak.Infrastructure/Services/AcademicPlacementLock.cs`
- `Masarak.Infrastructure/Services/HybridEnrollmentReconciliationWorker.cs`

**DELETE** None.

=== END FILE ===
=== FILE: docs/improvement/COLLAB-01/v1.0/developer-a/ENR-02-LIVE-PERSUBJECT/FEATURE-SPEC-v1.0.md ===
# ENR-02-LIVE-PERSUBJECT Feature Specification v1.0

The requirement IDs use `ENR02` as the task token. `Publish` references the inspected sibling publication working copy. Other source lines refer to the inspected ENR working copy.

| # | Field | Requirement ID | Specification and acceptance |
|---|---|---|---|
| 01 | Task ID | `REQ_ENR02_01` | Deliver `ENR-02-LIVE-PERSUBJECT` under `COLLAB-01-B4`. Runner and evidence use this ID. |
| 02 | Feature title | `REQ_ENR02_02` | Deliver purchased-subject access, room-generation safety and checkout, schedule and admin workflows. Close ENR-R4 and the outstanding SEC-01 generation cases. [ENR release review](../../../../ENR-01-RELEASE-REVIEW-v1.0.md). |
| 03 | Version and date | `REQ_ENR02_03` | v1.0, 2026-12-03. Require matching approved brief, tests and manifest. |
| 04 | Release status | `REQ_ENR02_04` | Proposed. Both source reviews requested changes. All new tests are `PLANNED / NOT EXECUTED`. [ENR release review](../../../../ENR-01-RELEASE-REVIEW-v1.0.md), [SEC review](../../../../SEC-01-v1.6-CODEX-FINAL-REVIEW.md). |
| 05 | Accountable owner and plan | `REQ_ENR02_05` | Developer A, Plan A. Plan C owns shared lease grants and baseline provenance. |
| 06 | Reviewers and affected owners | `REQ_ENR02_06` | Independent Codex, Plan C realtime/API/Angular custodians, Ahmed Mehran for shared boundary effects, and human owner. |
| 07 | Source requirements | `REQ_ENR02_07` | Apply the Plan A scope, SEC review and functional RTL contracts. [Plan A](../../03_DEVELOPER_A_PLAN.md), [SEC review](../../../../SEC-01-v1.6-CODEX-FINAL-REVIEW.md), [UI audit](../../specialist-reports/ui-ux-auditor.md). |
| 08 | Baseline | `REQ_ENR02_08` | Consume accepted ENR-01R SHA and `20261121000000_AddHybridEnrollment`. SEC source is `c5a4ad2d6d1e5c5d6ff14030b095c68fb9f8ca49` plus reviewed working overlay. Record both lineages and compare the actual hub before editing. |
| 09 | Problem statement | `REQ_ENR02_09` | Empty active PerSubject purchases can grant all subjects and attendance can leak nonpurchased subjects. Prove empty denial and exact intersection. See `Masarak.API/Hubs/LiveSessionHub.cs:246`, `Masarak.Infrastructure/Services/SessionService.cs:255,315` and `Masarak.Infrastructure/Services/AttendanceService.cs:185`. |
| 10 | Current implementation | `REQ_ENR02_10` | Course and Agora are at `Masarak.API/Controllers/StudentAcademicController.cs:52,142`, attendance writes at `Masarak.Infrastructure/Services/AttendanceService.cs:60`, absence roster at `Masarak.Infrastructure/Services/AbsentMarkingBackgroundJob.cs:86` and cache at `Masarak.Infrastructure/Services/SubscriptionAccessService.cs:23`. Exercise each independently. |
| 11 | Verified root cause | `REQ_ENR02_11` | Empty-list predicates and placement-only checks diverge. The older SEC review found stable group reuse across pending operations. Publish's `Masarak.API/Hubs/LiveSessionHub.cs:517,605,629,665` already shows generation-scoped sends, while Grant still calls `GetOrCreateActiveRoom`. Preserve generation behavior and prove absent-room and in-flight safety. |
| 12 | Goal and success metric | `REQ_ENR02_12` | Zero unauthorized subject outputs, attendance rows, Agora signatures or cross-generation deliveries. At all five widths assert zero document overflow and zero serious or critical axe findings on changed surfaces. |
| 13 | Personas and roles | `REQ_ENR02_13` | Student, linked and unlinked Parent, assigned and unrelated Teacher, Admin, and ended-session absence job. |
| 14 | Preconditions | `REQ_ENR02_14` | Use distinct class, year and subject fixtures, active and expired subscriptions, and real route identity. Entitlement derives from active class placement and current commercial evidence. |
| 15 | Primary user journey | `REQ_ENR02_15` | Parent chooses child, plan, subjects and optional class. Submit that selection once. On confirmation, the authorized student sees and joins the purchased class and subject, and the linked parent sees the child's placement and teachers. |
| 16 | Alternate and negative journeys | `REQ_ENR02_16` | Unplaced, placed empty week, network error, denied route, pending checkout, expiry, stale admin conflict and retired room have distinct observable outcomes. After current linkage authorization, the parent action returns the existing `ParentWeeklyScheduleDto`. A placed empty week retains class and teacher metadata. Preserve the `ISessionService` signature and the student schedule return shape. |
| 17 | In-scope behavior | `REQ_ENR02_17` | Apply shared `AcademicSubjectEligibility` to details, course and schedule views, token issuance, hub join and draw, attendance, absence and scheduled notices. Include SEC whiteboard tests, cache fallback and approved component work, including the admin queue and drawer. |
| 18 | Out-of-scope behavior | `REQ_ENR02_18` | Prohibit schema, grading and exam behavior changes, brand styling, shared navigation changes, Agora provider/client rewrites, dependency changes and payment rule changes. |
| 19 | Business invariants | `REQ_ENR02_19` | Start with the active same-class/year roster and exact teaching assignment. If placement is PerSubject, require its subject link. If the plan is PerSubject, require its purchased link even for FullClass. Every applicable selective set must contain the target. An empty required set grants zero. FullClass with a qualifying broad plan retains its class subjects. |
| 20 | Authorization and ownership | `REQ_ENR02_20` | Only the assigned instructor can grant or revoke. A student draw requires current eligibility and explicit current-generation grant. Parent report access requires current linkage. Denials have zero broadcasts, group memberships, provider calls or writes. |
| 21 | Entitlement and linkage | `REQ_ENR02_21` | Match `Student.UserId` to subscription and `Student.StudentId` to placement. Require active current-window subscription and plan. Use `AcademicSubjectEligibility` with `bool requireLiveClass = false`. Pass `true` for live operations and prove eligible non-live exam access with `false`. Reuse the predicate on reads, jobs, writes and teacher-independent student access. |
| 22 | API and error contracts | `REQ_ENR02_22` | Preserve routes, envelopes and AJAX and Agora compatibility. Add linked-child placement metadata to the parent schedule only. Plans and checkout distinguish empty options from request failures and retain Arabic errors and retry. Render `202 AdminReview` with its request ID in the correct portal. `ReadyForCheckout` resumes only on explicit action. Preserve pending states, `409 CHECKOUT_EXPIRED`, stale admin `409`, one local login continuation and one verification replay. |
| 23 | UI and navigation | `REQ_ENR02_23` | Fix `navigateToSchedule` at `MasarkFront/MasarkFront-main/src/app/features/subscription/components/checkout-success-component/checkout-success-component.ts:62`. Confirmed Student navigates to `/dashboard/student/schedule`, and Parent returns to the Parent subscription portal. Verify `session_id` survives login. Parent schedule distinguishes loading, placed empty, unplaced, forbidden and retryable error. Child or week switches suppress stale responses. Admin seat counts show a skeleton and persistent error/retry state. A version conflict reloads without automatic resubmit. |
| 24 | Accessibility and RTL | `REQ_ENR02_24` | At `1440x900`, `1280x800`, `768x1024`, `767x800` and `390x844`, verify Arabic `dir="rtl"`, logical CSS, wrapping schedule headers, isolated LTR numeric/time tokens and zero page overflow. Use named modal dialogs with `aria-modal`, focus trap, Escape and focus return. Bind labels to IDs, name icon buttons and use alert/status semantics for errors and progress. Where applicable, use proper tablist/tab semantics and `aria-pressed` toggles. Give the section radio group one roving tab stop and arrow-key navigation. Keep interactive previews outside radio elements. |
| 25 | Data model | `REQ_ENR02_25` | Query existing `StudentClassSubjects` and `SubscriptionSubjects` and preserve rowversion tokens as opaque admin values. Confirm no model change. |
| 26 | Migration and persisted data | `REQ_ENR02_26` | Carry the approved ENR migration head through. Rehearse upgrade from `20260712013526_AddProfileFields` with legacy IDs and the yearly unique index preserved. |
| 27 | Concurrency and idempotency | `REQ_ENR02_27` | Pin room identity before awaited authorization and verify the exact active generation before mutation or send. Hold the exact generation through delivery. Only join allocates a room. Replays, overlapping departures and faults leave no stale effects or leaked lease. |
| 28 | Time and timezone | `REQ_ENR02_28` | Take one UTC snapshot per eligibility query and select active windows consistently. Parent week navigation sends calendar dates that match the displayed week at Cairo midnight boundaries. |
| 29 | Integration contracts | `REQ_ENR02_29` | Retain the Agora envelope (`appId`, `token`, `channelName`, `uid`), SignalR event names and string `UserLeft` payload. Account-level cache hints are positive only, scoped and TTL-bounded. Target authorization uses authoritative SQL. |
| 30 | Security and secrets | `REQ_ENR02_30` | Narrow checkout continuation to the known local route and validate role on return. Never grant target access based solely on cached active status, public IDs or UI state. |
| 31 | Privacy, retention and logging | `REQ_ENR02_31` | Screenshots and SQL, API or hub evidence use synthetic identities. Capture zero checkout URL secrets, real session IDs or tokens. |
| 32 | Performance and reliability | `REQ_ENR02_32` | Batch per-session roster checks and attendance lookups. Confirm query count stays constant with roster size, use positive TTL at most `min(10m, EndDate - UtcNow)`, and fall back to authoritative SQL on misses, malformed hints or cache transport failure. Deny target access when authoritative eligibility cannot be established. |
| 33 | Compatibility | `REQ_ENR02_33` | Keep broad-plan class access, notification and room event shapes, existing plan-change denial, non-PerSubject parent purchase and current visual styles. |
| 34 | Dependencies and sequence | `REQ_ENR02_34` | Require accepted ENR-01R, INT-GATE-01 fixture readiness and released predecessor leases. Coordinate SEC room custody with Plan C and finish Cycle 3 before final split authorization. Hand the closed eligibility contract to EXM-01A and release interceptor and mock harness leases for STU-01 in sequence. |
| 35 | Shared-file leases | `REQ_ENR02_35` | Apply `C-006-ENR02`, `C-009-ENR02`, `C-010-ENR02`, `C-011-ENR02`, `C-014-ENR02`, `C-017-ENR02` and `C-019-ENR02` to their registered paths. Require narrow approval for login continuation and the exact Plan C-reviewed UI paths. Modify only exercised hooks in `mock-api.ts` under QA custody and preserve the strict unknown-traffic audit. [Lease register](../../integration/shared-file-leases.csv). |
| 36 | Decisions and architecture deviations | `REQ_ENR02_36` | Approval covers one query helper, parent-only schedule metadata, same-generation delivery and route-limited login continuation. Record expected route denial codes and fixtures in evidence. |
| 37 | Risks and release blockers | `REQ_ENR02_37` | A stale room event, unfiltered attendance or absence, stale parent selection, false paid UI or unusable drawer blocks release. Developer A owns repairs. |
| 38 | Acceptance and evidence matrix | `REQ_ENR02_38` | Execute `T_ENR_REM_08`â€“`T_ENR_REM_09`, `T_SEC_ROOM_10`â€“`T_SEC_ROOM_12`, cache and notification regressions and the exact mocked UI case IDs at five widths. Require RTL and accessibility evidence with unsuppressed axe. Keep connected real-API and Agora test-project evidence independently identified. [Gate commands](IMPLEMENTATION-PLAN-v1.0.md#gate-commands), [traceability](REQUIREMENT-TEST-TRACEABILITY.csv). |
| 39 | Rollout and rollback | `REQ_ENR02_39` | Apply backend contracts first, then UI. On failure isolate the affected feature, quarantine the candidate and retain prior access controls. Repeat denied and allowed cases after recovery. |
| 40 | Required sign-offs and artifact links | `REQ_ENR02_40` | Developer A, Plan C, independent Codex and human owner sign the exact SHA. [Implementation](IMPLEMENTATION-PLAN-v1.0.md), [tests](TEST-PLAN-v1.0.md), [checklist](DELIVERY-CHECKLIST-v1.0.md), [ownership](FILE-OWNERSHIP.csv). |

### Allowed Files:

**MODIFY**

- `Masarak.API/Controllers/ParentReportsController.cs`
- `Masarak.API/Controllers/StudentAcademicController.cs`
- `Masarak.API/Hubs/LiveSessionHub.cs`
- `Masarak.Infrastructure/Messaging/Phase6NotificationConsumers.cs`
- `Masarak.Infrastructure/Persistence/Repositories/SubscriptionRepository.cs`
- `Masarak.Infrastructure/Services/AbsentMarkingBackgroundJob.cs`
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

**CREATE**

- `Masarak.Infrastructure/Services/AcademicSubjectEligibility.cs`

**DELETE** None.

=== END FILE ===
=== FILE: docs/improvement/COLLAB-01/v1.0/features/PLAT-01-SECURITY-RECONCILIATION/FEATURE-SPEC-v1.0.md ===
# PLAT-01-SECURITY-RECONCILIATION Feature Specification v1.0

The requirement IDs use `PLAT01` as the task token. Source lines refer to `publish/masarak-clean` at `c5a4ad2` unless a working overlay or planning document is identified.

| # | Field | Requirement ID | Specification and acceptance |
|---|---|---|---|
| 01 | Task ID | `REQ_PLAT01_01` | Deliver `PLAT-01-SECURITY-RECONCILIATION` under `COLLAB-01-B4`. Preserve the task ID in baseline and runner records. |
| 02 | Feature title | `REQ_PLAT01_02` | Reconcile the isolated SEC-01 A/B/C baseline, identity and parent boundaries, private assignment, exam and content files, Angular notification tests, and repository hygiene. |
| 03 | Version and date | `REQ_PLAT01_03` | v1.0, 2026-12-03. Match signed inputs, brief and gate reports. |
| 04 | Release status | `REQ_PLAT01_04` | Proposed, blocked on sealed sources and founder approval. SEC-01 Cycle 3 remains `CHANGES_REQUESTED`, with final room closure assigned to ENR-02. All new tests are `PLANNED / NOT EXECUTED`. |
| 05 | Accountable owner and plan | `REQ_PLAT01_05` | The appointed Plan C security implementer owns delivery. The Plan C custodian owns the isolated baseline and approval for subsequent branch splits. |
| 06 | Reviewers and affected owners | `REQ_PLAT01_06` | Independent Codex, human owner, Developer A, Ahmed Mehran, and Plan C identity, storage and release reviewers. |
| 07 | Source requirements | `REQ_PLAT01_07` | Use the baseline plan, inventory, security audit and SEC review. Report each adopted input's exact source and disposition. [Baseline plan](../../integration/CANDIDATE-BASELINE-PLAN.md), [inventory](../../integration/WORKTREE-INVENTORY.md), [security audit](../../specialist-reports/security-engineer.md), [SEC review](../../../../SEC-01-v1.6-CODEX-FINAL-REVIEW.md). |
| 08 | Baseline | `REQ_PLAT01_08` | Start the approved isolated candidate from `c5a4ad2d6d1e5c5d6ff14030b095c68fb9f8ca49` with head `20260712013526_AddProfileFields`. Seal the six Publish SEC overlay inputs separately. Reconcile approved changes in `StudentAcademicController.cs`, `SessionService.cs` and `LiveSessionHub.cs` while retaining ENR PerSubject behavior. Retain the original two worktrees. |
| 09 | Problem statement | `REQ_PLAT01_09` | Public signup can select existing privileged roles, Dev endpoints lack the AdminOnly boundary, parent controllers echo errors, and sensitive files use a static path. See `Masarak.API/Controllers/AuthController.cs:26`, `Masarak.API/Controllers/DevController.cs:21`, `Masarak.API/Controllers/ParentReportsController.cs:35`, and `Masarak.Infrastructure/Services/LocalFileStorageService.cs:28`. |
| 10 | Current implementation | `REQ_PLAT01_10` | SEC startup and signing checks are at `Masarak.API/Extensions/ServiceCollectionExtensions.cs:25,276`, secure seeding at `Masarak.Infrastructure/Persistence/Seeders/DatabaseSeeder.cs:43` and static hosting at `Masarak.API/Program.cs:147`. Direct and solution test runs must discover security suites. |
| 11 | Verified root cause | `REQ_PLAT01_11` | `AuthService.RegisterAsync` reaches role lookup using `request.Role` at `Masarak.Infrastructure/Services/AuthService.cs:39-42`. Parent and Stripe error branches, including the catch around `SecuredControllers.cs:171`, expose exception messages or use them as forbid schemes. Static serving bypasses object authorization. The notification expectation at `dashboard-layout.spec.ts:41` lacks authenticated non-audit setup. Test each root cause. |
| 12 | Goal and success metric | `REQ_PLAT01_12` | Zero unauthorized privileged accounts, dev execution, diagnostic disclosure or anonymous private file bytes. Both original dashboard-layout tests pass with meaningful authenticated initialization assertions and audit/no-token controls. |
| 13 | Personas and roles | `REQ_PLAT01_13` | Anonymous registrant, Student, Parent, assigned Teacher, unrelated Teacher, Admin, and Development and Production hosts. |
| 14 | Preconditions | `REQ_PLAT01_14` | Use synthetic auth and storage fixtures, attested isolated SQL where needed, sealed Publish inputs and approved private storage policy. Use zero production data. |
| 15 | Primary user journey | `REQ_PLAT01_15` | Student and Parent registration works. A linked Parent receives the appropriate report or subscription response. An authorized examiner downloads attached work after object-level authorization. Eligible users retain authorized content-document access. |
| 16 | Alternate and negative journeys | `REQ_PLAT01_16` | Privileged signup, production Dev action, foreign child report, storage denial, invalid upload and diagnostic exceptions yield the declared safe statuses and zero unauthorized state change. Check that unauthorized analytics requests produce zero cache or provider reads. |
| 17 | In-scope behavior | `REQ_PLAT01_17` | Stage six exact SEC overlay paths, register `Masarak.Tests`, repair auth, dev, parent and analytics boundaries, implement private assignment, exam and content workflows, and repair the notification fixture and precise ignore rules. |
| 18 | Out-of-scope behavior | `REQ_PLAT01_18` | Prohibit direct GitHub publication, history rewrite, broad ENR import under this lease, production configuration or storage operations, credential changes, migrations, EXM grade policy and brand work. Batch 3 publication artifact deletions require separate scope. |
| 19 | Business invariants | `REQ_PLAT01_19` | Self-service roles are exactly Student or Parent. Keep trusted admin provisioning. Dev writes require an authenticated Admin and Development host. Preserve existing linked-child authorization and allowed downloads. |
| 20 | Authorization and ownership | `REQ_PLAT01_20` | Require exam-owner/assigned-teacher or authorized submission reviewer for assessment downloads. Validate published content and the exact file, current role, class, year, subject and ownership before opening a content object. Teacher and parent analytics require exact assignment or linkage and target checks before accessing cache or an AI provider. Foreign or anonymous actors receive safe denial before storage opens. |
| 21 | Entitlement and linkage | `REQ_PLAT01_21` | Enforce current linkage for reports and subscription changes. Preserve SEC class and teacher live-session checks, Agora behavior and PerSubject target checks on the candidate. EXM-01B supplies released-only assessment aggregation before the affected analytics workflow releases. |
| 22 | API and error contracts | `REQ_PLAT01_22` | Keep the public Student/Parent allowlist and stable auth throttling with `429`. Disallowed public roles return safe `400`. Dev authorization yields `401` or `403` in Development and the route is absent outside Development (`404`). Parent errors use safe `400`, `403`, `404`, allowed ENR `409` and generic `500` as applicable. Keep provider errors generic, preserve checkout verification caller, beneficiary, original purchaser and current-link checks, and retain safe conflict semantics. |
| 23 | UI and navigation | `REQ_PLAT01_23` | Preserve shell controls and notification behavior. Authorized download buttons use existing teacher views and authenticated Blob retrieval. Provide recoverable, attachment-scoped errors and clean up object URLs. |
| 24 | Accessibility and RTL | `REQ_PLAT01_24` | New or changed download controls remain keyboard-focusable with Arabic accessible labels. Limit the shell change to the notification fixture and verify the visible notification bell contract. |
| 25 | Data model | `REQ_PLAT01_25` | Use existing submission blob keys, answer file references and content metadata. Validate legacy references at lookup. Keep schema and migration head stable. |
| 26 | Migration and persisted data | `REQ_PLAT01_26` | Require zero EF delta. Before closing static access, require the signed legacy inventory, owner-approved checksum-preserving private copies, verification and storage ACL disposition. Any production relocation or deletion requires separate authorization. |
| 27 | Concurrency and idempotency | `REQ_PLAT01_27` | Create opaque private object keys without overwrite. Reject invalid uploads before persistence. Compensate failed writes and keep prior references until commit. Preserve secure-seeder existing-Admin behavior. Import the overlay once and verify recorded post-copy hashes. |
| 28 | Time and timezone | `REQ_PLAT01_28` | Preserve secure JWT startup and lifecycle configuration. Private transfer uses authorized per-request delivery. Fixtures use synthetic UTC timestamps. |
| 29 | Integration contracts | `REQ_PLAT01_29` | Deliver validated private local and Azure storage for assignments, exam answers and content documents. Authorize before lookup, stream protected attachments and enforce safe local static isolation and private Azure ACLs. Preserve consumer route and response compatibility through protected references and keep the approved public avatar route. |
| 30 | Security and secrets | `REQ_PLAT01_30` | Run supplementary and independent secret scans under the approved candidate scope. Require zero unresolved findings, zero known private artifacts tracked and zero credential-bearing diagnostic output. |
| 31 | Privacy, retention and logging | `REQ_PLAT01_31` | Public results omit private bytes, bearer tokens, local paths and exception details. Retain redacted diagnostic evidence and isolate legacy source copies under approved controls. |
| 32 | Performance and reliability | `REQ_PLAT01_32` | Enforce the approved per-upload byte cap and type and signature checks before storage. Stream downloads with bounded processing and open private objects only after authorization. |
| 33 | Compatibility | `REQ_PLAT01_33` | Preserve valid public signup, Admin provisioning, parent behavior, assignments, legacy exam attachment access and authorized content retrieval. Keep the `Masarak.Tests.HybridEnrollment` solution entry if already imported and approved. |
| 34 | Dependencies and sequence | `REQ_PLAT01_34` | Seal the Plan C baseline and complete the full PLAT handoff before ENR-01R. Import the ENR baseline under its own approved scope. ENR-02 closes ENR-R4 and room barriers before unrestricted branch splits. EXM-01B closes released-only assessment analytics. |
| 35 | Shared-file leases | `REQ_PLAT01_35` | Use `C-004-PLAT`, `C-005-PLAT`, `C-006`, `C-007-PLAT`, `C-008-PLAT`, `C-010-PLAT`, `C-011-PLAT`, `C-011-PLAT-ANALYTICS`, `C-012`, `C-013`, `C-015-PLAT` and `C-018-PLAT` for their exact registered surfaces. Require the exact analytics grant before related edits. Record per-path hashes and hand off controller, assessment and shell leases. [Lease register](../../integration/shared-file-leases.csv). |
| 36 | Decisions and architecture deviations | `REQ_PLAT01_36` | Approval covers checkout-safe parent errors, Production route exclusion, authenticated attachment transfer, initial safe file types and fail-closed legacy storage cutover. Review the content-document policy before widening types. |
| 37 | Risks and release blockers | `REQ_PLAT01_37` | Unattested overlays, unresolved Cycle 3 results for affected live workflows, publicly served private artifacts, privileged signup and secret findings block the applicable promotion. Plan C owns escalation. |
| 38 | Acceptance and evidence matrix | `REQ_PLAT01_38` | Run `T_AUTH_REG_01`, `T_AUTH_DEV_01`, `T_ERR_SEC_01`, `T_UPL_SEC_01`, five JWT and six seeder IDs, dashboard tests and scans. Inspect named results, private storage and analytics denial evidence, and separate connected and external artifacts. [Gate commands](IMPLEMENTATION-PLAN-v1.0.md#gate-commands), [traceability](REQUIREMENT-TEST-TRACEABILITY.csv). |
| 39 | Rollout and rollback | `REQ_PLAT01_39` | Keep original trees and isolate candidate checkpoints. Quarantine on failure. Roll back upload functionality only to a revision or configuration that preserves private-file denial. |
| 40 | Required sign-offs and artifact links | `REQ_PLAT01_40` | Plan C, both business owners for shared boundaries, independent Codex and the human owner approve the same SHA. [Implementation](IMPLEMENTATION-PLAN-v1.0.md), [tests](TEST-PLAN-v1.0.md), [checklist](DELIVERY-CHECKLIST-v1.0.md), [ownership](FILE-OWNERSHIP.csv). |

### Allowed Files:

**MODIFY - sealed SEC overlay paths**

- `Masarak.API/Controllers/StudentAcademicController.cs`
- `Masarak.API/Extensions/GlobalExceptionMiddleware.cs`
- `Masarak.API/Hubs/LiveSessionHub.cs`
- `Masarak.API/Masarak.API.csproj`
- `Masarak.Infrastructure/Services/SessionService.cs`
- `Masarak.Tests/IntegrationTests/Security/LiveSessionAuthorizationTests.cs`

**MODIFY - implementation paths**

- `.gitignore`
- `Masarak.API/Controllers/AuthController.cs`
- `Masarak.API/Controllers/DevController.cs`
- `Masarak.API/Controllers/ParentReportsController.cs`
- `Masarak.API/Controllers/SecuredControllers.cs`
- `Masarak.API/Controllers/StudentAssessmentController.cs`
- `Masarak.API/Controllers/TeacherAssessmentController.cs`
- `Masarak.API/Controllers/ContentController.cs`
- `Masarak.API/Controllers/TeacherAnalyticsController.cs`
- `Masarak.API/Program.cs`
- `Masarak.Application/Interfaces/IAssessmentService.cs`
- `Masarak.Application/Interfaces/IContentService.cs`
- `Masarak.Application/Interfaces/IFileStorageService.cs`
- `Masarak.Infrastructure/Services/AI/AiAnalyticsService.cs`
- `Masarak.Infrastructure/Services/AssessmentService.cs`
- `Masarak.Infrastructure/Services/AzureBlobStorageService.cs`
- `Masarak.Infrastructure/Services/ContentService.cs`
- `Masarak.Infrastructure/Services/LocalFileStorageService.cs`
- `Masarak.slnx`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/pages/assessment/assignment-submissions/assignment-submissions.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/pages/assessment/exam-grader/exam-grader.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/pages/assessment/exam-grader/exam-grader.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/teacher/services/teacher-assessment.service.ts`
- `MasarkFront/MasarkFront-main/src/app/layouts/dashboard-layout/dashboard-layout.spec.ts`

**CREATE**

- `Masarak.Tests/IntegrationTests/Security/PlatformBoundaryTests.cs`

**DELETE** None.

=== END FILE ===
=== FILE: docs/improvement/COLLAB-01/v1.0/developer-b/EXM-01A-SECURITY-TIMING-CONCURRENCY/FEATURE-SPEC-v1.0.md ===
# EXM-01A - Exam security, timing and concurrency

| # | Requirement | Mandatory field | Specification |
|---|---|---|---|
| 01 | `REQ_EXM01A_01` | Task ID | `EXM-01A`, COLLAB-01 Plan B. |
| 02 | `REQ_EXM01A_02` | Feature title | Exam security, timing and concurrency. |
| 03 | `REQ_EXM01A_03` | Version and date | v1.0, 2026-12-03 UTC. |
| 04 | `REQ_EXM01A_04` | Release status | Proposed, pending approval, full PLAT-01 and ENR handoffs, INT-GATE-01 fixture readiness and approval of applicable EXM decisions. All new tests are `PLANNED / NOT EXECUTED`. |
| 05 | `REQ_EXM01A_05` | Accountable owner and plan | Eng. Ahmed Mehran, Plan B, source WP-1. |
| 06 | `REQ_EXM01A_06` | Reviewers and affected owners | Human owner approves. Developer A reviews ENR compatibility, Plan C custodians own shared contracts, and Codex reviews independently. |
| 07 | `REQ_EXM01A_07` | Source requirements | [Diagnostics](../../../../EXM-01-DIAGNOSTICS-v1.0.md), [WP-1 and test matrix](../../../../EXM-01-IMPLEMENTATION-PLAN-v1.0.md), [backend review](../../specialist-reports/backend-developer.md), [performance review](../../specialist-reports/performance-engineer.md). |
| 08 | `REQ_EXM01A_08` | Baseline | Observed `ai/sequential-setup`, HEAD `9133194adcf1c19de1d92ff7fb198cca40228af4`, with local modifications. Require the separately accepted ENR head, candidate SHA and SHA-256 baseline before dispatch. |
| 09 | `REQ_EXM01A_09` | Problem statement | Exam admission, authoring and writes can escape target scope or timing, and stale requests can overwrite newer answers. |
| 10 | `REQ_EXM01A_10` | Current implementation | `AssessmentService`, teacher and student assessment controllers, exam and student-exam repositories, `Exam`, `StudentExam`, `StudentAnswer` and `ExamTimerEnforcer`. |
| 11 | `REQ_EXM01A_11` | Verified root cause | Discovery ignores its window predicate, direct start omits target checks, questions are mutable after admission, and uniqueness alone cannot serialize lifecycle transitions or detect stale writes. |
| 12 | `REQ_EXM01A_12` | Goal and success metric | Zero unauthorized writes, one attempt per exam and student, one answer per question and attempt, and precisely one revision increment per accepted save. |
| 13 | `REQ_EXM01A_13` | Personas and roles | Owning and unrelated Teachers, eligible and ineligible Students, anonymous and wrong-role callers. EXM-01B consumes the Parent grade policy. |
| 14 | `REQ_EXM01A_14` | Preconditions | Accepted ENR contract and migration, ENR-02 eligibility and room closure, PLAT private upload and download handoff, explicit policy approval, INT-GATE-01 fixture readiness, synthetic identities, isolated SQL and granted leases. |
| 15 | `REQ_EXM01A_15` | Primary user journey | Create Draft, reopen owner detail, add valid questions, publish, discover and open as an eligible student, start, save and reconcile against the same attempt. |
| 16 | `REQ_EXM01A_16` | Alternate and negative journeys | Exercise wrong class, year or subject, foreign question or attempt, empty bank selection scope, early close, deadline equality, repeat submit and stale clear. Early close denies new starts while eligible in-flight attempts keep their original expiry. |
| 17 | `REQ_EXM01A_17` | In-scope behavior | Target entitlement, authoring guards, teacher-only key DTO, attempt recovery, UTC clock, SQL ordering, CAS and the temporary exam-upload pause. |
| 18 | `REQ_EXM01A_18` | Out-of-scope behavior | Assignments, enrollment and payment changes, exam deletion, reopening and retakes, private upload architecture, data backfill and visual redesign are separate scopes. |
| 19 | `REQ_EXM01A_19` | Business invariants | New definitions start Draft. The owner may edit and publish a valid definition with one or more questions. Repeat publish and close are idempotent, and any attempt freezes protected definition fields. Preserve single-choice `MCQ`. |
| 20 | `REQ_EXM01A_20` | Authorization and ownership | Bind exam/question and subject/bank pairs, the owning teacher and the owning student attempt. Validate the whole import before cloning. Enforce exact assignment and attempt ownership in discovery, start, resume, save and history. |
| 21 | `REQ_EXM01A_21` | Entitlement and linkage | Resolve User ID to Student ID, then require active target class/year placement and an account-owned, active, in-date subscription on an active plan. Use ENR-02 `AcademicSubjectEligibility` with `requireLiveClass: false`. Require each applicable PerSubject join on the matching placement and subscription. Empty required links deny the target with `403` where the broader existing `402` gate has passed. Preserve eligible broad FullClass, FullCurriculum and legacy Monthly access. |
| 22 | `REQ_EXM01A_22` | API and error contracts | Provide owner `GET /api/teacher/assessment/exams/{examId}`, recovery `GET /api/student/assessment/exams/{examId}/attempt`, idempotent start, canonical decimal-string `expectedRevision` and committed revision, and explicit clear. Retain safe `400`, `401`, existing `402`, `403` and `409` per source plan, plus bounded lock timeout `503`. Before approved release, `SubmitExamAsync`, `GetStudentExamResultAsync` and `GetStudentExamGradesAsync` expose status and timing only and omit keys, scores and feedback. Suppress early user-visible `ExamFullyGradedEvent` exposure. EXM-01B completes Parent and analytics projections and connected verification. |
| 23 | `REQ_EXM01A_23` | UI and navigation | Teacher detail supports the existing editor. EXM-01B integrates client routes, receipts, save recovery and countdown. |
| 24 | `REQ_EXM01A_24` | Accessibility and RTL | EXM-01B owns viewport and keyboard proof for the new API behavior through existing Arabic RTL routes. |
| 25 | `REQ_EXM01A_25` | Data model | Preserve unique `(ExamId, StudentId)` and `(StudentExamId, QuestionId)` identity. Keep revision-bearing clear rows. |
| 26 | `REQ_EXM01A_26` | Migration and persisted data | On accepted `20261121000000_AddHybridEnrollment`, `20261203000000_AddExamAnswerRevision` adds only `student_answers.Revision bigint NOT NULL DEFAULT 0`. Preserve ENR model, IDs and indexes. Assess legacy in-progress timestamps separately. |
| 27 | `REQ_EXM01A_27` | Concurrency and idempotency | The execution strategy wraps the whole transaction. Clear retry state before reacquiring locks. Serialize definition, attempt and answer mutations with bounded SQL lock waits in global exam, attempt and answer order. Use exam `UPDLOCK` for start and definition and attempt `UPDLOCK` for saves and finalization, acquiring exam first if both are needed. Use revision CAS and fresh-scope reconciliation for uncertain commit. |
| 28 | `REQ_EXM01A_28` | Time and timezone | Inject the inherited `TimeProvider`, normalize offset-bearing inputs to UTC, admit in `[StartTime, EndTime)`, cap expiry at `min(StartedAt + Duration, EndTime)` and stop voluntary writes at equality. Pass explicit instants to Domain. |
| 29 | `REQ_EXM01A_29` | Integration contracts | Preserve role policies and subscription middleware. EXM-01B connects the worker, finalizer and event delivery. |
| 30 | `REQ_EXM01A_30` | Security and secrets | Owner-scoped teacher draft detail may contain keys. Student attempt payloads omit keys and correctness and protected denials omit resource data. Reject a non-null exam `IFormFile` before any storage or answer mutation. Reject new FileUpload through AddQuestion, bank add and PublishExam. Preserve PLAT protected legacy downloads and assignment validation. |
| 31 | `REQ_EXM01A_31` | Privacy, retention and logging | Private responses avoid shared caches. Evidence uses synthetic keys and redacted diagnostics. Retained legacy file references use the PLAT protection contract and require an explicit release disposition. |
| 32 | `REQ_EXM01A_32` | Performance and reliability | Prove 20 starts converge without duplicate-key failures. Keep transactions bounded and outside provider I/O. Record SQL waits, retries and query counts. |
| 33 | `REQ_EXM01A_33` | Compatibility | Preserve broad-plan behavior, unique indexes and existing terminal rows under approved policy. Inspect imported PLAT tests and preserve compatible call shapes and intended assertions. Coordinate deployment with EXM-01B because saves gain a required revision. |
| 34 | `REQ_EXM01A_34` | Dependencies and sequence | Accept full PLAT-01, ENR-01R and ENR-02, including ENR schema under `C-001`, then deliver EXM-01A followed by EXM-01B for combined release. Hand off exact API, migration and security evidence. |
| 35 | `REQ_EXM01A_35` | Shared-file leases | `C-002` covers `StudentAnswer.cs`, `Context.cs`, the snapshot and the revision migration pair. `C-004-EXMA` covers the solution and isolated test project. `C-010-EXMA` covers the assessment service contract and controller paths. Inherit ENR-01R's `TryAddSingleton(TimeProvider.System)` and verify it at handoff. `Masarak.API/Extensions/ServiceCollectionExtensions.cs` is read-only for EXM-01A. [Lease register](../../integration/shared-file-leases.csv). |
| 36 | `REQ_EXM01A_36` | Decisions and architecture deviations | All six EXM business choices remain pending. `TimeProvider` replacing roadmap `IDateTimeProvider` is a separate architecture approval. [Decisions](../../12_DECISIONS_AND_RELEASE_BLOCKERS.md). |
| 37 | `REQ_EXM01A_37` | Risks and release blockers | P0 risks include target bypass, premature disclosure and write races. ENR schema drift, unresolved timestamps or legacy file access, and missing EXM-01B or connected release acceptance block release. |
| 38 | `REQ_EXM01A_38` | Acceptance and evidence matrix | Require `T_EXM_01`â€“`T_EXM_12`, `T_EXM_SQL_01`â€“`T_EXM_SQL_03`, supplemental `T_EXM_A_CONTRACT_01` and paired EXM-01B proof. [Gate commands](IMPLEMENTATION-PLAN-v1.0.md#gate-commands), [traceability](REQUIREMENT-TEST-TRACEABILITY.csv). |
| 39 | `REQ_EXM01A_39` | Rollout and rollback | Upgrade disposable SQL first, verify the exact delta and recovery point, and deploy API and UI together. If rolled back, keep the additive column and pause affected exam traffic under the approved procedure. |
| 40 | `REQ_EXM01A_40` | Required sign-offs and artifact links | Ahmed, ENR and Plan C custodians, independent Codex and human owner sign one candidate. [Plan](IMPLEMENTATION-PLAN-v1.0.md), [tests](TEST-PLAN-v1.0.md), [checklist](DELIVERY-CHECKLIST-v1.0.md), [ownership](FILE-OWNERSHIP.csv), [traceability](REQUIREMENT-TEST-TRACEABILITY.csv). |

### Allowed Files:

**MODIFY**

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
- `Masarak.slnx`

**CREATE**

- `Masarak.Infrastructure/Persistence/Migrations/20261203000000_AddExamAnswerRevision.cs`
- `Masarak.Infrastructure/Persistence/Migrations/20261203000000_AddExamAnswerRevision.Designer.cs`
- `Masarak.Tests.ExamLifecycle/Masarak.Tests.ExamLifecycle.csproj`
- `Masarak.Tests.ExamLifecycle/ExamLifecycleFixture.cs`
- `Masarak.Tests.ExamLifecycle/ExamLifecycleTests.cs`
- `Masarak.Tests.ExamLifecycle/ExamLifecycleSqlTests.cs`

**DELETE** None.

### Inherited DI and ownership alignment

EXM-01A inherits `TryAddSingleton(TimeProvider.System)` from ENR-01R. `Masarak.API/Extensions/ServiceCollectionExtensions.cs` is outside the EXM-01A write set. The implementation plan already reflects that boundary. The current ownership CSV contains a stale `C-005` `MODIFY` row for the DI file. The separate governance correction must remove that row and align the task-specific lease references before the package passes the scope parity gate. [Implementation plan](IMPLEMENTATION-PLAN-v1.0.md), [ownership CSV](FILE-OWNERSHIP.csv), [review finding](../../reviews/COLLAB-01-PLAN-REVIEW-v1.0.md).

=== END FILE ===
=== FILE: docs/improvement/COLLAB-01/v1.0/developer-b/EXM-01B-GRADING-RELEASE-UI/FEATURE-SPEC-v1.0.md ===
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
| 18 | `REQ_EXM01B_18` | Out-of-scope behavior | `EXM-GRD-ENTRY` owns the grading dashboard list-contract and link correction. The `GradingDashboard` â†’ `ExamGrader` entry using `exam.examId` for `:studentExamId` is held out of release until `EXM-GRD-ENTRY` lands. `grading-dashboard.component.html` and `teacher-assessment.model.ts` stay outside this write set. BRAND-01, new Parent UI, a new upload system, outbox, extra migrations, provider changes and global Playwright changes are separate scopes. |
| 19 | `REQ_EXM01B_19` | Business invariants | Voluntary submit and timed expiry use the same canonical score logic. Blank manual work contributes zero. Only nonblank manual answers require review. A legacy FileUpload answer with a nonblank `FileBlobName` or `FileUrl` counts as nonblank manual work even with null `AnswerText`, subject to safe protected-reference validation. Identical grading replay is idempotent and changed terminal replay conflicts. |
| 20 | `REQ_EXM01B_20` | Authorization and ownership | Owning teacher only for review, authorized owning student for results and a currently linked Parent via exact child User ID with year and target entitlement. Validate exact attempt and answer association before opening the protected attachment. |
| 21 | `REQ_EXM01B_21` | Entitlement and linkage | Apply EXM-01A's target policy to authorized public reads and writes. Expiry can finalize a previously admitted attempt after entitlement loss. |
| 22 | `REQ_EXM01B_22` | API and error contracts | Reuse the submit/result mapper. Before `Graded && utcNow >= Exam.EndTime`, expose status and timing with nullable scores, no answer rows, keys, marks or feedback. Apply the release rule to submit, result, student grades, Parent grades, analytics and user-visible events. Preserve grades envelopes and normalize valid `YYYY-YYYY+1` queries. `PendingAnswerDto.FileUrl` remains the PLAT protected route. |
| 23 | `REQ_EXM01B_23` | UI and navigation | Preserve `/dashboard/teacher/exams` and `/dashboard/teacher/assessment/exams/create`. Reuse `draftId` and restore keys and options. Restore the InProgress attempt, current question index, acknowledged answers and timer on reload. `selectExam()` confirms before discarding an active attempt. Autosave shows an Arabic error or offline banner with Â«Ø¥Ø¹Ø§Ø¯Ø© Ø§Ù„Ù…Ø­Ø§ÙˆÙ„Ø©Â». Support FillInBlank in the editor and student input. Legacy attachment resume shows a saved reference or safe error, and disabled new FileUpload shows the approved explanation. Render receipt, pending and released states and wire grader completion and return navigation. |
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
| 38 | `REQ_EXM01B_38` | Acceptance and evidence matrix | Execute `T_EXM_13`â€“`T_EXM_18`, `T_EXM_SQL_04`, `E2E_EXM_01`â€“`E2E_EXM_04`, `T_EXM_B_UI_01` and every EXM-01A case on the combined candidate. Run connected E2E against real loopback API and disposable SQL at all five viewports in row 24. Require ARIA and RTL evidence, unsuppressed axe, zero browser errors and authorized legacy-download proof for both `FileBlobName` and `FileUrl` fixtures. `E2E_EXM_04` uses a real authorized attempt URL and asserts `RouterLink` return navigation. The separate release gate requires the grading-list entry in row 37. [Gate commands](IMPLEMENTATION-PLAN-v1.0.md#gate-commands), [connected test plan](TEST-PLAN-v1.0.md), [traceability](REQUIREMENT-TEST-TRACEABILITY.csv). |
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

=== END FILE ===
=== FILE: docs/improvement/COLLAB-01/v1.0/developer-b/STU-01-PERSUBJECT-DASHBOARD/FEATURE-SPEC-v1.0.md ===
# STU-01 - PerSubject student dashboard

| # | Requirement | Mandatory field | Specification |
|---|---|---|---|
| 01 | `REQ_STU01_01` | Task ID | `STU-01`, COLLAB-01 Plan B. |
| 02 | `REQ_STU01_02` | Feature title | PerSubject dashboard placement states and authorized previews. |
| 03 | `REQ_STU01_03` | Version and date | v1.0, 2026-12-03 UTC. |
| 04 | `REQ_STU01_04` | Release status | Proposed, gated on ENR acceptance, the EXM-01B handoff, INT-GATE-01 fixture readiness and granted leases. All new tests are `PLANNED / NOT EXECUTED`. |
| 05 | `REQ_STU01_05` | Accountable owner and plan | Eng. Ahmed Mehran, Plan B, functional-only package on `feature/b/stu-01`. |
| 06 | `REQ_STU01_06` | Reviewers and affected owners | Developer A reviews the entitlement and checkout contract. Plan C owns Angular core and QA custody. Independent Codex reviews and the human owner approves. |
| 07 | `REQ_STU01_07` | Source requirements | [STU addendum](../../../../STU-01-PERSUBJECT-DASHBOARD-ADDENDUM-v1.0.md), [frontend review](../../specialist-reports/frontend-developer.md), [UI audit](../../specialist-reports/ui-ux-auditor.md), [QA review](../../specialist-reports/qa-e2e-engineer.md). |
| 08 | `REQ_STU01_08` | Baseline | Observed `ai/sequential-setup` at `9133194adcf1c19de1d92ff7fb198cca40228af4`, with local modifications. Require a sealed ENR contract and accepted EXM-01B SHA with a serial handoff for `student.service.ts`. [Dashboard baseline](../../../../STU-01-PERSUBJECT-DASHBOARD-ADDENDUM-v1.0.md). |
| 09 | `REQ_STU01_09` | Problem statement | Missing placement prevents dashboard loading and produces misleading generic errors or redirect. Placed students can miss an authorized subject or see obsolete sessions. |
| 10 | `REQ_STU01_10` | Current implementation | `StudentService.getDashboardData()` calls `getMyClass()` first, preview limits are in dashboard state and templates, and global `errorInterceptor` owns toast and redirect behavior. |
| 11 | `REQ_STU01_11` | Verified root cause | A class `404` ends initialization. The broad gate may produce `402`. Course preview caps at four, weekly rows are sliced before time/status filtering, and five fallbacks override RTL. |
| 12 | `REQ_STU01_12` | Goal and success metric | Show all five authorized test subjects, correct class, year and actual teachers, exactly the first three eligible sessions, and zero unwanted toasts, redirects or academic calls for unplaced scenarios. |
| 13 | `REQ_STU01_13` | Personas and roles | Placed PerSubject Student, placed other-plan Student, active unplaced Student and unplaced Student with inactive subscription status. |
| 14 | `REQ_STU01_14` | Preconditions | Student auth fixture, approved ENR-filtered course and schedule contracts, a fixed clock and a scoped error context. |
| 15 | `REQ_STU01_15` | Primary user journey | Open `/dashboard/student`, resolve subscription status and placement, load academic cards, and show authorized subject and teacher data and live/future preview. |
| 16 | `REQ_STU01_16` | Alternate and negative journeys | Cover expected `404` and `402`, genuine `500`, empty academic data, missing description, refresh into placement and unflagged caller behavior. Render active awaiting placement, neutral inactive state and a distinct retryable error. |
| 17 | `REQ_STU01_17` | In-scope behavior | Typed dashboard outcomes, scoped HTTP context, all PerSubject courses, filtered performance, ordered schedule, Arabic fallback direction and tests. |
| 18 | `REQ_STU01_18` | Out-of-scope behavior | Limit writes to dashboard methods, exact component paths and leased interceptor and mock hooks. Preserve EXM assessment methods in the handed-off service. Backend, routes, shell, contracts, theme, BRAND-01, provider flow and live-join authorization remain separately scoped. Any route or shell changes use the bounded Plan C lease. |
| 19 | `REQ_STU01_19` | Business invariants | Pending states show no academic detail. Subscription status cannot distinguish `PaidReview` from other inactive states. Only an eligible currently live card exposes Join. |
| 20 | `REQ_STU01_20` | Authorization and ownership | Keep authenticated Student boundaries and backend access. Browser fixtures prove response rendering and request suppression. |
| 21 | `REQ_STU01_21` | Entitlement and linkage | Use server-returned authorized course IDs as the PerSubject performance subject set. Courses and schedule responses supply their own teacher names. Show the actual assigned class and year and prefer Arabic course names. |
| 22 | `REQ_STU01_22` | API and error contracts | Use typed `/api/subscriptions/me` and `/api/student/my-class` outcomes plus existing courses, schedule, attendance and performance queries. Classify only the documented placement `404` and flagged `402 SUBSCRIPTION_REQUIRED` as contextual dashboard outcomes. Preserve unrelated failures and retry. |
| 23 | `REQ_STU01_23` | UI and navigation | Reuse the student dashboard, cards, skeleton, refresh, retry and empty states. Use Arabic placement wording for active unplaced and neutral subscription and placement wording for inactive. Preserve other-plan previews. |
| 24 | `REQ_STU01_24` | Accessibility and RTL | Fix all five Arabic LTR fallbacks. At `1440x900`, `1280x800`, `768x1024`, `767x800` and `390x844`, verify keyboard access, visible focus, computed RTL and no overflow in placed, pending and unavailable states. Assert three-badge wrapping at 1280px and narrow content at 768px. Use `role="alert"` for genuine errors, `role="status"` for contextual states and `aria-busy="true"` during refresh. |
| 25 | `REQ_STU01_25` | Data model | Typed ready, awaiting-placement and subscription-unavailable states in the Angular dashboard model. Consume existing API DTOs as supplied. |
| 26 | `REQ_STU01_26` | Migration and persisted data | Require zero schema change. Review the expected ENR base when using connected candidate evidence. |
| 27 | `REQ_STU01_27` | Concurrency and idempotency | Disable refresh while loading. Retry and refresh recheck current subscription status and placement, suppress stale responses and replace pending or error state on success. |
| 28 | `REQ_STU01_28` | Time and timezone | Compare session start and end instants to the fixture clock within the returned weekly window. Keep future Scheduled and current Live sessions that have yet to end. |
| 29 | `REQ_STU01_29` | Integration contracts | Reuse subscription status and academic APIs, default Student bootstrap and mocked network audit. Keep actual join behavior and server authorization. |
| 30 | `REQ_STU01_30` | Security and secrets | Gate academic requests until placement is known, keep interceptor exceptions dashboard-scoped and verify that unrelated failures propagate. |
| 31 | `REQ_STU01_31` | Privacy, retention and logging | Use synthetic Student and Teacher names and IDs. Keep test credentials out of screenshots and logs. Pending users expose no class or academic cards. |
| 32 | `REQ_STU01_32` | Performance and reliability | Make zero academic calls in expected pending states, preserve the other-plan preview limit, sort then take the first three eligible weekly rows, and reuse the retry path. |
| 33 | `REQ_STU01_33` | Compatibility | Other `getMyClass()` callers retain generic interceptor behavior. Preserve the ENR-02 checkout continuation context and keep FullClass preview and attendance endpoints compatible. |
| 34 | `REQ_STU01_34` | Dependencies and sequence | Require accepted ENR-01R and INT-GATE-01 fixture readiness. ENR-02 precedes EXM and releases the interceptor and mock harness. Start STU-01 only after EXM-01B hands off `student.service.ts` on the accepted SHA and Plan C grants the exact scope. |
| 35 | `REQ_STU01_35` | Shared-file leases | Apply `C-014-STU` to the exact placement context in `error.interceptor.ts`, `C-017-STU` to the QA-owned mock and browser paths, and `C-020-STU` to dashboard methods in `student.service.ts` after the EXM-01B seal. [Lease register](../../integration/shared-file-leases.csv). |
| 36 | `REQ_STU01_36` | Decisions and architecture deviations | Neutral inactive wording follows the verified API. Product approval is required for a later paid-review-specific signal or BRAND-01 changes. |
| 37 | `REQ_STU01_37` | Risks and release blockers | Block on context suppressing unrelated failures, false status, stale data or incorrect upstream filtering. `INT-03` supplies separate real-API proof. |
| 38 | `REQ_STU01_38` | Acceptance and evidence matrix | Require `T_STU_01`â€“`T_STU_05` at all five viewports, `T_STU_UNIT_01`, role-access rerun and responsive artifacts. Require zero serious or critical unsuppressed axe findings and zero browser errors. Record separate INT-03 connected evidence. [Gate commands](IMPLEMENTATION-PLAN-v1.0.md#gate-commands), [traceability](REQUIREMENT-TEST-TRACEABILITY.csv). |
| 39 | `REQ_STU01_39` | Rollout and rollback | Release on the accepted ENR contract after distinct connected evidence. Restore only STU changes if needed while preserving EXM-01A, EXM-01B and ENR edits. |
| 40 | `REQ_STU01_40` | Required sign-offs and artifact links | Ahmed, Developer A, Plan C custodians, independent Codex and human owner approve. [Plan](IMPLEMENTATION-PLAN-v1.0.md), [tests](TEST-PLAN-v1.0.md), [checklist](DELIVERY-CHECKLIST-v1.0.md), [ownership](FILE-OWNERSHIP.csv), [traceability](REQUIREMENT-TEST-TRACEABILITY.csv). |

### Allowed Files:

**MODIFY**

- `MasarkFront/MasarkFront-main/src/app/features/student/pages/dashboard/dashboard.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/pages/dashboard/dashboard.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/student/components/dashboard-cards/dashboard-cards.component.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/components/dashboard-cards/dashboard-cards.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/student/components/course-card/course-card.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/student/components/schedule-card/schedule-card.component.html`
- `MasarkFront/MasarkFront-main/src/app/features/student/services/student.service.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/models/student-class.model.ts`
- `MasarkFront/MasarkFront-main/src/app/features/student/models/student-dashboard.model.ts`
- `MasarkFront/MasarkFront-main/src/app/core/interceptors/error.interceptor.ts`
- `MasarkFront/MasarkFront-main/tests/e2e/helpers/mock-api.ts`

**CREATE**

- `MasarkFront/MasarkFront-main/src/app/features/student/services/student.service.spec.ts`
- `MasarkFront/MasarkFront-main/tests/e2e/specs/stu-01-persubject-dashboard.spec.ts`

**DELETE** None.

## COLLAB-01-FIX1 documentation handoff

### Allowed Files:

These six `MODIFY` paths are the entire documentation write scope for COLLAB-01-FIX1. The package allowlists above describe future implementation scope.

- `docs/improvement/COLLAB-01/v1.0/developer-a/ENR-01R-PAYMENT-SEATS/FEATURE-SPEC-v1.0.md`
- `docs/improvement/COLLAB-01/v1.0/developer-a/ENR-02-LIVE-PERSUBJECT/FEATURE-SPEC-v1.0.md`
- `docs/improvement/COLLAB-01/v1.0/features/PLAT-01-SECURITY-RECONCILIATION/FEATURE-SPEC-v1.0.md`
- `docs/improvement/COLLAB-01/v1.0/developer-b/EXM-01A-SECURITY-TIMING-CONCURRENCY/FEATURE-SPEC-v1.0.md`
- `docs/improvement/COLLAB-01/v1.0/developer-b/EXM-01B-GRADING-RELEASE-UI/FEATURE-SPEC-v1.0.md`
- `docs/improvement/COLLAB-01/v1.0/developer-b/STU-01-PERSUBJECT-DASHBOARD/FEATURE-SPEC-v1.0.md`

### Gate Commands:

Run `git diff HEAD --check` from the repository root and require exit `0`. Since the six specs are untracked at the observed baseline, also run the following documentation gate. Its input is the approved six-block bundle at `scratch/collab01-batches/fix-spec.bundle.md` and the six applied spec files. This command also compares the package write scopes and will fail against the current stale EXM-01A ownership row. Require exit `0` after the separate governance correction.

```powershell
@'
import csv
import re
from pathlib import Path

root = Path("docs/improvement/COLLAB-01/v1.0")
packages = {
    "ENR01R": "developer-a/ENR-01R-PAYMENT-SEATS",
    "ENR02": "developer-a/ENR-02-LIVE-PERSUBJECT",
    "PLAT01": "features/PLAT-01-SECURITY-RECONCILIATION",
    "EXM01A": "developer-b/EXM-01A-SECURITY-TIMING-CONCURRENCY",
    "EXM01B": "developer-b/EXM-01B-GRADING-RELEASE-UI",
    "STU01": "developer-b/STU-01-PERSUBJECT-DASHBOARD",
}

def read(path):
    return Path(path).read_text(encoding="utf-8-sig")

def require(condition, message):
    if not condition:
        raise SystemExit(message)

def scope(document):
    marker = "### Allowed Files:\n"
    require(marker in document, "Missing Allowed Files section")
    return re.split(r"(?m)^#{1,3} ", document.split(marker, 1)[1], maxsplit=1)[0]

def operations(section):
    pairs = []
    action = None
    for line in section.splitlines():
        heading = re.match(r"^\*\*(MODIFY|CREATE|DEL|DELETE)\b", line)
        if heading:
            action = "DELETE" if heading[1] == "DEL" else heading[1]
        if line.startswith("- `"):
            require(action, f"Missing operation for {line}")
            pairs.append((line.split("`")[1], action))
    return pairs

bundle = read("scratch/collab01-batches/fix-spec.bundle.md")
block_pattern = r"(?ms)^=== FILE: ([^\n]+) ===\n(.*?)^=== END FILE ===(?:\n|\Z)"
blocks = list(re.finditer(block_pattern, bundle))
expected_paths = {
    (root / package / "FEATURE-SPEC-v1.0.md").as_posix()
    for package in packages.values()
}
require(len(blocks) == 6 and {m[1] for m in blocks} == expected_paths,
        "Expected six unique, authorized file blocks")
require(not re.sub(block_pattern, "", bundle).strip(), "Content outside the six blocks")
contents = {m[1]: m[2] for m in blocks}

for token, package in packages.items():
    directory = root / package
    path = directory / "FEATURE-SPEC-v1.0.md"
    document = contents[path.as_posix()]
    require(read(path).rstrip("\n") == document.rstrip("\n"), f"Applied text differs: {path}")
    require(not any(line.endswith((" ", "\t")) for line in document.splitlines()),
            f"Trailing whitespace: {path}")
    require(not re.search(r"[\x00-\x08\x0b\x0c\x0e-\x1f\ufffd]", document),
            f"Control character or replacement character: {path}")

    numbers = [f"{i:02d}" for i in range(1, 41)]
    ids = [f"REQ_{token}_{number}" for number in numbers]
    rows = re.findall(r"(?m)^\| (\d{2}) \|([^\n]+)$", document)
    require([number for number, _ in rows] == numbers, f"Row sequence: {path}")
    for (number, cells), requirement_id in zip(rows, ids):
        fields = [cell.strip() for cell in cells.rstrip("|").split("|")]
        require(len(fields) == 3 and all(fields) and f"`{requirement_id}`" in fields[:2],
                f"Malformed row {number}: {path}")
    require(re.findall(r"\bREQ_[A-Z0-9]+_\d{2}\b", document) == ids,
            f"Unexpected or duplicate requirement IDs: {path}")

    trace = list(csv.DictReader(read(directory / "REQUIREMENT-TEST-TRACEABILITY.csv").splitlines()))
    require(sorted(row["Requirement ID"] for row in trace) == ids,
            f"Traceability ID mismatch: {path}")
    require(all(row["Acceptance Evidence IDs"].strip() for row in trace),
            f"Missing acceptance reference: {path}")

    for link in re.findall(r"\]\(([^)\n]+)\)", document):
        destination, _, _ = link.partition("#")
        require((directory / destination).is_file(), f"Missing link {link} from {path}")

    declared = operations(scope(document))
    ownership = list(csv.DictReader(read(directory / "FILE-OWNERSHIP.csv").splitlines()))
    owned = [(row["Path"], row.get("Operation") or row["Action"]) for row in ownership]
    plan = re.findall(r"(?m)^- `([^`]+)`\s*$",
                      scope(read(directory / "IMPLEMENTATION-PLAN-v1.0.md")))
    require(len(declared) == len({p for p, _ in declared}), f"Duplicate spec paths: {path}")
    require(sorted(declared) == sorted(owned), f"Ownership operations differ: {path}")
    require(sorted(p for p, _ in declared) == sorted(plan), f"Implementation plan differs: {path}")

    by_number = dict(rows)
    if token == "ENR01R":
        for lease in ("C-005-ENR01R", "C-008-ENR01R", "C-009-ENR01R", "C-019-ENR01R"):
            require(lease in by_number["35"], f"Missing {lease}: {path}")
        require("../../../../ENR-01-RELEASE-REVIEW-v1.0.md" in by_number["35"],
                "Wrong ENR-01R release review link")
    if token == "EXM01A":
        for contract in ("C-002", "C-004-EXMA", "C-010-EXMA", "TryAddSingleton(TimeProvider.System)"):
            require(contract in by_number["35"], f"Missing EXM-01A contract: {contract}")
        require(all(not p.endswith("/ServiceCollectionExtensions.cs") for p, _ in declared),
                "Unexpected EXM-01A DI write")
    if token == "EXM01B":
        require(any(p.endswith("/question-editor.component.html") and op == "MODIFY"
                    for p, op in declared), "Missing question editor write")
        for contract in ("EXM-GRD-ENTRY", "exam.examId", ":studentExamId"):
            require(contract in by_number["18"], f"Missing grading-entry disposition: {contract}")
        for contract in ("1440x900", "1280x800", "768x1024", "767x800", "390x844", "aria-modal", "RTL"):
            require(contract in by_number["24"], f"Missing accessibility criterion: {contract}")
        for contract in ("FileBlobName", "FileUrl", "E2E_EXM_04", "connected"):
            require(contract in by_number["38"], f"Missing connected evidence criterion: {contract}")
    if token == "STU01":
        for number in ("07", "08"):
            require("../../../../STU-01-PERSUBJECT-DASHBOARD-ADDENDUM-v1.0.md" in by_number[number],
                    f"Wrong STU-01 addendum link in row {number}")

print("PASS: six applied blocks, 240 ordered fields, 240 trace IDs, relative links and package write scopes")
'@ | python -B -
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
```

## TEST PLAN

The remediation test inputs are the approved bundle, the original run-4 and run-5 bundles, the six current shortened specs sealed before application, and each package's implementation plan, ownership CSV, trace CSV and test plan. Use the master catalog to review requirement-to-evidence references. [Review findings](../../reviews/COLLAB-01-PLAN-REVIEW-v1.0.md), [documentation gates](../../08_TESTING_AND_ACCEPTANCE_GATES.md), [master test catalog](../../tests/MASTER-TEST-CATALOG.md).

| Case | Fixture and execution | Pass criteria |
|---|---|---|
| FIX1-DOC-01 | Apply the structural gate to the approved bundle. In disposable copies exercise a missing block, duplicate block, additional path and text outside the blocks. | Exactly six complete authorized blocks, with the approved text reproduced in each destination. Every malformed bundle fails with a nonzero exit before acceptance. |
| FIX1-DOC-02 | Compare each restored table with its original bundle and sibling trace CSV. Test a missing row, duplicate ID and ID assigned to the wrong row. | Forty ordered fields and forty exact IDs per package, 240 of each overall, with zero duplicate, displaced or orphaned IDs. Every acceptance evidence ID or range resolves to a named case, documented alias or gate in the package or master catalog. |
| FIX1-DOC-03 | Resolve all relative links from each spec directory. Shorten a four-level source link by one level in a disposable bundle. | Every relative target resolves, including ENR review and both STU references. The bad-depth fixture fails. |
| FIX1-DOC-04 | Compare spec operations with ownership rows and exact paths from the sibling implementation plan. Exercise the current EXM-01A CSV, a corrected disposable copy and a fixture that grants EXM a DI write. | The current CSV fails parity. The corrected CSV and plan match the 20 EXM-01A paths exactly, and a DI grant fails. The other five path sets match their plans and ownership CSVs. The ENR-01R and EXM-01A lease references reconcile to the task-specific entries in the shared register before promotion. |
| FIX1-DOC-05 | Compare each current abbreviated spec with the corresponding restored rows and review finding. Use source-distinct exam and attempt IDs for the grading contract review and two legacy attachment records, one with `FileBlobName` and one with `FileUrl`. | Cross-review decisions survive in each restored table. EXM-01B includes the editor template, permitted direct-attempt connected test and return link, and an explicit natural-entry release hold with owner and closure criteria. The five-view connected contract includes both attachment cases, Arabic RTL and named modal behavior. |
| FIX1-DOC-06 | Have the local runner compare before and after SHA-256 manifests for the six specs and verify the workspace inventory against the sealed baseline, including existing untracked documents. | Exactly the six authorized targets change under FIX1. Seal the candidate and obtain an independent review. |

The read-only planning checks confirmed 40 baseline and 40 trace IDs in each package, with no missing ID mappings or empty evidence references. The corrected original link depths resolve locally. The current ownership and implementation plan path sets match for five packages. The sole path mismatch is the EXM-01A DI row described above. `git diff HEAD --check` exited `0` and reported existing line-ending conversion warnings. No files were modified. The post-application documentation gate and all application, SQL, browser and provider gates remain pending.

If a gate fails, record the command, native exit and first failed assertion. Quarantine the candidate and compare with the sealed inputs. Repair an in-scope row, link or boundary in at most two targeted attempts and rerun all documentation gates after each repair. Send an out-of-scope CSV, tracker, lease or catalog discrepancy to the separate governance task. Resume strict parity verification after that correction lands. Preserve the grading release hold until the connected list-to-attempt evidence passes on the approved release candidate.

## ANTIGRAVITY BRIEF

Execute `COLLAB-01-FIX1` only after the human owner approves the exact six-block candidate and its documentation write scope. Apply one `MODIFY` operation to each of the six paths listed in the **COLLAB-01-FIX1 documentation handoff**. Obtain that approved bundle as input and validate its literal path delimiters before applying it. Treat the package-level allowlists as feature specifications. The generic single-plan extractor in `scripts/ai-workflow/codex-orchestrate.ps1` reads the first `### Allowed Files:` heading, so use the approved six-path manifest and a bundle-aware application step for this task.

Seal the before-state SHA-256 hashes and workspace inventory before any write. Use the feature-spec blocks in `scratch/collab01-batches/run-4.bundle.md` and `scratch/collab01-batches/run-5.bundle.md` as the complete field baselines. Reconcile all six against the sealed current specs and `docs/improvement/COLLAB-01/v1.0/reviews/COLLAB-01-PLAN-REVIEW-v1.0.md`. Preserve the approved bundle's 40 numbered fields and 40 `REQ_*` IDs per package. Keep the ENR-01R task leases and corrected review link, both STU-01 addendum links, EXM-01A's inherited clock and read-only DI file, and EXM-01B's question editor scope, attachment preservation, connected viewport and ARIA/RTL criteria, and `EXM-GRD-ENTRY` release hold.

Apply changes only to the six approved specs. Scope the execution to documentation, with zero source, test, ownership CSV, implementation-plan, tracker, runner, database or provider changes. The known EXM-01A CSV discrepancy belongs to the separate governance correction. Surface it as a parity failure and require a fresh successful gate after that correction. Keep runtime gate results marked planned. Run the documentation commands, execute the negative fixtures outside the candidate, capture native exit codes and before/after manifests, and return the exact paths, blocked items and candidate identity for independent review.

=== END FILE ===
