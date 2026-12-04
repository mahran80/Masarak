# PUB-01 Candidate Preparation Log v1.0

**Candidate Worktree:** `D:\ITI\MVC\final project\Masarak\masarak-pub-candidate` (detached HEAD @ `c5a4ad2d6d1e5c5d6ff14030b095c68fb9f8ca49`)  
**Original Worktrees Preserved:** `Masarak` (`ai/sequential-setup` @ `9133194`, `57` tracked modified) & `masarak-publish` (`publish/masarak-clean` @ `c5a4ad2`, `6` tracked modified)

## 1. Exact File-Level Reconciliation Scope (Pending Explicit Approval)

1. `Masarak.API/Controllers/StudentAcademicController.cs`: Preserve `SEC-01` authorization safeguards + `ENR-01` `PerSubject` checks.
2. `Masarak.Infrastructure/Services/SessionService.cs`: Merge `SEC-01` session guards + `ENR-01` subject eligibility.
3. `Masarak.API/Hubs/LiveSessionHub.cs`: Preserve `SEC-01` room/generation safeguards + `ENR-01` `PerSubject` membership checks.
4. `Masarak.API/Controllers/SecuredControllers.cs`: Preserve `SEC-01` sanitized error envelopes + `ENR-01` purchaser/caller verification guards.
5. `Masarak.slnx`: Register `Masarak.Tests` and `Masarak.Tests.HybridEnrollment` cleanly.
6. `.gitignore`: Enforce targeted runtime/artifact ignores (`masarak_seed_data.sql`, `ApplicationLayer_AllCode.txt`, `Postman/generate_phase*.js`, `report.json`, `1-trace.network`, `node-v22.14.0-win-x64/`, `.angular/cache/`).

## 2. Security Scan Status

- `node scripts/security/scan-secrets.mjs D:\ITI\MVC\final project\Masarak\masarak-pub-candidate`: `31` hits (UI booleans `showPassword`, `AdminUsersController.cs` runtime generator, `DatabaseSeederSecurityTests.cs` synthetic test strings, `Postman/generate_phase4.js` / `Phase2Documentation.md` test payloads).
- `gitleaks`: **`BLOCKED`** (not installed locally).
- `trufflehog`: **`BLOCKED`** (not installed locally).
- **Historical Ancestry Exposure:** `origin/main` (`f261b2d` SMTP) and `origin/TestingMahran` / `origin/Fixes` (`6e8ff60` / `a57d6da` Agora) remain blocked from publication without Option B clean ancestry + credential rotation.

## 3. Separate Credential Rotation Checklist (No Secrets Exposed)

- [ ] **SMTP:** Revoke/rotate exposed SMTP credentials in provider console; verify new secret is stored only in environment/UserSecrets/KeyVault, never in `appsettings*.json` or Git.
- [ ] **Agora:** Rotate Agora App ID / App Certificate / token-signing keys in Agora Console; update deployment environment variables only.
- [ ] **Post-Rotation Gate:** Re-run `gitleaks` / `trufflehog` (once provisioned) and `scan-secrets.mjs` on the final candidate before any push to the approved **private** GitHub repository.
