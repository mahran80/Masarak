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
