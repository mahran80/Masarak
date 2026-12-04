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
| 07 | Source requirements | `REQ_ENR01R_07` | Carry forward the original `T_ENR_01`–`T_ENR_12` cases, the Plan A remediation ledger and the specialist refund and contention findings. [ENR plan](../../../../ENR-01-IMPLEMENTATION-PLAN-v1.0.md), [Plan A](../../03_DEVELOPER_A_PLAN.md), [test investigation](../../specialist-reports/unit-test-engineer.md). |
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
| 32 | Performance and reliability | `REQ_ENR01R_32` | Pass `PERF-ACC-A1`–`PERF-ACC-A3`. Keep provider I/O outside placement transactions and bound worker batch size and cadence. |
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
