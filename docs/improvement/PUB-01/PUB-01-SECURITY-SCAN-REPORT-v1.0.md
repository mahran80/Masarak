# PUB-01 Sanitized Security Scan Report v1.0

**Target:** `D:\ITI\MVC\final project\Masarak\masarak-pub-candidate` (`c5a4ad2`)  
**Tools:** `gitleaks 8.30.1`, `trufflehog 3.100.1`, `scripts/security/scan-secrets.mjs`

| Tool | Command Scope | Native Exit | Findings |
|---|---|---|---|
| `gitleaks dir` | Candidate directory (`--redact=100`) | `1` | `2` |
| `trufflehog filesystem` | Candidate directory (`--no-verification --fail`) | `183` | `1` |
| `scan-secrets.mjs` | Candidate directory | `1` | `31` |

## Classified Findings (Zero Secret Values Printed)

1. **`Masarak.API/appsettings.json`** (`gitleaks`: `stripe-access-token`, `scan-secrets.mjs`) -> **`PLACEHOLDER`**
2. **`Masarak.Tests/UnitTests/Security/JwtValidationTests.cs`** (`gitleaks`: `generic-api-key`) -> **`TEST_FIXTURE`**
3. **`MasarkFront/MasarkFront-main/angular.json:6`** (`trufflehog`: `NpmToken`) -> **`FALSE_POSITIVE`**
4. **`Masarak.API/Controllers/AdminUsersController.cs`**, **`DatabaseSeeder.cs`**, **`DatabaseSeederSecurityTests.cs`**, **`login.ts` / `signup.ts` (`showPassword`)** (`scan-secrets.mjs`) -> **`FALSE_POSITIVE`** / **`TEST_FIXTURE`** (UI booleans & runtime password generator).
5. **`Postman/generate_phase4.js`**, **`Phase2Documentation.md`**, **`verify_app_shell.js`** (`scan-secrets.mjs`) -> **`TEST_FIXTURE`** / **`EXCLUDED_FROM_PUBLICATION`** (local Postman/acceptance scripts).
6. **Historical `origin/main` (`f261b2d` SMTP) & `origin/TestingMahran`/`Fixes` (`6e8ff60`/`a57d6da` Agora):** -> **`KNOWN_HISTORICAL_ACCEPTED_RISK`** (owner-confirmed expired/no longer relevant; excluded from clean-history Option B root commit).

**Active Secrets Found:** `0` (`ACTIVE_OR_POTENTIALLY_ACTIVE_SECRET`: None).
