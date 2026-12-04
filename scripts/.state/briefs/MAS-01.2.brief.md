> **Task:** MAS-01.2 — Remediation Addendum v1.4   > **Role:** Implementer and bounded validator. Codex remains architect/reviewer.   > **Initial action:** Confirm explicit developer implementation approval and exclusive write ownership. Do not treat receipt of this brief as approval. > > **Read first** > > - `AGENTS.md` > - `docs/improvement/MAS-01.2-PLAN-v1.4.md` > - `docs/improvement/MAS-01.2-TEST-PLAN-v1.4.md` > - `docs/improvement/MAS-01.2-REVIEW-v1.4.md` > - `docs/improvement/MAS-01.2-PLAN-ADDENDUM-v1.4.md`, or the exact approved document supplied by the runner > - `scratch/pre_implementation_manifest.json` > > The review verdict is REJECTED. Your job is focused closure of the remaining harness defects, not a redesign. > > **Only writable implementation files** > > 1. `MasarkFront/MasarkFront-main/playwright.config.ts` > 2. `MasarkFront/MasarkFront-main/tests/e2e/helpers/mock-api.ts` > 3. `MasarkFront/MasarkFront-main/tests/e2e/fixtures/auth.fixture.ts` > 4. `MasarkFront/MasarkFront-main/tests/e2e/specs/auth.spec.ts` > 5. `MasarkFront/MasarkFront-main/tests/e2e/specs/role-access.spec.ts` > 6. `MasarkFront/MasarkFront-main/tests/e2e/specs/visual-baseline.spec.ts` > > No new authored files. No production, backend, dependency, manifest, baseline, or `.gitignore` changes. Preserve all pre-existing dirty work. Do not stage, commit, push, reset, or switch branches. > > **Preserve** > > - One context HTTP dispatcher. > - Exact frontend/backend origin policy and two exact stylesheet exceptions. > - Local native WebSocket denial with code 1008. > - Existing 29 auth, 45 role-access, and 5 visual tests per project. > - Four projects, 316 discovered tests, twenty baseline PNGs. > - Zero retries, disabled snapshot updates, zero-pixel screenshot tolerance. > - 5000ms assertions and existing test/server budgets. > > **Resolve contract decisions before dependent implementation** > > The teacher dashboard sends full ISO timestamps; the requested date-only regex rejects them. Obtain the approved D01 disposition from the runner. Do not normalize requests or modify production code to hide the discrepancy. > > The actual negotiation route is `/hubs/notifications/negotiate?negotiateVersion=1`. Apply authentication and payload checks there; do not add the task-named alias. > > The requested strict OPTIONS policy excludes query strings and SignalR-specific headers. Implement that policy only with its recorded approval and prove browser compatibility. If it prevents existing traffic, stop for a decision. > > Actual student/parent roots are `app-student-dashboard-page` and `app-parent-dashboard`. Include them in all-root exclusion checks alongside the four names in the task. > > **Implement four areas** > > 1. **Shared audit lifecycle:** collect console/page errors, failed requests, unexpected HTTP responses, routing and diagnostic tasks. Attribute every ledger entry. Replace broad suppression with exact scenario/action/request/URL/method/status/count matching. Finalize default, bootstrap, manual, pre-warm, and probe contexts. Attach diagnostics on assertion-only failure using real test status. Preserve primary errors and explicitly detach listeners. > 2. **Strict contracts:** validate known-path OPTIONS, negotiate authorization before 200, exact login/logout JSON bodies and content types, approved teacher dates and multiplicity, and zero query on query-free endpoints. Rejections must be locally fulfilled and audited. > 3. **Publication/responses/history:** publish role state only after bootstrap context closure and clean final audit. Derive response status/completion from browser events. Settle old held requests when scenarios change or cleanup begins. Strengthen the existing 25 history cases with popstate, document identity, history-state/traversal records, exact URLs, complete storage, all-root DOM exclusion, transient-mount detection, and action-scoped request exclusions. > 4. **Runtime/visual readiness:** remove eval-based require adapters; use typed ordinary Node loading. Correct `waitForFunction(..., undefined, { timeout: 5000 })`. Bound font readiness, handle animation cancellation specifically, reject unexpected animation failures, and prove geometry stability after double RAF. Preserve frozen screenshot inputs. > > **Probe implementation** > > Implement `runCodexRegressionProbes()` and `runBrowserNegativeControls()` as named exports in the existing helper. They must exercise production harness functions and must not register additional tests. > > Required deterministic probes: > > - P01 invalid known-path OPTIONS. > - P02 invalid negotiate Bearer/Origin/body. > - P03 login extra property/query. > - P04 logout extra property/query. > - P05 invalid/duplicate/extra teacher-date query. > - P06 forbidden admin/dashboard query and other query-free endpoints. > - P07 unrelated HTTP 500 console diagnostic. > - P08 unrelated NotificationHub-prefixed diagnostic. > - P09 failed status with clean audit still attaches diagnostics. > - P10 replacing held-login settles the previous request. > > Include the positive and independent negative variants specified in the approved test plan. A single combined-invalid request is insufficient. > > Browser controls must prove origin/CDN isolation, exact socket code/reason/state, requestfailed/unexpected-response collection, assertion-only attachment, setup/worker first-failure preservation, and visual readiness failures. Retain NetLog and independent connection evidence. Do not mistake API-request fixtures for browser routing evidence. > > **Validation commands** > > Use the existing bundled Node executable from the frontend root. > > Run both explicit strict six-file compilations from the addendum: CommonJS and NodeNext. Run the session-only probe loader for `functions`, then `browser`. Run discovery and require 316 tests. > > Target history with: > > ```powershell > .\node-v22.14.0-win-x64\node.exe node_modules/@playwright/test/cli.js test ` >   tests/e2e/specs/auth.spec.ts tests/e2e/specs/role-access.spec.ts ` >   --grep 'TC-E2E-(AUTH|GUARD)-HISTORY-' ` >   --retries=0 --update-snapshots=none > ``` > > Require 100 passes. > > Target visuals with: > > ```powershell > .\node-v22.14.0-win-x64\node.exe node_modules/@playwright/test/cli.js test ` >   tests/e2e/specs/visual-baseline.spec.ts ` >   --retries=0 --update-snapshots=none > ``` > > Require twenty passes. Run: > > ```powershell > npm run build -- --configuration development > ``` > > All positive supervising gates must exit 0. Deliberately failing children must fail for their specified reason, with retained diagnostics. > > **Mandatory stop before expensive gates** > > Freeze the candidate and hand it to an independent read-only Codex reviewer using `gpt-6-astra`, high reasoning. > > Do not run either full gate until that review confirms defect resolution and the developer explicitly authorizes the final pair. > > After authorization only: > > ```powershell > .\node-v22.14.0-win-x64\node.exe node_modules/@playwright/test/cli.js test ` >   --retries=0 --update-snapshots=none > ``` > > Then, only if it passes 316/316: > > ```powershell > .\node-v22.14.0-win-x64\node.exe node_modules/@playwright/test/cli.js test ` >   --repeat-each=3 --retries=0 --update-snapshots=none > ``` > > Require 948/948 on identical candidate hashes. No replacements, hidden retries, shards, or batches substituting for these gates. > > **Budget and historical truth** > > Two repair cycles are already consumed; only one remains. > > Record full-matrix attempts `5324`, `5625`, `5641` and repeatability attempts `5328`, `5605`, `5645`. A44 remains historically FAIL. Any new developer authorization is a separate exception. > > The 27-entry manifest proves preservation of its listed entries, especially twenty PNGs and E2E `.gitignore`. Repository-wide preservation requires starting/final Git/index evidence plus protected untracked content comparisons. > > **Stop conditions** > > Stop on unresolved contract incompatibility, out-of-scope changes, missing independent network evidence, concurrent editing, exhausted repair budget, intermediate-review rejection requiring another cycle, either expensive-gate failure, or any candidate change after full-matrix execution. > > Preserve failures. Do not weaken assertions, broaden exceptions, raise timeouts, regenerate snapshots, or discard evidence. > > **Completion report** > > Report candidate identity, exact modified files, implemented fixes, all probe/control results, exact commands and exit codes, history/visual counts, final gate records if authorized, preservation comparisons, repair/invocation ledgers, A01–A47 dispositions, known blockers, independent review outcome, and the developer decision still required. > > Stop after the approved task and await the developer’s next instruction. # MAS-01.2 â€” Remediation Addendum v1.4

**Document:** `docs/improvement/MAS-01.2-PLAN-ADDENDUM-v1.4.md`  
**Date:** 2026-11-18  
**Status:** Proposed; implementation and final execution require the approvals defined below.  
**Scope:** Focused remediation of the rejected MAS-01.2 v1.4 test harness.  
**Deliverable:** This addendum, its embedded test plan, and the self-contained Antigravity brief.

## Executive Summary, Authority, and Approval Boundary

Remediate the existing harness within six TypeScript files. Preserve the single-context HTTP dispatcher, exact-origin policy, local WebSocket closure with code `1008`, existing test identities, 316-test inventory, and twenty frozen baseline PNGs.

The remediation addresses A09â€“A19, A21, A22, A24, A25, A27â€“A29, A31, A33, A42, A44, and A46. Other criteria remain preservation or evidence obligations; they are not invitations to redesign already verified behavior.

Authority, in descending order:

1. Explicit developer decisions concerning this addendum.
2. This taskâ€™s requirements and approved addendum.
3. `docs/improvement/MAS-01.2-PLAN-v1.4.md`.
4. `docs/improvement/MAS-01.2-TEST-PLAN-v1.4.md`.
5. `docs/improvement/MAS-01.2-REVIEW-v1.4.md`, whose verdict remains **[REJECTED]** until superseded by a new review.
6. Discovery and master-plan documents for established repository context.

This document does **not** authorize implementation, dispatch Antigravity, or authorize expensive gates. The repository instructions require explicit implementation approval and one writer at a time.

### Verified local facts

| Evidence | Finding |
|---|---|
| Six permitted TypeScript files | Inspected directly; the reported audit, publication, response-tracking, history, and visual defects remain present. |
| Installed packages | TypeScript `5.9.3`; Playwright `1.65.0`. |
| Existing Node executable | `MasarkFront/MasarkFront-main/node-v22.14.0-win-x64/node.exe` exists. |
| Historical manifest | Contains 27 entries. |
| Protected manifest entries | All twenty baseline PNGs and E2E `.gitignore` currently match recorded SHA-256 hashes and lengths: **21 checked, zero mismatches**. |
| Git tracking | Only `playwright.config.ts` is tracked among the six permitted files. |
| Worktree | Contains pre-existing changes outside this task, including application unit tests and root `.gitignore`; preserve them. |
| Validation performed for this document | Read-only source inspection, Git inventory inspection, and protected-manifest hash/length comparison. |
| Not performed | Implementation, compilation, browser probes, discovery execution, build, full matrix, or repeatability. |

### Contract discrepancies requiring an explicit disposition

These discrepancies must remain visible. Do not resolve them by silently weakening validation or changing production code.

| ID | Requested requirement versus local evidence | Required disposition |
|---|---|---|
| D01 | The requested teacher-session format is `^\d{4}-\d{2}-\d{2}$`. However, `src/app/features/teacher/teacherComponent/teacher.ts` constructs full timestamps with `toISOString()`, and original plan Â§9.4 requires `2026-11-11T22:00:00.000Z` through `2026-11-12T21:59:59.999Z`. | **Blocking contract decision.** Retaining the requested date-only rule rejects current dashboard traffic. Either explicitly revise the requirement to strict existing timestamps, or retain date-only validation and hold closure pending a separately approved consumer change. Neither production changes nor request rewriting are authorized here. |
| D02 | The task names `/api/notifications/hub/negotiate`; the application, current mock, and original registry use `/hubs/notifications/negotiate?negotiateVersion=1`. | Apply negotiation remediation to the actual registered route. Keep the task-named, unregistered route rejected as unknown. Do not introduce an alias without approval. |
| D03 | The requested OPTIONS policy requires no query and only `Authorization, Content-Type`. The original plan allows operation queries and SignalR headers. Installed SignalR adds `X-Requested-With` and its user-agent header. | Implement the explicitly requested strict validator, but require browser integration evidence. If actual preflights require excluded queries/headers, stop for a contract decision; do not strip headers, rewrite requests, or widen the policy silently. |
| D04 | The requested root names include `app-student` and `app-parent`; actual dashboard roots are `app-student-dashboard-page` and `app-parent-dashboard`. | Assert all four named selectors **and** the actual student/parent selectors. Assertions against nonexistent tags alone are insufficient. |
| D05 | `/api/student/dashboard` is an illustrative requirement path, not a registered harness endpoint. | Keep it rejected with `404`. Apply query-free validation to actual student endpoints, especially `my-class` and `courses`. |

**Current planning disposition:** D01 prevents claiming that all requested contracts and the existing 316-test matrix can simultaneously pass within the frozen production scope. No answer to a clarification request is assumed to be approval.

## Scope and Preservation

### Allowed Files:

Exactly these six existing TypeScript files may be modified during approved implementation:

1. `MasarkFront/MasarkFront-main/playwright.config.ts`
2. `MasarkFront/MasarkFront-main/tests/e2e/helpers/mock-api.ts`
3. `MasarkFront/MasarkFront-main/tests/e2e/fixtures/auth.fixture.ts`
4. `MasarkFront/MasarkFront-main/tests/e2e/specs/auth.spec.ts`
5. `MasarkFront/MasarkFront-main/tests/e2e/specs/role-access.spec.ts`
6. `MasarkFront/MasarkFront-main/tests/e2e/specs/visual-baseline.spec.ts`

| File | Bounded modification purpose |
|---|---|
| `playwright.config.ts` | Unique evidence paths and strictly validated opt-in control configuration; preserve ordinary projects, inventory, timeouts, dispatcher setup, and snapshot policy. |
| `mock-api.ts` | Shared audit lifecycle, endpoint validation, observed response tracking, safe latch ownership, audited pre-warm, runtime adapter, and internal regression/control functions. |
| `auth.fixture.ts` | Fixture ownership and teardown, bootstrap publication ordering, complete authentication checks, context parity, timeout argument correction. |
| `auth.spec.ts` | Existing authentication assertions, manual-context finalization, five history cases, and opt-in browser controls within existing owners. |
| `role-access.spec.ts` | Existing guard assertions and twenty history cases. |
| `visual-baseline.spec.ts` | Bounded font/animation/image readiness, measured geometry stability, and controlled negative checks using existing visual owners. |

The Markdown deliverable is planning material, not a seventh implementation file. This response does not write it to disk.

Forbidden changes include:

- `src/app/**`, backend code, dependencies, package manifests, lockfiles, and infrastructure.
- Baseline PNGs and `tests/e2e/.gitignore`.
- New authored helper scripts, test files, configuration files, or executable files disguised as generated artifacts.
- Commits, staging, resets, branch changes, or modifications to existing teammate work.

Generated evidence may use unique directories under:

```text
tests/e2e/.artifacts/mas-01.2-v1.4/
```

Existing authentication, build, and cache output locations remain available only for their established generated outputs.

### Preservation evidence

The historical 27-entry manifest proves preservation only for its listed files. In particular, it establishes the twenty PNGs and E2E `.gitignore`; it does not establish repository-wide preservation.

Before implementation and after validation, retain:

- Git status with individual untracked paths.
- Working-tree and index diffs.
- Tracked-path and index-entry inventories.
- Starting/final hashes for the six permitted files.
- Starting/final hashes for protected, pre-existing untracked source and documentation.
- Historical manifest comparisons for the 21 immutable entries.

Git status alone cannot detect content changes within an already-untracked file. Supplement Git evidence with content hashes. Do not inspect secret-file contents or production credentials.

## Area 1: Unified Audit & Context Lifecycle

**Primary files:** `mock-api.ts`, `auth.fixture.ts`, `auth.spec.ts`.

### Shared lifecycle contract

Extend the existing controller rather than adding another routing framework.

Representative signatures:

```typescript
interface AuditIdentity {
  runId: string;
  projectName: string;
  workerIndex: number | null;
  testId: string;
  purpose: ContextPurpose;
}

interface DiagnosticSink {
  attach(
    name: string,
    options: { body: string; contentType: string },
  ): Promise<void>;
}

interface FinalizeOptions {
  closeContext: boolean;
  failed: boolean;
  primaryError?: unknown;
  sink: DiagnosticSink;
}

interface AuditOutcome {
  contextClosed: boolean;
  violations: readonly AuditViolation[];
  diagnosticsAttached: boolean;
}

interface MockApiController {
  // Preserve existing public operations where practical.
  finalize(options: FinalizeOptions): Promise<AuditOutcome>;
  assertAuditClean(): Promise<void>;
}
```

Define supporting types in the permitted helper file. Use `unknown` with narrowing, not explicit `any`.

All contexts must use the same collector and finalization implementation:

| Context | Owner and diagnostic destination |
|---|---|
| Default test | Automatic fixture; real `testInfo`. |
| Bootstrap | Storage-state generator; attach through initiating test where available and retain bootstrap identity. |
| Manual | Existing isolation test; real `testInfo`, distinct context IDs. |
| Pre-warm | Global setup; generated structured diagnostic sink. |
| Probe | Isolated control owner; probe ID and structured results. |

Assign real test IDs to test/manual contexts. Use explicit synthetic owner IDs for setup/bootstrap/probe operations without an applicable Playwright test. Do not leave every ledger entry with `testId: null`.

### Event collection

Install collectors before the first navigation or request:

- `console`, including argument inspection and source location.
- `pageerror`.
- Context `requestfailed`.
- Context `response`, including unexpected `4xx` and `5xx`.
- Request completion/failure events.
- Route-handler promises and asynchronous diagnostic-processing promises.
- Context/page closure failures.

Resolve HTTP page identity from the requestâ€™s frame where available. Mark genuinely frameless requests as context fallback with a reason; do not invent page attribution.

Every API dispatch must also produce a structured network-ledger entry. Preserve request, scenario, context, page, action, method, URL, and decision identity.

### Exact expected-error matching

Replace every broad suppression involving `401`, `404`, `500`, logout text, or NotificationHub prefixes.

An expected response failure must bind to:

```typescript
interface ExpectedResponseFailure {
  actionId: string;
  scenario: MockScenario;
  pageId: string;
  method: 'POST';
  url: string;
  status: 401 | 500;
  count: 1;
}
```

Requirements:

1. Declare before the action.
2. Match exact origin/path/query, method, scenario, page, and observed request identity.
3. Consume exactly once.
4. Reject additional occurrences and missing mandatory occurrences.
5. Retain expected events in diagnostics.
6. Preserve expectations after scenario transitions until reconciled.

Console matching must additionally verify exact text or argument structure and source location.

For disabled SignalR startup:

- Require a valid, browser-observed negotiation response containing the exact disabled-realtime error.
- Match the exact library diagnostic.
- Match the applicationâ€™s first argument and accompanying error message exactly.
- Tie each diagnostic sequence to a particular negotiation attempt.
- Preserve the original lifecycle-specific startup bounds; do not increase them to obtain green tests.

An unrelated error with the same prefix or status text must fail.

Where Chromium emits an optional resource-console diagnostic, declare a specific `0..1` allowance tied to one exact response. The mandatory response itself still has an exact count. Optional console behavior must not authorize arbitrary extra messages.

### Finalization and error preservation

Use this ordering:

1. Freeze new harness actions.
2. Release or abort held requests.
3. Drain tracked route, response, and diagnostic tasks within one bounded deadline.
4. Record outstanding requests.
5. Capture available URL, storage, DOM, history, and ledger diagnostics.
6. Close contexts owned by this lifecycle.
7. Collect closure and late diagnostic failures.
8. Reconcile expectations and violations.
9. Attach final structured diagnostics when the test failed or auditing failed.
10. Detach listeners using the original callback references.
11. Return or throw without replacing the primary failure.

`finalize()` must be idempotent. Repeated calls must not close twice, attach duplicate diagnostics, or silently discard the original outcome.

Use actual `testInfo.status`, `testInfo.expectedStatus`, and `testInfo.errors`; do not infer ordinary assertion failure solely from `catch` around fixture `use()`.

An assertion-only failure with otherwise clean auditing must still receive `test-diagnostics.json`.

Do not ignore rejected results from `Promise.allSettled()` when closing manual contexts.

### Default-fixture ownership

Ensure audit installation precedes page activity and finalization occurs while useful diagnostics remain obtainable.

Avoid double ownership of Playwrightâ€™s context. If context ownership must be made explicit through an overridden context fixture, preserve resolved project options, storage state, and trace/screenshot behavior. Review fixture dependency and teardown ordering as part of A11/A15.

### Pre-warm

Keep the existing default global-setup export in `mock-api.ts`.

Change its signature to accept resolved configuration:

```typescript
export default async function globalSetup(
  config: FullConfig,
): Promise<void>;
```

Requirements:

- Use resolved primary-project launch/context options.
- Keep guest route visits sequential.
- Use a fresh audited context for each role journey.
- Observe login, dashboard, profile, and logout responses.
- Finalize each context before continuing.
- Publish completion evidence only after all contexts and the browser close successfully.
- Record actual journeys and completed response sets, not only `routesWarmed: 8`.
- A setup failure must prevent test-worker dispatch.

Place shared context-option selection in `mock-api.ts` and re-export it from the fixture if necessary. Global setup must not import the fixture.

## Area 2: Strict Mock API Contracts

**Primary file:** `mock-api.ts`.

### Validation architecture

Keep one context HTTP dispatcher and the existing endpoint registry.

Separate request inspection and validation from fulfillment:

```typescript
interface ContractRequest {
  method: string;
  url: URL;
  headers: Readonly<Record<string, string>>;
  rawBody: string | null;
}

type ContractResult =
  | { ok: true; role: Role | null }
  | {
      ok: false;
      status: 400 | 401 | 403 | 404 | 405;
      code: string;
      reason: string;
    };

function validateContract(request: ContractRequest): ContractResult;
```

The dispatcher and deterministic probes must call the **same** validation implementation. A probe-only duplicate validator is unacceptable.

Validation rejection must produce a local response and an audit violation. Negative probes may inspect those violations in isolated contexts; ordinary contexts must fail on them.

Use deterministic rejection precedence:

1. Destination/path.
2. Method.
3. Origin policy.
4. Protected Bearer and role authorization.
5. Query, content type, and body.
6. Scenario-specific response.

### OPTIONS

For known paths, enforce the requested addendum policy:

- Exact frontend `Origin`.
- Requested method is one of `GET, POST, OPTIONS` and permitted for the registered operation.
- Requested header names are a case-insensitive subset of `Authorization, Content-Type`.
- Reject malformed lists, duplicate header tokens, unknown headers, and empty tokens.
- Zero query parameters.
- Zero body bytes.
- No actual Bearer requirement for preflight.

A valid preflight returns `204`. Response CORS headers must reflect only validated policy and must not grant authorization to invalid origins.

Use:

- `403` for invalid origin or preflight method/header policy.
- `400` for forbidden query/body.
- `404` for unknown paths.

**D03 remains an integration checkpoint.** Do not claim automatic browser preflight interception merely because direct validator probes pass.

### Negotiation

Apply to the actual registered path:

```text
POST https://localhost:49179/hubs/notifications/negotiate?negotiateVersion=1
```

Before returning `200`, require:

- Exact frontend Origin.
- Exact synthetic Bearer token.
- Exactly one `negotiateVersion=1`.
- No other query.
- Empty request body.
- Correct method.

Missing/invalid Bearer returns `401`; invalid Origin returns `403`. For the requested negotiation negative control, classify a prohibited negotiation payload as `403` policy rejection, with a distinct violation code.

A valid request retains:

```json
{"error":"MAS-01.2 realtime disabled"}
```

It never establishes or authorizes a WebSocket connection.

The unregistered task-named alias remains `404`, with an explicit evidence note.

### Login and logout

Require JSON media type `application/json`, allowing a valid charset parameter.

Reject malformed JSON, arrays, null, primitives, missing properties, additional properties, and unexpected queries with `400`.

| Endpoint | Exact body |
|---|---|
| Login | `{ "email": string, "password": string }` |
| Logout | `{ "refreshToken": string }` |

Login credential validity remains scenario-driven after structural validation.

Logout requires the exact refresh token corresponding to the authenticated synthetic Bearer role. Assert full request-body equality, not only token presence.

### Teacher-session query

Common requirements regardless of the D01 decision:

- Exactly two keys: `from` and `to`.
- Each occurs exactly once.
- No unknown keys.
- Reject empty values and invalid dates.
- Validate the approved fixed-day semantics.

Under the taskâ€™s requested date-only contract, require:

```regex
^\d{4}-\d{2}-\d{2}$
```

Validate actual calendar dates after the regex; reject values such as `2026-02-30`. Use the fixed Cairo date `2026-11-12` for the date-only positive fixture.

**Do not truncate production timestamps to make this pass.** Until D01 is resolved, the date-only implementation cannot support the current teacher dashboard and final gates remain blocked.

If the developer explicitly chooses the existing timestamp contract, revise the probe expectations and acceptance evidence to the exact original fixed-day timestamps before implementation. Do not accept both formats opportunistically.

### Query-free endpoints

Reject all query parameters, including duplicates and empty-valued parameters, on:

```text
/api/auth/login
/api/auth/logout
/api/profile
/api/admin/dashboard
/api/teacher/dashboard/stats
/api/teacher/dashboard/activities
/api/student/my-class
/api/student/courses
/api/parent/linked-students
```

Preserve existing exact notification, academic-year, and negotiation queries.

Reject bodies on body-free operations. Preserve authorization-derived profile identity and existing role restrictions.

## Area 3: Authentication Publication, Observed Responses & History

**Primary files:** `mock-api.ts`, `auth.fixture.ts`, `auth.spec.ts`, `role-access.spec.ts`.

### Browser-observed response tracking

Remove synthetic completion assignment before `route.fulfill()`.

Separate:

```typescript
interface ResponseProgress {
  intendedStatus?: number;
  fulfillResolved: boolean;
  observedStatus?: number;
  responseFinished: boolean;
  failure?: string;
}
```

Correlate route requests with browser response/request-finished events by request identity, not only URL.

- `intendedStatus` describes the planned mock response.
- `observedStatus` comes from the browser response.
- Completion requires successful observed response completion.
- `requestfailed` is a failure, not successful completion.
- A fulfilled response with no browser completion must time out and fail readiness.

Attach response waiters before clicks/navigation. Apply one 5000ms deadline per readiness operation.

Dashboard readiness requires DOM readiness **and** completed expected responses:

| Role | Required dashboard endpoints |
|---|---|
| Admin | `/api/admin/dashboard` |
| Teacher | `/api/teacher/dashboard/stats`, `/api/teacher/dashboard/activities`, `/api/teacher/sessions` |
| Student | `/api/student/my-class`, `/api/student/courses`, `/api/student/schedule`, `/api/student/attendance`, `/api/student/assessment/performance` |
| Parent | `/api/parent/linked-students` |

Track notification/negotiation requests by shell lifecycle. Do not require a new shell-startup request on every in-document navigation.

Use action checkpoints to prevent earlier responses from satisfying later readiness.

Where application caching legitimately serves a revisited view, establish and record the exact cache-dependent expectation from local behavior. Do not silently accept either zero or one request without an explicit oracle.

### Bootstrap publication

`generateRoleState()` must:

1. Create a fresh context using resolved project options.
2. Install auditing before page activity.
3. Verify all three authentication keys are absent.
4. Perform UI login.
5. Observe login completion and the full role readiness set.
6. Verify exact access token, refresh token, and complete stored user object.
7. Capture storage state in memory or a unique temporary file.
8. Close the bootstrap context.
9. Finalize auditing, including closure failures.
10. Publish the final role file through atomic rename only after zero violations.
11. Resolve the cached promise only after publication.

Required order:

```text
responses complete
â†’ identity verified
â†’ state captured
â†’ context closed
â†’ audit finalized clean
â†’ final storage-state file published
```

A failed bootstrap must never leave a final file eligible for reuse.

Directory creation errors must propagate. A rejected cached promise must not become an implicit retry loop; preserve failure and require a new authorized invocation.

### Held-response ownership

Each held request must capture its own scenario/latch generation.

When replacing `held-login` with another scenarioâ€”including another `held-login`:

- Settle the previous generation first.
- Release or deliberately abort each prior pending request.
- Preserve the original requestâ€™s scenario outcome.
- Create a new latch only for the replacement generation.

`releaseHeldLogin()` remains idempotent and supports release-before-arrival.

Finalization must settle all remaining held requests and await their route handlers. No promise may remain pending after cleanup.

### Complete storage assertions

Use shared typed helpers for:

- Guest: all three authentication keys absent.
- Authenticated: exact access token, refresh token, and complete `SYNTHETIC_USERS[role]`.
- Logout: all three absent after observed logout completion.
- Account switch: complete source-role identity; no retained target-role identity.
- Manual isolation: one contextâ€™s logout does not alter another contextâ€™s complete state.

Do not substitute profile-response fields for the stored authentication-user object; those contracts differ.

### History observation

Strengthen the existing 25 logical cases without adding tests or changing titles.

Install observation before application navigation:

```typescript
interface HistoryObservation {
  documentId: string;
  sequence: number;
  kind: 'popstate' | 'pushState' | 'replaceState';
  url: string;
  state: unknown;
}
```

Instrumentation must:

- Assign a per-document identity without modifying history entries.
- Record `popstate` URLs and state.
- Observe `pushState`/`replaceState` while preserving their arguments, return behavior, and exceptions.
- Record request and DOM-observation checkpoints per traversal.
- Preserve Angular state without hardcoding unstable navigation-ID numbers.

Before `goBack()` or `goForward()`, arm the observation waiter. Require an action-specific traversal event, unchanged document identity for these SPA journeys, the expected traversed entry, and exact final URL.

An already-visible login page is not traversal evidence.

### DOM exclusion

Use this exclusion union:

```text
app-admin
app-teacher
app-student
app-parent
app-student-dashboard-page
app-parent-dashboard
```

Rules:

- Guest/login settlement: no dashboard shell, profile root, or role root.
- Neutral `/dashboard`: shell present; all role roots, profile root, and guest forms absent.
- Own dashboard: own actual root present; all foreign roots absent.
- Profile: profile root with current identity; all dashboard roots absent.

Use `toHaveCount(0)` for absence, not visibility assertions.

Install a mutation observer for security-sensitive traversal windows. Inspect added nodes and their descendants, including nodes removed before the callback runs, so a transient forbidden mount is not hidden by final-state checks.

Arm each forbidden-root window after legitimate prior content has been removed. Do not classify the current authorized root awaiting normal navigation as a newly mounted forbidden root.

## Area 4: Visual Readiness & Runtime Adapter Correctness

**Primary files:** `mock-api.ts`, `auth.fixture.ts`, `visual-baseline.spec.ts`.

### Typed Node runtime adapter

Replace both `eval("require(...)")` adapters.

Use ordinary typed CommonJS loading, compatible with the current package/module arrangement:

```typescript
declare const require: (id: string) => unknown;

const runtimeFs = require('node:fs') as RuntimeFs;
const runtimePath = require('node:path') as RuntimePath;
const runtimeProcess = require('node:process') as RuntimeProcess;
```

Keep narrow interfaces for operations actually used and verify required exports at the boundary.

Alternatively, use typed dynamic imports if both compilation gates and runtime loading pass. Do not add dependencies or a new declaration file.

Prohibit:

- `eval`, `new Function`, generated require expressions.
- Fake `pid: 0` or null filesystem fallbacks.
- Suppressed filesystem errors.
- Type-check suppression comments or explicit `any`.

### Correct `waitForFunction`

Replace the current second-argument timeout misuse:

```typescript
await page.waitForFunction(
  () =>
    localStorage.getItem('masarak_access_token') !== null &&
    localStorage.getItem('masarak_user') !== null,
  undefined,
  { timeout: 5000 },
);
```

This wait is preliminary readiness; it does not replace complete state equality.

Keep global assertion timeout at 5000ms. Remove redundant per-assertion timeout overrides in accordance with the existing plan. Custom browser waits still require correctly positioned explicit deadlines.

### Visual preparation

Preserve all five screenshot names, twenty baseline files, viewport sizes, and zero-pixel comparison tolerances.

Preparation must:

1. Confirm target visibility and RTL.
2. Confirm required observed responses.
3. Await font readiness under a single explicit 5000ms deadline.
4. Confirm every relevant image is complete with positive natural width.
5. Apply existing neutral pointer/focus/selection/scroll preparation.
6. Await finite animations within a bounded deadline.
7. Settle two animation frames.
8. Measure geometry across successive settled samples.
9. Recheck fonts, images, pending relevant work, and audit state.
10. Take the unchanged screenshot assertion.

For animation cancellation:

- Handle only a recognized cancellation associated with the specific animation.
- Re-enumerate animations after cancellation.
- Fail on unexpected rejection, unresolved finite animation, or deadline expiry.
- A timeout race must reject; it must not resolve readiness successfully.
- Do not use `.catch(() => {})`.

For geometry:

- Record viewport/document dimensions and bounding boxes of the capture container and stable visual anchors.
- Require equality across at least two successive samples separated by double RAF.
- Record changed rectangles on failure.
- Use one deadline; polling must not restart it.
- Remove the fixed 250ms delay as proof of stability.
- Do not introduce layout tolerance or baseline-derived preparation.

## Verification Order and Execution Budget

The sequence is mandatory:

1. **Approved implementation** across the six files.
2. **Ten deterministic probes and browser negative controls**, plus compilation/discovery checks.
3. **Targeted strengthened history and visual execution**, relevant lifecycle controls, build, and integrity checks.
4. **Independent intermediate Codex review:** `gpt-6-astra`, `high` reasoning, read-only.
5. **Developer authorization checkpoint** for the final expensive gates.
6. **One full matrix:** 316 actual executions.
7. **One repeatability gate:** 948 actual executions on the identical candidate.
8. **Final independent review and human completion report.**

**Running either the 316 or 948 gate before the intermediate review confirms defect resolution is prohibited.**

The intermediate reviewer must verify:

- All ten reproduced defects are closed.
- Browser negative controls demonstrate enforcement.
- D01â€“D03 have explicit, compatible dispositions.
- Publication and teardown ordering are correct.
- All history observations and visual readiness checks are substantive.
- Candidate scope and evidence are complete.

### Historical ledger correction

| Gate | Historical attempts supplied for this task |
|---|---|
| Full matrix | `5324`, `5625`, `5641` |
| Repeatability | `5328`, `5605`, `5645` |

These are three attempts at each gate, regardless of retained successful reports.

**A44 must remain FAIL as a historical process criterion.** Do not overwrite it with PASS after a new authorized sequence.

Developer authorization for a new final pair is a prospective exception. Record that decision separately; it does not erase historical attempts.

Repair budget:

```text
Approved total: 3 cycles
Already consumed in v1.4: 2 cycles
Remaining: 1 cycle
```

Record the addendumâ€™s coordinated repair as the remaining cycle. A rejected result does not authorize another edit/validation loop. Do not reset the budget by changing task names or invocation labels.

A failure of either expensive gate stops the sequence. No repair-and-rerun, replacement invocation, or partitioned full matrix is authorized.

### Gate Commands:

Run from:

```powershell
Set-Location 'D:\ITI\MVC\final project\Masarak\Masarak\MasarkFront\MasarkFront-main'
$env:PATH = "$PWD\node-v22.14.0-win-x64;$env:PATH"
```

The runner must retain each exact command, timestamps, candidate hashes, process exit code, and result records. Each invocation requires a unique evidence directory. Never overwrite prior reports.

#### 1. Strict CommonJS compilation

```powershell
.\node-v22.14.0-win-x64\node.exe node_modules/typescript/bin/tsc `
  --noEmit --strict --skipLibCheck `
  --target ES2022 --module commonjs --moduleResolution node `
  --lib ES2022,DOM `
  playwright.config.ts `
  tests/e2e/helpers/mock-api.ts `
  tests/e2e/fixtures/auth.fixture.ts `
  tests/e2e/specs/auth.spec.ts `
  tests/e2e/specs/role-access.spec.ts `
  tests/e2e/specs/visual-baseline.spec.ts
```

#### 2. Strict NodeNext compilation

```powershell
.\node-v22.14.0-win-x64\node.exe node_modules/typescript/bin/tsc `
  --noEmit --strict --skipLibCheck `
  --target ES2022 --module NodeNext --moduleResolution NodeNext `
  --lib ES2022,DOM `
  playwright.config.ts `
  tests/e2e/helpers/mock-api.ts `
  tests/e2e/fixtures/auth.fixture.ts `
  tests/e2e/specs/auth.spec.ts `
  tests/e2e/specs/role-access.spec.ts `
  tests/e2e/specs/visual-baseline.spec.ts
```

Both must exit `0`. Neither emits files.

#### 3. Deterministic probe entry point

Implement these exports in the existing `mock-api.ts`:

```typescript
export function runCodexRegressionProbes(): Promise<void>;
export function runBrowserNegativeControls(): Promise<void>;
```

They must throw on missing, unexpected, or incomplete evidence. They must not register Playwright tests.

Use this session-only loader; do not save it as a new script:

```powershell
function Invoke-RemediationProbe {
  param(
    [ValidateSet('functions', 'browser')]
    [string]$Mode
  )

  $env:MASARAK_PROBE_ENTRY = $Mode

  @'
const fs = require('node:fs');
const ts = require('typescript');

require.extensions['.ts'] = function (module, filename) {
  const source = fs.readFileSync(filename, 'utf8');
  const output = ts.transpileModule(source, {
    fileName: filename,
    compilerOptions: {
      target: ts.ScriptTarget.ES2022,
      module: ts.ModuleKind.CommonJS,
      esModuleInterop: true
    }
  });
  module._compile(output.outputText, filename);
};

const harness = require('./tests/e2e/helpers/mock-api.ts');
const mode = process.env.MASARAK_PROBE_ENTRY;
const run = mode === 'functions'
  ? harness.runCodexRegressionProbes
  : mode === 'browser'
    ? harness.runBrowserNegativeControls
    : undefined;

if (typeof run !== 'function') {
  throw new Error('Missing or invalid remediation probe entry');
}

Promise.resolve()
  .then(() => run())
  .catch(error => {
    console.error(error);
    process.exitCode = 1;
  });
'@ | .\node-v22.14.0-win-x64\node.exe -

  $probeExit = $LASTEXITCODE
  Remove-Item Env:MASARAK_PROBE_ENTRY
  if ($probeExit -ne 0) {
    throw "Remediation probe gate failed with exit code $probeExit"
  }
}
```

Execute sequentially:

```powershell
Invoke-RemediationProbe -Mode functions
Invoke-RemediationProbe -Mode browser
```

The loader only enables execution. The two strict `tsc` commands remain the type-safety gates.

The function gate must report all ten probe IDs and all defined variants. It also performs AST checks for explicit `any` and prohibited runtime constructs across the six files.

The browser-control export must invoke the installed Playwright CLI using existing test owners, retain child exit codes/reports, and verify expected negative failures. It must not launch the full matrix.

#### 4. Browser-control child commands

The browser-control runner executes these bounded selections with validated `MASARAK_CONTROL` values:

| Control | Existing selection |
|---|---|
| `network-controls` | `TC-E2E-AUTH-ISOLATION-01`, primary Chromium project |
| `audit-assertion-failure` | `TC-E2E-AUTH-NAV-01`, primary Chromium project |
| `audit-requestfailed` | Same navigation owner |
| `audit-unmocked-response` | Same navigation owner |
| `prewarm-chunk-failure` | Same navigation selection; setup must fail before dispatch |
| `worker-chunk-failure` | Same navigation owner; first failure preserved |
| `visual-broken-image` | `Visual Baseline: Login Page`, primary Chromium project |
| `visual-font-timeout` | Same visual owner |
| `visual-geometry-motion` | Same visual owner |
| `visual-animation-cancel` | Same visual owner; recognized cancellation must settle cleanly |
| `visual-animation-error` | Same visual owner; unexpected failure must fail |

Exact navigation-owner command:

```powershell
.\node-v22.14.0-win-x64\node.exe node_modules/@playwright/test/cli.js test `
  tests/e2e/specs/auth.spec.ts `
  --project=chromium `
  --grep 'TC-E2E-AUTH-NAV-01:' `
  --retries=0 --update-snapshots=none
```

Exact network-owner command:

```powershell
.\node-v22.14.0-win-x64\node.exe node_modules/@playwright/test/cli.js test `
  tests/e2e/specs/auth.spec.ts `
  --project=chromium `
  --grep 'TC-E2E-AUTH-ISOLATION-01:' `
  --retries=0 --update-snapshots=none
```

Exact visual-owner command:

```powershell
.\node-v22.14.0-win-x64\node.exe node_modules/@playwright/test/cli.js test `
  tests/e2e/specs/visual-baseline.spec.ts `
  --project=chromium `
  --grep 'Visual Baseline: Login Page' `
  --retries=0 --update-snapshots=none
```

Deliberately failing children must exit nonzero **for the expected reason**. Their supervising browser-control gate exits `0` only after validating failure identity, diagnostic attachments, counts, and cleanup.

Do not use `test.fail()`, skipped tests, or inverted assertions to manufacture passing ordinary reports.

#### 5. Discovery

```powershell
.\node-v22.14.0-win-x64\node.exe node_modules/@playwright/test/cli.js test `
  --list --reporter=line
```

Required: `29 auth + 45 role-access + 5 visual = 79` per project, `316` total.

#### 6. Targeted history

```powershell
.\node-v22.14.0-win-x64\node.exe node_modules/@playwright/test/cli.js test `
  tests/e2e/specs/auth.spec.ts `
  tests/e2e/specs/role-access.spec.ts `
  --grep 'TC-E2E-(AUTH|GUARD)-HISTORY-' `
  --retries=0 --update-snapshots=none
```

Required: `25 Ã— 4 = 100` passed executions.

#### 7. Targeted visuals

```powershell
.\node-v22.14.0-win-x64\node.exe node_modules/@playwright/test/cli.js test `
  tests/e2e/specs/visual-baseline.spec.ts `
  --retries=0 --update-snapshots=none
```

Required: twenty passed comparisons against unchanged PNGs.

#### 8. Development build

```powershell
npm run build -- --configuration development
```

Required: exit `0`; retain warnings. No backend test command is required because backend changes are prohibited.

#### 9. Final expensive gates â€” locked until review and authorization

First clear all control/fault-injection settings. Verify the frozen candidate hash and approved invocation identity.

Full matrix, once:

```powershell
.\node-v22.14.0-win-x64\node.exe node_modules/@playwright/test/cli.js test `
  --retries=0 --update-snapshots=none
```

Repeatability, once, only after full-matrix success:

```powershell
.\node-v22.14.0-win-x64\node.exe node_modules/@playwright/test/cli.js test `
  --repeat-each=3 --retries=0 --update-snapshots=none
```

Both require process exit `0` and actual record counts of `316` and `948`, respectively.

#### 10. Scope and whitespace

From the repository root:

```powershell
git diff --check
git diff --cached --check
git status --porcelain=v1 --untracked-files=all
git diff --name-status
git diff --cached --name-status
git ls-files --stage
```

All commands must exit `0`. Compare their output with starting evidence; a successful Git command alone does not prove scope compliance.

Because five permitted files are untracked, also perform whitespace checks against their starting snapshots and compare all permitted/protected file hashes.

## TEST PLAN

### Fixtures and execution rules

Use existing synthetic fixtures:

- Roles: Admin, Teacher, Student, Parent.
- Users: `SYNTHETIC_USERS`.
- Password: `SYNTHETIC_PASSWORD`.
- Exact role Bearer and refresh tokens already defined by the harness.
- Frontend: `http://127.0.0.1:4200`.
- Backend: `https://localhost:49179`.
- Clock: `2026-11-12T10:00:00.000Z`.
- Locale/timezone: `ar-EG`, `Africa/Cairo`.
- Existing four projects and viewport settings.

Function probes use deterministic adapters for requests, routes, event sources, diagnostic sinks, and held responses. Use monotonic fixture IDs and controlled event ordering.

They must exercise actual implementation functions. No external network, real backend, sleeps as synchronization, or fake browser-completion assignment is permitted.

### Ten deterministic regression probes

| ID | Explicit fixtures and actions | Required result |
|---|---|---|
| **P01 â€” OPTIONS** | Valid known-path OPTIONS control. Independently mutate Origin, requested method, requested headers, query, and body. Also repeat the original combined-invalid request. Include missing required preflight fields, duplicate header tokens, and malformed lists. | Valid control: `204`, zero violations. Every invalid variant: prescribed `400/403`, one primary contract violation, no successful CORS authorization. Unknown-path control: `404`. |
| **P02 â€” Negotiate** | Actual registered negotiate URL. Test missing Bearer, malformed Bearer, wrong-role token spelling, invalid Origin, nonempty body, duplicate/invalid version query, and the combined original failure. | Missing/invalid Bearer: `401`; invalid Origin or prohibited body: `403`; invalid query: `400`. Valid exact request: observed `200` with disabled-realtime error. Every rejection is audited. Unregistered alias: `404`, explicitly distinguished. |
| **P03 â€” Login** | Valid synthetic login, then extra property alone, query alone, both together, malformed JSON, array/null body, missing property, wrong property type, and incorrect content type. | Valid request succeeds normally. Every structural/query/content-type violation returns `400`, records violation, and creates no success state. |
| **P04 â€” Logout** | Valid role Bearer and exact refresh token; repeat P03 structural variants and use another roleâ€™s refresh token. | Valid request returns `200`; invalid variants return `400` and record violations. Validate exact body equality. |
| **P05 â€” Teacher sessions** | Correct Teacher token. Invalid text date, impossible date, duplicate `from`, duplicate `to`, missing key, extra key, and original combined-invalid query. | Every invalid variant returns `400` with a violation. Positive fixture follows the explicitly approved D01 contract. Without that decision, P05 compatibility and downstream gates remain blocked. |
| **P06 â€” Query-free endpoints** | Admin dashboard with `?forbidden=1`, empty-valued query, duplicate query, and a clean control. Parameterize equivalent checks over every registered query-free endpoint using its authorized role. | Query variants return `400` and record violations; clean controls succeed. Unknown student-dashboard example stays `404`. |
| **P07 â€” Unrelated HTTP 500 console error** | Emit an exact resource-style HTTP 500 diagnostic associated with an unrelated URL. Repeat with an unrelated message containing `Http failure response` and `500`. Do not declare a matching expectation. | Audit records unexpected console failure and finalization fails. A separately declared exact login-500 control is consumed exactly once; duplicate or different-URL events fail. |
| **P08 â€” NotificationHub prefix** | Emit the actual NotificationHub first argument with an unrelated error argument. Emit a near-match library startup message. Repeat with no matching negotiation response. | All are audit failures. Only the exact diagnostic sequence linked to a valid observed negotiation is accepted within its count. |
| **P09 â€” Assertion-only failure** | Clean request/console/page audit. Supply a diagnostic sink spy and failed test status with assertion error. Repeat for timed-out status and successful status. | Failed/timed-out cases attach one structured diagnostic containing status/errors and empty audit arrays. Clean success produces no failure attachment. The real browser assertion-failure child independently proves fixture wiring. |
| **P10 â€” Held scenario replacement** | Start held request A; prove it has entered the wait. Replace with held generation B; start request B; release B. Repeat replacement with `normal`, release-before-arrival, duplicate release, and finalization without explicit release. | A settles by documented release/abort policy; B settles independently; every handler terminates; no unresolved latch remains. Scenario outcome belongs to the captured generation. |

For P01â€“P06, successful local fulfillment alone must **not** mark browser completion. Additional event-order checks must establish:

1. Before browser response: no observed status.
2. After response headers: observed status exists, completion is false.
3. After successful completion: completion becomes true.
4. On failure: failure remains visible and readiness rejects.

### Browser network-isolation controls

Run through actual browser contexts and native routing. `APIRequestContext` is not evidence that browser routing enforced the policy.

| Control | Required observation |
|---|---|
| Exact frontend request | Allowed and attributed correctly. |
| `localhost:4200`, different port, HTTPS variant, hostname suffix | Aborted locally and recorded. |
| Backend origin lookalike | Aborted locally and recorded. |
| Two exact existing stylesheet URLs | Local `200`, empty CSS. |
| Modified Google Fonts query | Aborted. |
| Different Font Awesome version | Aborted. |
| Arbitrary CDN JavaScript and `fonts.gstatic.com` font | Aborted. |
| Unknown backend path | Local `404`, contract violation. |
| Unexpected frontend `4xx/5xx` | Recorded by response collector even though frontend origin is allowed. |
| Controlled failed frontend request | Recorded by `requestfailed`; ordinary finalization fails. |
| Real login/negotiation traffic | Demonstrates browser compatibility with approved Origin/query/header contracts. |

Use isolated probe contexts with exact expected-control declarations. Preserve raw violations and event records; expected negative controls must not erase them.

### Browser WebSocket controls

Attempt at least:

```text
ws://127.0.0.1:4200/
wss://localhost:49179/hubs/notifications
wss://localhost:49179/notificationHub
wss://example.com/notificationHub
```

For each, require:

```text
close code: 1008
reason: MAS-01.2 WebSocket traffic blocked
readyState: WebSocket.CLOSED
```

Require one correctly attributed denial record per socket.

Exercise both managed-page interception and context fallback. Null page attribution is permitted only for the deliberate fallback case, with owner/context identity retained.

Retain:

- Browser close-event results.
- Structured denial records.
- Source proof that `connectToServer()` is never called.
- Dedicated Chromium NetLog, flushed after browser closure.
- Independent connection evidence.

A controlled local TCP sentinel may provide independent evidence for a denied local socket URL. First demonstrate that the sentinel detects a direct positive-control connection; then verify no connection arrives from the routed browser attempt. Do not use this alone to claim coverage of every external destination.

Use existing authorized capture facilities for destination-wide evidence where required. Missing capture capability leaves A10 **Unverified** and blocks acceptance; it does not justify tool installation or infrastructure changes.

Code `1006`, DNS/TLS failure, and timeout are failures.

### Lifecycle and publication controls

| Test | Acceptance criterion |
|---|---|
| Error in default context | Automatic audit fails without explicit assertions in the test body. |
| Error in bootstrap | No final role state is published. |
| Error in manual context | Existing isolation owner fails with that contextâ€™s diagnostics. |
| Error in pre-warm | Setup fails, completion manifest is absent, workers do not execute. |
| Bootstrap close failure | Captured state is not published. |
| Directory/rename failure | Failure propagates; no cache success result. |
| Parallel role-state requests within one owner | Share one generation promise without cross-worker/project reuse. |
| Manual Admin logout while Student remains logged in | Student retains exact complete state after reload. |
| Teardown listener audit | All registered callbacks are explicitly removed; no pending task survives. |
| Finalization invoked twice | Stable outcome; no duplicate close/attachment or lost error. |

### Strengthened history assertions

Every traversal requires:

- A request checkpoint.
- An armed `popstate` observation.
- Document identity preservation.
- Traversed URL and history state.
- Exact settled URL.
- Complete storage assertion.
- Correct shell/profile/guest-form state.
- Role-root absence assertions.
- Action-scoped request inclusion/exclusion.
- No forbidden transient mount during the relevant window.

| Existing family | Count | Required journey and assertions |
|---|---:|---|
| `TC-E2E-AUTH-HISTORY-01` | 1 | Guest login â†’ register â†’ Back login â†’ Forward register. All auth keys absent at every settled step; no login POST, protected API, profile, shell, or role root. |
| `TC-E2E-AUTH-HISTORY-02` | 4 | UI login â†’ own dashboard â†’ profile â†’ Back dashboard â†’ Back historical login, redirected to exact neutral `/dashboard` â†’ Forward dashboard â†’ Forward profile. Complete role state unchanged; all four guest forms excluded when authenticated; neutral route contains no role/profile root. |
| `TC-E2E-GUARD-HISTORY-01` | 4 | Login â†’ dashboard â†’ profile â†’ observed logout â†’ Back toward profile â†’ Back toward dashboard â†’ Forward through replaced entry. Each traversal is observed; each settles on exact login with empty state and no protected DOM. Zero protected requests and zero repeated logout requests after the logout checkpoint. |
| `TC-E2E-GUARD-HISTORY-02` | 4 | Fresh document restored from worker-owned state â†’ dashboard â†’ profile â†’ Back dashboard â†’ Forward profile. Exactly zero login POSTs; complete identity preserved; required response completion and current profile identity verified. |
| `TC-E2E-GUARD-HISTORY-03` | 12 | Target login/profile/logout â†’ source login â†’ existing six Back/Forward actions. Historical target dashboard redirects to neutral dashboard; historical profile shows source identity. No target-role API request or newly mounted target root after source-login readiness. |

For neutral navigation, assert zero role-dashboard/profile requests for that action. For authenticated profile navigation, require the current source identity and exclude foreign-role requests. Guest/post-logout windows must exclude all protected paths, including notifications and negotiation, after previously initiated work has been drained.

### Visual controls

| Control | Required result |
|---|---|
| Existing five views across four projects | Twenty unchanged zero-pixel baseline comparisons pass. |
| Broken image | Readiness fails before screenshot comparison; image URL/state recorded. |
| Font readiness never resolves | Explicit deadline rejects; no screenshot accepted. |
| Recognized animation cancellation | Re-enumeration and stable geometry complete successfully. |
| Unexpected animation error | Readiness fails with the original error retained. |
| Continuing geometry movement | Stability deadline rejects with changed rectangles. |
| New image/font failure after initial checks | Final readiness recheck fails. |
| Deliberate visual mismatch | Existing frozen comparison fails; baseline remains unchanged. |

Fault injection must be explicit, scoped to the existing selected owner, and absent from ordinary gates.

### Full Acceptance Criteria Checklist

**Status rule:** historical passes remain historical evidence. Changed-candidate execution claims require new matching evidence. Missing evidence is **Unverified**, never PASS.

| ID | Acceptance criterion and corrected evidence definition |
|---|---|
| A01 | Explicit developer approval identifies this addendum, six-file scope, contract decisions, and remaining repair budget. |
| A02 | Starting/final Git and content inventories show implementation changes confined to the six files. The 27-entry manifest alone is insufficient. |
| A03 | E2E `.gitignore`, the seventh authored inventory file, matches historical hash and length. |
| A04 | Exactly twenty baseline PNGs retain paths, hashes, lengths, and dimensions. |
| A05 | Pre-existing tracked and untracked teammate work is unchanged relative to the new starting inventory. |
| A06 | Preserve exact frontend-origin policy; browser allow/deny controls substantiate it. |
| A07 | Preserve exactly two stylesheet exceptions; browser exact-match and near-match controls pass. |
| A08 | All required browser socket attempts close locally with `1008`, exact reason, and CLOSED state. |
| A09 | HTTP/API/socket ledgers have run, project, owner/test, context, and truthful page attribution. |
| A10 | Retain NetLog and independent connection/capture evidence with positive instrumentation controls. |
| A11 | Automatic audit covers every default context and fails under deliberate unhandled-error controls. |
| A12 | No broad diagnostic suppression; P07/P08 and exact-count near-matches pass. |
| A13 | `requestfailed` and unexpected response collectors work in actual browser controls. |
| A14 | P09 and real assertion-failure control attach structured diagnostics with clean audit arrays. |
| A15 | Bootstrap, manual, pre-warm, and default contexts share finalization, listener cleanup, and error preservation. |
| A16 | Exact Bearer, role, login-body, origin, and query contracts pass positive/negative probes. |
| A17 | Logout validates exact JSON schema, matching refresh token, content type, and zero query; P04 passes. |
| A18 | Notification/year queries remain exact; teacher-date contract is explicitly resolved and P05 passes. **Blocked pending D01.** |
| A19 | P01/P02 plus actual browser integration establish strict OPTIONS and negotiation behavior. D02/D03 disposition retained. |
| A20 | Run/project/worker/role storage ownership is preserved and demonstrated by isolation controls. |
| A21 | Final state publication occurs only after observed readiness, context closure, and clean final audit. |
| A22 | Manual contexts retain project/clock parity, complete state isolation, and shared finalization. |
| A23 | No navigation recovery loops; deliberate setup/worker navigation failures remain first-attempt failures. |
| A24 | Readiness uses browser-observed responses and completion; event-order probes reject synthetic completion. |
| A25 | Full access/refresh/user state is checked across authentication, guards, reloads, isolation, and history. |
| A26 | Existing anonymous neutral-dashboard case remains present and substantive. |
| A27 | Exact guard destinations and complete guest/foreign-root exclusion pass, including actual student/parent roots. |
| A28 | P10 proves replacement, early release, repeated release, and teardown cannot strand held requests. |
| A29 | Existing 25 history identities remain; 100 targeted executions include traversal, document, state, DOM, and request evidence. |
| A30 | Visual preparation remains independent of baseline bytes and introduces no style injection. |
| A31 | Broken-image negative browser control fails readiness before comparison. |
| A32 | Twenty frozen comparisons pass on the final candidate. Historical passes are retained but not substituted. |
| A33 | Assertions remain 5000ms; custom waits are bounded; `waitForFunction` receives timeout in argument three. |
| A34 | Snapshot updates remain disabled in configuration and every execution command. |
| A35 | Both explicit six-file strict compilation commands exit `0`. |
| A36 | TypeScript AST inspection finds zero explicit `AnyKeyword`; no suppression or prohibited runtime adapter. |
| A37 | Discovery remains 29/45/5 per project, 79/project, 316 total; no added probe scenarios. |
| A38 | One newly authorized final invocation records 316 actual passes with exit `0`, zero retries/skips/flaky/error results. |
| A39 | One subsequent invocation records exactly three passes per project/test identity, 948 total, exit `0`. |
| A40 | Six-file and protected/configuration manifests match before, between, and after expensive gates. |
| A41 | Development build exits `0`; warnings and generated-output scope retained. |
| A42 | Whitespace checks plus Git/index and protected/untracked content comparisons pass. |
| A43 | Ledger records two consumed cycles and no more than one remaining coordinated repair cycle. |
| A44 | **FAIL â€” historical violation.** Record three full and three repeatability attempts. Any new authorization is a separately documented exception, never a retroactive PASS. |
| A45 | RUNNER-01 remains rejected/on hold; related resources and status are preserved. |
| A46 | Independent final review supports technical closure and explicitly handles A44â€™s unresolved or approved exception. Without an approved disposition, overall acceptance remains rejected. |
| A47 | Human developer records final acceptance; the implementer/reviewer cannot grant it. |

### Failure recovery

On a failed probe or targeted check:

1. Preserve the first failure and all evidence.
2. Identify the affected criterion and exact implementation symbol.
3. Record whether the remaining repair cycle has been consumed.
4. Do not relax assertions, broaden error allowances, increase timeouts, or regenerate baselines.
5. Stop if another repair cycle, additional file, dependency, or production change is required.

On an intermediate-review rejection, preserve the candidate and report the remaining budget. Do not begin an unapproved additional repair cycle.

On full-matrix or repeatability failure, stop immediately. Preserve the candidate, child results, process exit code, and complete invocation ledger. No replacement expensive gate is authorized.

## ANTIGRAVITY BRIEF

> **Task:** MAS-01.2 â€” Remediation Addendum v1.4  
> **Role:** Implementer and bounded validator. Codex remains architect/reviewer.  
> **Initial action:** Confirm explicit developer implementation approval and exclusive write ownership. Do not treat receipt of this brief as approval.
>
> **Read first**
>
> - `AGENTS.md`
> - `docs/improvement/MAS-01.2-PLAN-v1.4.md`
> - `docs/improvement/MAS-01.2-TEST-PLAN-v1.4.md`
> - `docs/improvement/MAS-01.2-REVIEW-v1.4.md`
> - `docs/improvement/MAS-01.2-PLAN-ADDENDUM-v1.4.md`, or the exact approved document supplied by the runner
> - `scratch/pre_implementation_manifest.json`
>
> The review verdict is REJECTED. Your job is focused closure of the remaining harness defects, not a redesign.
>
> **Only writable implementation files**
>
> 1. `MasarkFront/MasarkFront-main/playwright.config.ts`
> 2. `MasarkFront/MasarkFront-main/tests/e2e/helpers/mock-api.ts`
> 3. `MasarkFront/MasarkFront-main/tests/e2e/fixtures/auth.fixture.ts`
> 4. `MasarkFront/MasarkFront-main/tests/e2e/specs/auth.spec.ts`
> 5. `MasarkFront/MasarkFront-main/tests/e2e/specs/role-access.spec.ts`
> 6. `MasarkFront/MasarkFront-main/tests/e2e/specs/visual-baseline.spec.ts`
>
> No new authored files. No production, backend, dependency, manifest, baseline, or `.gitignore` changes. Preserve all pre-existing dirty work. Do not stage, commit, push, reset, or switch branches.
>
> **Preserve**
>
> - One context HTTP dispatcher.
> - Exact frontend/backend origin policy and two exact stylesheet exceptions.
> - Local native WebSocket denial with code 1008.
> - Existing 29 auth, 45 role-access, and 5 visual tests per project.
> - Four projects, 316 discovered tests, twenty baseline PNGs.
> - Zero retries, disabled snapshot updates, zero-pixel screenshot tolerance.
> - 5000ms assertions and existing test/server budgets.
>
> **Resolve contract decisions before dependent implementation**
>
> The teacher dashboard sends full ISO timestamps; the requested date-only regex rejects them. Obtain the approved D01 disposition from the runner. Do not normalize requests or modify production code to hide the discrepancy.
>
> The actual negotiation route is `/hubs/notifications/negotiate?negotiateVersion=1`. Apply authentication and payload checks there; do not add the task-named alias.
>
> The requested strict OPTIONS policy excludes query strings and SignalR-specific headers. Implement that policy only with its recorded approval and prove browser compatibility. If it prevents existing traffic, stop for a decision.
>
> Actual student/parent roots are `app-student-dashboard-page` and `app-parent-dashboard`. Include them in all-root exclusion checks alongside the four names in the task.
>
> **Implement four areas**
>
> 1. **Shared audit lifecycle:** collect console/page errors, failed requests, unexpected HTTP responses, routing and diagnostic tasks. Attribute every ledger entry. Replace broad suppression with exact scenario/action/request/URL/method/status/count matching. Finalize default, bootstrap, manual, pre-warm, and probe contexts. Attach diagnostics on assertion-only failure using real test status. Preserve primary errors and explicitly detach listeners.
> 2. **Strict contracts:** validate known-path OPTIONS, negotiate authorization before 200, exact login/logout JSON bodies and content types, approved teacher dates and multiplicity, and zero query on query-free endpoints. Rejections must be locally fulfilled and audited.
> 3. **Publication/responses/history:** publish role state only after bootstrap context closure and clean final audit. Derive response status/completion from browser events. Settle old held requests when scenarios change or cleanup begins. Strengthen the existing 25 history cases with popstate, document identity, history-state/traversal records, exact URLs, complete storage, all-root DOM exclusion, transient-mount detection, and action-scoped request exclusions.
> 4. **Runtime/visual readiness:** remove eval-based require adapters; use typed ordinary Node loading. Correct `waitForFunction(..., undefined, { timeout: 5000 })`. Bound font readiness, handle animation cancellation specifically, reject unexpected animation failures, and prove geometry stability after double RAF. Preserve frozen screenshot inputs.
>
> **Probe implementation**
>
> Implement `runCodexRegressionProbes()` and `runBrowserNegativeControls()` as named exports in the existing helper. They must exercise production harness functions and must not register additional tests.
>
> Required deterministic probes:
>
> - P01 invalid known-path OPTIONS.
> - P02 invalid negotiate Bearer/Origin/body.
> - P03 login extra property/query.
> - P04 logout extra property/query.
> - P05 invalid/duplicate/extra teacher-date query.
> - P06 forbidden admin/dashboard query and other query-free endpoints.
> - P07 unrelated HTTP 500 console diagnostic.
> - P08 unrelated NotificationHub-prefixed diagnostic.
> - P09 failed status with clean audit still attaches diagnostics.
> - P10 replacing held-login settles the previous request.
>
> Include the positive and independent negative variants specified in the approved test plan. A single combined-invalid request is insufficient.
>
> Browser controls must prove origin/CDN isolation, exact socket code/reason/state, requestfailed/unexpected-response collection, assertion-only attachment, setup/worker first-failure preservation, and visual readiness failures. Retain NetLog and independent connection evidence. Do not mistake API-request fixtures for browser routing evidence.
>
> **Validation commands**
>
> Use the existing bundled Node executable from the frontend root.
>
> Run both explicit strict six-file compilations from the addendum: CommonJS and NodeNext. Run the session-only probe loader for `functions`, then `browser`. Run discovery and require 316 tests.
>
> Target history with:
>
> ```powershell
> .\node-v22.14.0-win-x64\node.exe node_modules/@playwright/test/cli.js test `
>   tests/e2e/specs/auth.spec.ts tests/e2e/specs/role-access.spec.ts `
>   --grep 'TC-E2E-(AUTH|GUARD)-HISTORY-' `
>   --retries=0 --update-snapshots=none
> ```
>
> Require 100 passes.
>
> Target visuals with:
>
> ```powershell
> .\node-v22.14.0-win-x64\node.exe node_modules/@playwright/test/cli.js test `
>   tests/e2e/specs/visual-baseline.spec.ts `
>   --retries=0 --update-snapshots=none
> ```
>
> Require twenty passes. Run:
>
> ```powershell
> npm run build -- --configuration development
> ```
>
> All positive supervising gates must exit 0. Deliberately failing children must fail for their specified reason, with retained diagnostics.
>
> **Mandatory stop before expensive gates**
>
> Freeze the candidate and hand it to an independent read-only Codex reviewer using `gpt-6-astra`, high reasoning.
>
> Do not run either full gate until that review confirms defect resolution and the developer explicitly authorizes the final pair.
>
> After authorization only:
>
> ```powershell
> .\node-v22.14.0-win-x64\node.exe node_modules/@playwright/test/cli.js test `
>   --retries=0 --update-snapshots=none
> ```
>
> Then, only if it passes 316/316:
>
> ```powershell
> .\node-v22.14.0-win-x64\node.exe node_modules/@playwright/test/cli.js test `
>   --repeat-each=3 --retries=0 --update-snapshots=none
> ```
>
> Require 948/948 on identical candidate hashes. No replacements, hidden retries, shards, or batches substituting for these gates.
>
> **Budget and historical truth**
>
> Two repair cycles are already consumed; only one remains.
>
> Record full-matrix attempts `5324`, `5625`, `5641` and repeatability attempts `5328`, `5605`, `5645`. A44 remains historically FAIL. Any new developer authorization is a separate exception.
>
> The 27-entry manifest proves preservation of its listed entries, especially twenty PNGs and E2E `.gitignore`. Repository-wide preservation requires starting/final Git/index evidence plus protected untracked content comparisons.
>
> **Stop conditions**
>
> Stop on unresolved contract incompatibility, out-of-scope changes, missing independent network evidence, concurrent editing, exhausted repair budget, intermediate-review rejection requiring another cycle, either expensive-gate failure, or any candidate change after full-matrix execution.
>
> Preserve failures. Do not weaken assertions, broaden exceptions, raise timeouts, regenerate snapshots, or discard evidence.
>
> **Completion report**
>
> Report candidate identity, exact modified files, implemented fixes, all probe/control results, exact commands and exit codes, history/visual counts, final gate records if authorized, preservation comparisons, repair/invocation ledgers, A01â€“A47 dispositions, known blockers, independent review outcome, and the developer decision still required.
>
> Stop after the approved task and await the developerâ€™s next instruction.
