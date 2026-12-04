# COLLAB-01 GitHub Publication Plan v1.0

**Decision pending.** Both source worktrees are recovery and evidence inputs. The founding team authorizes the option, exact private destination and outgoing refs in writing.

## Ref provenance and sequence

The local development input is `ai/sequential-setup@9133194`. Publish input is `publish/masarak-clean@c5a4ad2d6d1e5c5d6ff14030b095c68fb9f8ca49`, descended from `origin/main@afa2991`. The committed publication line carries core `8024daf`, shell `e7286c8`, Agora `17d61c7` and SEC `c5a4ad2`. Treat dirty SEC paths as separately sealed input. The earlier `publish/masarak-staging@4978d00` remains a historical source. [Worktree inventory](integration/WORKTREE-INVENTORY.md)

Local tracking records `origin/TestingMahran@6e8ff60` and `origin/Fixes@cf6f68f`, with `a57d6da` reachable from `origin/Fixes`. Both Agora credentials require provider-side rotation and old-key invalidation before candidate push. The owner verifies live remote reachability and authorizes containment of affected refs. Preserve a restricted incident record. Changing candidate history alone leaves earlier remote exposure in place.

1. Verify the approved backup and restoration process. Inventory tracked, staged and untracked inputs and seal each approved provenance and destination.
2. Reconcile PLAT-01 first, retaining PerSubject logic in shared paths and preserving verification identity checks. Close safe errors at `SecuredControllers.cs:171`, `/api/auth/*` rate limits, startup/seeder, Dev routes and private storage cutover.
3. Integrate the reviewed ENR model package, then follow the serial [tracker sequence](11_TASK_TRACKER.md). Certify the exact candidate tree and ref manifest against the applicable runtime and connected gates.
4. Use only approved refspecs and protect `main` and `integration/masarak-next` in the authorized private destination. Verify server-side SHA and checks after an expressly authorized push.

## Options and outgoing history

| Option | Disposition |
|---|---|
| A — Ancestry-preserving private repository | Start from `c5a4ad2`. Obtain independent SMTP revocation confirmation for `f261b2d`, signed restricted review of reachable `report.json`, and explicit dispositions for `masarak_seed_data.sql`, `ApplicationLayer_AllCode.txt`, `Postman/generate_phase3.js`, `Postman/generate_phase4.js`, `Postman/generate_phase5.js` and `Postman/generate_phase6.js`. Exclude them from the outgoing tip. Review their reachable objects for private data, credentials and source, and record owner consent, access restrictions and any fingerprint-specific historical exception. Every additional finding requires its own disposition. |
| B — Clean private root | Required if any Option A residual disposition is unsigned or unresolved. Seed an independent history root from the allowlisted reviewed snapshot. Record sanitized provenance and keep legacy refs outside the upload namespace. Recommended for the current candidate. |

Exclude populated settings, local environment files, signing material, raw uploads, dumps, reports, traces, browser auth state, runtime logs, runner state, build output and vendored runtimes. Admit sanitized manifests and synthetic fixtures by exact path. Inventory candidate index, committed tree and reachability separately. Review archive contents, binary inventory and ignored locations with authorized custodians.

### Gate Commands:

Execute in the approved isolated candidate repository, with pinned scanner versions and only the complete intended outgoing refs present. `$scanner` is the SHA-256-attested absolute path to the local `scripts/security/scan-secrets.mjs`, which may be outside the candidate. Required final commands exit `0`. Review any finding in restricted storage.

```powershell
git diff --check
git diff --cached --check
git for-each-ref --format="%(refname) %(objectname)" refs/heads refs/tags
gitleaks dir --redact=100 --exit-code 1 .
gitleaks git --redact=100 --exit-code 1 --log-opts=--all .
trufflehog git file://. --no-verification --fail
node $scanner --diff .
node $scanner .
```

The Node scanner is supplementary. Its diff mode reads `git diff HEAD`; directory mode covers eligible files and skips some paths and formats. An accepted exact-fingerprint disposition belongs to the reviewed release policy. Empty discovery, partial history, generic suppression or unverified exclusions block promotion. Record rotations for exposed Agora, JWT, Stripe, SMTP, admin and other affected credentials; confirm old credentials are invalidated and evaluate session invalidation where signing material was affected. [Security audit](integration/PUBLICATION-SECURITY-AUDIT.md)

## Recovery and authorization

Before push, quarantine a failed candidate and reconstruct it from the sealed inputs. Before any remote change, require sign-offs on the same SHA, verified backup, independent Codex `READY`, other-founder and custodian approvals, access controls and exact human authorization. After an incident, the owner may pause promotion, restrict access and rotate credentials. A ref removal, history rewrite, production deployment or schema recovery requires its own approval.
