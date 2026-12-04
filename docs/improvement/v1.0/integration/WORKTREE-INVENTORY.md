# COLLAB-01-B3 Worktree Inventory

**Status:** Read-only inventory of local Git evidence. Remote names and SHAs below describe locally available tracking refs. No live GitHub inventory or provider settings were verified.

## Worktrees and ancestry

| Evidence | Main worktree | Publication worktree | Remote-tracking baseline |
|---|---|---|---|
| Location | `D:\ITI\MVC\final project\Masarak\Masarak` | `D:\ITI\MVC\final project\Masarak\masarak-publish` | `refs/remotes/origin/main` in the shared Git database |
| Branch and commit | `ai/sequential-setup@9133194adcf1c19de1d92ff7fb198cca40228af4` | `publish/masarak-clean@c5a4ad2d6d1e5c5d6ff14030b095c68fb9f8ca49` | `origin/main@afa2991d9a571d8aa400cc97bae85834cdc1f34f` |
| Tracked files at commit | 3,127 | 691 | 281 |
| Reachable commits | 91 | 35 | 31 |
| Behind / ahead of `origin/main` | 0 / 60 | 0 / 4 | 0 / 0 |
| Saved preflight status | 57 unstaged tracked, 460 untracked, no staged entries | 6 unstaged tracked, no untracked or staged entries | Ref only |
| Earlier 497-path baseline recorded by B3 | 57 unstaged tracked, 497 untracked, no staged entries | Same six unstaged tracked entries | Ref only |
| Post-COLLAB-01 plan review | 57 unstaged tracked, 592 untracked, no staged entries | Same six unstaged tracked entries | Ref only |
| FIX2 live census | 57 unstaged tracked, 596 untracked, no staged entries | See the recorded publication census above | Ref only |
| Committed EF migration head | `20260712013526_AddProfileFields` | `20260712013526_AddProfileFields` | `20260628022529_Phase6_Notifications` |
| Working-copy schema | Untracked ENR migration and designer with modified model and snapshot | Committed schema head | Ref only |
| Candidate role | Source for reviewed ENR and other explicitly approved file changes | Starting commit and source of the six SEC repair files | Legacy PR ancestry and exposure reference |

The two local branch tips share merge base `afa2991`. The publication lineage is `afa2991` → `8024daf` sanitized platform baseline → `e7286c8` app shell → `17d61c7` Agora integration → `c5a4ad2` SEC-01. Main descends from `75959d1` through its Playwright baseline commit `9133194`. Recent ancestry before `75959d1` includes `dec8d32`, `0db9b15`, and `cba825a`. Local `main@b7342f8` has 235 tracked files, is 13 commits behind `origin/main`, and ends at `20260625073257_AddSessionStatusScheduledAtIndex`. The two worktree tips share committed snapshot blob `42ad4b07b0f3bea0eba97920a02b6dc0712024c9`.

## Dirty inputs and preflight coverage

The full 57-path Main tracked inventory and the saved 460-entry untracked inventory are in [main-git-status.txt](../../../../../scratch/collab01-preflight/main-git-status.txt). Tracked changes span the API controllers, middleware, hub, application interfaces and DTOs, EF model, commercial services, solution, Angular authentication and subscription tests, shell, and RTC client.

The earlier 497-path B3 figure was already 37 above the saved preflight. The later review recorded **592 untracked paths**, a net increase of **95** over 497, including **90** paths under `docs/improvement/COLLAB-01/v1.0/`. The worktree also contains `scratch/collab01-*` preflight and batch artifacts, including prompts and output bundles. The live census, with the four later FIX2/FIX1 scratch artifacts excluded, reproduces 592. In that reconstruction, `docs` rises from 192 to 272 and `scratch` from 227 to 242. Those net root changes are **80 + 15 = 95**. The 90 package paths are a review-time count inside `docs`; the earlier B3 evidence gives root totals, so it cannot identify individual file additions or removals behind the net change. [Plan review](../reviews/COLLAB-01-PLAN-REVIEW-v1.0.md)

The FIX2 census found **596** untracked paths, still including 90 package paths, and 46 under `scratch/collab01-*` across `collab01-preflight` (30) and `collab01-batches` (16). The four scratch paths added since the review are `fix-spec.prompt.txt`, `fix-spec.bundle.md`, `fix-gov.prompt.txt` and `fix-gov.bundle.md`, all under `scratch/collab01-batches/`. These files are local authoring artifacts. A fresh path and hash ledger is required before using current bytes as implementer inputs.

| Root | Earlier B3 | FIX2 live |
|---|---:|---:|
| `.agents` | 27 | 27 |
| `.delegate` | 2 | 2 |
| `1-trace.network` | 1 | 1 |
| `AGENTS.md` | 1 | 1 |
| `docs` | 192 | 272 |
| `Masarak.Domain` | 1 | 1 |
| `Masarak.Infrastructure` | 3 | 3 |
| `Masarak.Tests.HybridEnrollment` | 3 | 3 |
| `MasarkFront` | 30 | 30 |
| `scratch` | 227 | 246 |
| `scripts` | 9 | 9 |
| `skills-lock.json` | 1 | 1 |
| **Total** | **497** | **596** |

Publication’s six unstaged files are exactly:

