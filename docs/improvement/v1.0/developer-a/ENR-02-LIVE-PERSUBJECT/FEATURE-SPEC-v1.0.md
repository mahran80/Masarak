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
| 38 | Acceptance and evidence matrix | `REQ_ENR02_38` | Execute `T_ENR_REM_08`–`T_ENR_REM_09`, `T_SEC_ROOM_10`–`T_SEC_ROOM_12`, cache and notification regressions and the exact mocked UI case IDs at five widths. Require RTL and accessibility evidence with unsuppressed axe. Keep connected real-API and Agora test-project evidence independently identified. [Gate commands](IMPLEMENTATION-PLAN-v1.0.md#gate-commands), [traceability](REQUIREMENT-TEST-TRACEABILITY.csv). |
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
