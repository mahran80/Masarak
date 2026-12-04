# PUB-01: Safe Shared GitHub Development Baseline Plan v1.0

**Status:** `PROPOSED / AWAITING FOUNDER APPROVAL` · **Recommended Strategy:** **Option B (Clean Rebuild from `publish/masarak-clean`)**  
**Authoritative Inputs:** [10_GITHUB_PUBLICATION_PLAN.md](../COLLAB-01/v1.0/10_GITHUB_PUBLICATION_PLAN.md) · [WORKTREE-RECONCILIATION-MANIFEST.md](../COLLAB-01/v1.0/integration/WORKTREE-RECONCILIATION-MANIFEST.md) · [PUBLICATION-SECURITY-AUDIT.md](../COLLAB-01/v1.0/integration/PUBLICATION-SECURITY-AUDIT.md) · [CANDIDATE-BASELINE-PLAN.md](../COLLAB-01/v1.0/integration/CANDIDATE-BASELINE-PLAN.md)

---

## 1. Verified Git State & Preservation Rules

| Worktree | Branch & Commit | Tracked Files | Unstaged / Untracked | Preservation Rule |
|---|---|---|---|---|
| Main (`D:\ITI\MVC\final project\Masarak\Masarak`) | `ai/sequential-setup` @ `9133194` | `3,127` | `57` unstaged tracked + `ENR-01` / `COLLAB-01` untracked | **Preserved untouched** |
| Publication (`D:\ITI\MVC\final project\Masarak\masarak-publish`) | `publish/masarak-clean` @ `c5a4ad2` | `691` | `6` unstaged `SEC-01` tracked | **Preserved untouched** |
| Remote Baseline (`origin/main`) | `afa2991` (merge-base) | `281` | Remote tracking refs include `origin/TestingMahran` (`6e8ff60`), `origin/Fixes` (`a57d6da`) | **Read-only reference** |

---

## 2. Exact Candidate Inclusion & Exclusion Manifest

- **Include (into isolated Option B candidate):**
  1. Clean `publish/masarak-clean@c5a4ad2` base + the `6` reviewed `SEC-01` working-copy files (`StudentAcademicController.cs`, `GlobalExceptionMiddleware.cs`, `LiveSessionHub.cs`, `Masarak.API.csproj`, `SessionService.cs`, `LiveSessionAuthorizationTests.cs`).
  2. Approved `ENR-01` / `HybridEnrollment` implementation & test slices from `WORKTREE-RECONCILIATION-MANIFEST.md` (`179` reconciled paths), preserving `EXM` plans, original plans (`00_Master_Roadmap.md`, `IntegrationMap.md`, `Phaseprogress.md`), and `docs/improvement/COLLAB-01/v1.0/`.
- **Exclude (never stage or push):**
  - `masarak_seed_data.sql`, `ApplicationLayer_AllCode.txt`, `Postman/generate_phase*.js`, `report.json`, `1-trace.network`, `node-v22.14.0-win-x64/`, `.angular/cache/`, `TestResults/`, `playwright-report/`, and `scratch/` local artifacts.

---

## 3. Manual Reconciliation Scope & Safe Git Ancestry (Option B)

1. **Why Option B:** Avoids carrying `origin/main` historical SMTP exposure (`f261b2d`) and `origin/TestingMahran`/`origin/Fixes` Agora exposure (`6e8ff60`, `a57d6da`) into the new shared baseline.
2. **Manual Reconciliation Hotspots (Plan C Custodian):**
   - `Masarak.API/Controllers/StudentAcademicController.cs`, `Masarak.Infrastructure/Services/SessionService.cs`, `Masarak.API/Hubs/LiveSessionHub.cs`: Hunk-by-hunk merge preserving both `SEC-01` room/token safeguards and `ENR-01` `PerSubject` checks.
   - `Masarak.API/Controllers/SecuredControllers.cs`: Preserve `SEC-01` sanitized error envelopes + `ENR-01` caller/purchaser checks.
   - `Masarak.slnx` & `.gitignore`: Register `Masarak.Tests` + `Masarak.Tests.HybridEnrollment` cleanly and enforce targeted runtime/artifact ignores.

---

## 4. Proposed Private Shared Repository & Branch Structure

- **Destination:** Approved **private** GitHub repository (or clean orphan/rebuilt branch in approved private destination) after credential rotation (SMTP & Agora).
- **Branches:**
  - `main` — Protected production-ready baseline (PR + independent Codex `READY` + peer founder approval required).
  - `integration/masarak-next` — Shared integration target for `PLAT-01`, `ENR-01R`, `ENR-02`, `EXM-01A`, `EXM-01B`, `STU-01`, `INT-GATE-01`.
  - Feature branches: `feature/a/enr-01r`, `feature/a/enr-02` (Developer A); `feature/b/exm-01a`, `feature/b/exm-01b`, `feature/b/stu-01` (Eng. Ahmed Mehran); `integration/c/*` (Plan C).

---

## 5. Candidate Verification Commands & Rollback Strategy

- **Verification Gates (on isolated candidate before push):**
  - `git diff --check`
  - `node scripts/security/scan-secrets.mjs .`
  - `gitleaks dir --redact=100 --exit-code 1 .`
  - `gitleaks git --redact=100 --exit-code 1 --log-opts=--all .`
  - `trufflehog git file://. --no-verification --fail`
  - `dotnet build Masarak.slnx --configuration Release`
  - `npm --prefix MasarkFront/MasarkFront-main run build`
- **Rollback & Preservation:** Both original worktrees (`Masarak` @ `ai/sequential-setup` and `masarak-publish` @ `publish/masarak-clean`) remain untouched; any failed candidate worktree is discarded without affecting either founder's local work.
- **Open Blockers Concealment Prohibited:** `ENR-R1..R4`, `SEC-WB`, `PLAT-AUTH/DEV/CONTENT/ANALYTICS`, `EXM-P0-1..6`, `EXM-FILE`, `EXM-GRD-ENTRY`, and `BRAND-01` remain explicitly `OPEN` until closed on the shared baseline.