- `Masarak.API/Controllers/StudentAcademicController.cs`
- `Masarak.API/Extensions/GlobalExceptionMiddleware.cs`
- `Masarak.API/Hubs/LiveSessionHub.cs`
- `Masarak.API/Masarak.API.csproj`
- `Masarak.Infrastructure/Services/SessionService.cs`
- `Masarak.Tests/IntegrationTests/Security/LiveSessionAuthorizationTests.cs`

The saved publication status matches the live path list observed at B3. The Cycle 3 review attributes the two latest repair paths to the hub and its authorization tests. The other four are earlier repair inputs. The current status list cannot prove the exact Cycle 3 patch boundary without pre-cycle content hashes. [Saved publication status](../../../../../scratch/collab01-preflight/publish-git-status.txt), [SEC-01 Cycle 3 final review](../../../SEC-01-v1.6-CODEX-FINAL-REVIEW.md)

| Saved comparison | DIFFERENT | MAIN_ONLY | PUBLISH_ONLY | Total |
|---|---:|---:|---:|---:|
| `worktree-source-diff.csv` | 159 | 3,736 | 13 | 3,908 |
| `clean-worktree-diff.csv` | 159 | 3,622 | 9 | 3,790 |
| `clean-source-code-diff.txt` | 159 | 8 | 9 | 176 |
| Reconciliation core including three ENR test sources from the raw CSV | 159 | 11 | 9 | 179 |

The requested `clean-source-code-diff.csv` is absent in the observed directory. The saved `.txt` and raw CSV support the 179-row reconciliation scope as documented in the companion manifest. The raw CSV includes runtime artifacts and a historical representation of the upload placeholders. The current publication Git index reports zero tracked paths under `Masarak.API/wwwroot/uploads/`. Treat the raw CSV as preflight evidence and the live index as the authority for candidate staging. [Preflight raw CSV](../../../../../scratch/collab01-preflight/worktree-source-diff.csv), [Clean source list](../../../../../scratch/collab01-preflight/clean-source-code-diff.txt), [Reconciliation manifest](WORKTREE-RECONCILIATION-MANIFEST.md)

## Remote-tracking branch census

Counts are commits behind / ahead of `origin/main`. `origin/HEAD` is a symbolic ref to `origin/main`, so the table contains 25 branches.

| Branch | Tip | Behind / ahead | Tracked files |
|---|---|---:|---:|
| `origin/AcademicCore` | `5884b1f` | 20 / 0 | 156 |
| `origin/Ai` | `fa6ec0e` | 0 / 39 | 257 |
| `origin/Anynomus` | `fa6ac0e` | 0 / 46 | 3,082 |
| `origin/Assessment` | `3719a35` | 18 / 0 | 190 |
| `origin/Dashboard` | `67d96c5` | 11 / 0 | 304 |
| `origin/FinalGhanem` | `395c312` | 0 / 40 | 3,077 |
| `origin/Fixes` | `cf6f68f` | 0 / 39 | 3,072 |
| `origin/FixesUI` | `958cabb` | 0 / 48 | 3,078 |
| `origin/ForntTest` | `f25525e` | 31 / 1 | 76 |
| `origin/FrontTest` | `71a7785` | 31 / 1 | 87 |
| `origin/HabibaFinal` | `6ad12c5` | 26 / 0 | 504 |
| `origin/HabibaUi` | `75959d1` | 0 / 59 | 3,125 |
| `origin/Testing` | `a6f02c5` | 6 / 0 | 469 |
| `origin/Testing8` | `9acc424` | 30 / 2 | 3,019 |
| `origin/Testing9` | `46a79e4` | 0 / 11 | 3,006 |
| `origin/TestingAlaa` | `521bcab` | 6 / 0 | 726 |
| `origin/TestingMahran` | `6e8ff60` | 0 / 21 | 3,004 |
| `origin/amrfront` | `f02104b` | 31 / 23 | 696 |
| `origin/ghanemTesting` | `46a79e4` | 0 / 11 | 3,004 |
| `origin/habiba` | `f261b2c` | 31 / 14 | 2,936 |
| `origin/main` | `afa2991` | 0 / 0 | 281 |
| `origin/phase1` | `3debf67` | 30 / 0 | 119 |
| `origin/phase3` | `5c685cf` | 16 / 0 | 241 |
| `origin/revert-1-Testing` | `8f1b640` | 14 / 0 | 243 |
| `origin/signalR` | `9f0efe4` | 21 / 0 | 181 |

The local `origin/TestingMahran` ref points at the first Agora exposure commit. Treat that ref as evidence of possible prior remote exposure. Current GitHub branch existence and historical access remain unverified. [Publication security audit](PUBLICATION-SECURITY-AUDIT.md)

## Reproduction

From Main, use `git worktree list --porcelain`, `git --no-optional-locks status --porcelain=v1 --untracked-files=all`, `git --no-optional-locks -c core.quotePath=false ls-files --others --exclude-standard`, `git for-each-ref refs/remotes`, `git ls-tree -r --name-only <ref>`, `git rev-list --left-right --count origin/main...<ref>`, and `git merge-base ai/sequential-setup publish/masarak-clean`. Substitute one exact known ref for `<ref>`. Group the untracked listing by the first path component and count the package and scratch prefixes separately. For equivalent publication commands use `git -c 'safe.directory=D:/ITI/MVC/final project/Masarak/masarak-publish' -C ../masarak-publish` followed by the subcommand. The one-command trust setting was needed under the read-only sandbox account. `git diff HEAD --check` exited `0` in both worktrees in the earlier inspection. Builds, SQL validation, and application tests were outside this inspection.
