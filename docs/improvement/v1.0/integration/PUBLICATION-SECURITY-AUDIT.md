# COLLAB-01 Publication Security Audit

This is a local audit record. Live ref state, credential rotations, candidate scans and runtime gates require fresh evidence.

| Scope | Recorded inventory | Disposition |
|---|---|---|
| `ai/sequential-setup@9133194` | 91 reachable commits and 3,127 tracked paths in the audit inventory. Contains both reported Agora exposures, legacy artifacts and vendored Node. | Preserve as restricted reconciliation input. |
| `publish/masarak-clean@c5a4ad2` | 35 reachable commits and 691 tracked paths. Carries legacy SMTP and artifact history. Six SEC repair paths require working-copy provenance. | Candidate source. Prefer an independent private root. |
| `origin/main@afa2991` | 31 reachable commits and legacy report/generators. | Historical source. |
| `origin/TestingMahran`, `origin/Fixes` | Local tracking shows `6e8ff60` on the former and `a57d6da` reachable from `origin/Fixes@cf6f68f`. Other tracking descendants are recorded in the specialist evidence. | Treat Agora as exposed. Verify rotation, invalidation and approved remote-ref containment before candidate push. |

The SMTP secret recorded at `f261b2d` has an owner-reported revocation dated 2026-11-20. Independently confirm it. Inventory and rotate any affected JWT, Stripe, seed/admin, storage, SQL, SMTP and AI-provider credentials through their owners. Record only masked correlation, timestamp, scope and verification. [Security investigation](../specialist-reports/security-engineer.md) · [Risk register](../../../SEC-01-PUBLICATION-RISK-REGISTER-v1.0.md)

## Runtime release gates

| Surface | Required evidence |
|---|---|
| Startup and auth | SEC-01A/B seeder and JWT gates, approved Student/Parent public allowlist, `/api/auth/*` rate-limit policy with isolated `429` and successful ordinary traffic, and Dev routes absent outside Development and Admin-only inside it. |
| Parent and Stripe errors | Constant safe error envelopes for parent actions, including the raw `StripeException` seam at `SecuredControllers.cs:171`. Keep beneficiary, original purchaser and current linkage validation in every applicable ENR path. |
| SEC overlay and PerSubject | Preserve ENR-01 checks in `StudentAcademicController.cs`, `SessionService.cs` and `LiveSessionHub.cs`. ENR-02 closes fail-closed purchase/placement intersection in those paths and attendance. Verify generation barriers and zero denied side effects. |
| Uploads and content | Private local and Azure storage for assignments, exam answers and content documents; allow avatars only on the reviewed public upload boundary. Verify type/size/signature, authenticated resource-specific delivery and the legacy inventory and ACL cutover. |
| ENR placement and EXM release | Authoritative payment and terminal refund, race-safe seat counts and no early assessment result, key or score in API, cached report or event output. |
| Transport and audit output | Verify CORS, hosts, TLS and query/header redaction. Export no runtime configuration, auth state, trace credentials or personal data. |

## Option A historical dispositions

| Path or object | Tip and retained-history decision |
|---|---|
| `f261b2d` and reachable `report.json` | Confirm SMTP revocation and expired or revoked session material. Exclude raw reports from the tip. Sign a per-object or fingerprint disposition and inspect for durable identifiers. |
| `masarak_seed_data.sql` | Exclude from tip and review reachable copies for PII, password hashes and private fixture data. Require signed owner disposition of residual retained data and access. |
| `ApplicationLayer_AllCode.txt` | Exclude from tip, scan reachable copies and obtain signed source-disclosure disposition. |
| `Postman/generate_phase3.js`, `Postman/generate_phase4.js`, `Postman/generate_phase5.js`, `Postman/generate_phase6.js` | Exclude each file from tip. Review each reachable copy for live values, endpoint identifiers and copied data. Record separate disposition by path. |
| Upload payloads, Newman output, `1-trace.network`, archives and vendored Node | Exclude from tip, inspect excluded artifacts in restricted custody, classify reachable copies, and rotate any live credentials found. |

An unsigned or unresolved Option A finding requires Option B and a fresh outgoing scan. A private root or private visibility does not invalidate exposed material.

### Gate Commands:

In the approved isolated outgoing repository, run the primary scanners over the full intended history. The local supplementary scanner can also inspect an explicitly supplied directory from the original repo. `$scanner` must resolve to the sealed script.

```powershell
gitleaks dir --redact=100 --exit-code 1 .
gitleaks git --redact=100 --exit-code 1 --log-opts=--all .
trufflehog git file://. --no-verification --fail
node $scanner .
```

The supplementary scanner accepts `node scripts/security/scan-secrets.mjs .` from a tree that contains the script. It has heuristic placeholder exceptions, skips some archives and directories and omits history. Keep any exception to exact reviewed fixture fingerprints. For the local script, exit `1` denotes a finding and `2` incomplete execution. A final certification records exit `0`, full outgoing ref coverage and zero unresolved findings. Keep archive and SQL-dump review evidence separately. [Publication plan](../10_GITHUB_PUBLICATION_PLAN.md)
