Implement **POC-01 — Orchestration Pipeline Health Verification** after the local runner confirms developer approval. Follow the repository’s `AGENTS.md` and sequential editing workflow.

**Strict scope:** Create only `scripts/ai-workflow/verify-env.mjs`. Do not modify any other file, install dependencies, alter configuration, change branches, commit, or discard existing changes.

Repository context:

- The workflow scripts reside in `scripts/ai-workflow/`.
- The frontend package is `MasarkFront/MasarkFront-main/package.json`.
- That package declares `@playwright/test`; local Playwright command wrappers are present.
- Use Node built-ins only and the `.mjs` module format.

Implementation requirements:

1. Determine the repository root relative to `import.meta.url`.
2. Obtain Node’s version from `process.version`.
3. Run `dotnet --version` without a shell.
4. Use `createRequire` anchored to the frontend package to resolve `@playwright/test/cli`. Execute that CLI using `process.execPath` with `--version`, without a shell. Do not use npx or download packages.
5. Capture subprocess output and enforce a 10-second timeout per subprocess.
6. Trim versions and remove Playwright’s leading `Version ` label.
7. Handle each probe independently, including resolution errors, missing executables, nonzero exits, timeouts, and empty output.
8. Print exactly one JSON object to stdout with this structure:

   ```json
   {
     "node": { "version": "vX.Y.Z", "error": null },
     "dotnet": { "version": "X.Y.Z", "error": null },
     "playwright": { "version": "X.Y.Z", "error": null }
   }
   ```

9. Failed entries must contain `version: null` and a concise error string. Do not print raw stack traces, environment variables, or subprocess logs.
10. Complete every probe and emit the report before exiting. Exit 0 only if all three probes succeed; otherwise exit 1.
11. Keep execution read-only and independent of the caller’s working directory.

Run this exact gate from the repository root:

```text
node scripts/ai-workflow/verify-env.mjs
```

The gate must exit 0 and output valid JSON containing three successful version results. If a prerequisite is missing, report the failure without installing anything or weakening the success criteria.

Check for unintended changes while preserving the pre-existing working tree. Report the modified file, exact gate command, actual exit code and output, and any unresolved issues. Stop after completing this task.



## REPAIR REQUIRED (Attempt 1 of 3)
The independent gate commands failed with the following error output:
COMMAND: node scripts/ai-workflow/verify-env.mjs
EXIT CODE: 1
OUTPUT:
node:internal/modules/cjs/loader:1404
--------------------------------------

Please inspect the failure and fix the code strictly within the allowed files. Do not skip or disable tests.


## REPAIR REQUIRED (Attempt 2 of 3)
The independent gate commands failed with the following error output:
COMMAND: node scripts/ai-workflow/verify-env.mjs
EXIT CODE: 1
OUTPUT:
node:internal/modules/cjs/loader:1404
--------------------------------------

Please inspect the failure and fix the code strictly within the allowed files. Do not skip or disable tests.


## REPAIR REQUIRED (Attempt 3 of 3)
The independent gate commands failed with the following error output:
COMMAND: node scripts/ai-workflow/verify-env.mjs
EXIT CODE: 1
OUTPUT:
node:internal/modules/cjs/loader:1404
--------------------------------------

Please inspect the failure and fix the code strictly within the allowed files. Do not skip or disable tests.
