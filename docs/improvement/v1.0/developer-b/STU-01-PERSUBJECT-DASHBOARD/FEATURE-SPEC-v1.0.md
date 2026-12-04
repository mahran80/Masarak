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
| 38 | `REQ_STU01_38` | Acceptance and evidence matrix | Require `T_STU_01`–`T_STU_05` at all five viewports, `T_STU_UNIT_01`, role-access rerun and responsive artifacts. Require zero serious or critical unsuppressed axe findings and zero browser errors. Record separate INT-03 connected evidence. [Gate commands](IMPLEMENTATION-PLAN-v1.0.md#gate-commands), [traceability](REQUIREMENT-TEST-TRACEABILITY.csv). |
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
