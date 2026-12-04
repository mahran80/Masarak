import { fileURLToPath } from 'node:url';
import path from 'node:path';
import { existsSync } from 'node:fs';
import { createRequire } from 'node:module';
import { spawnSync } from 'node:child_process';

// 1. Determine repository root relative to import.meta.url
const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);
const repoRoot = path.resolve(__dirname, '../..');
const frontendPackagePath = path.join(
  repoRoot,
  'MasarkFront',
  'MasarkFront-main',
  'package.json'
);

// 2. Probe Node
function probeNode() {
  try {
    const version = typeof process.version === 'string' ? process.version.trim() : '';
    if (!version) {
      return { version: null, error: 'Node version not found in process.version' };
    }
    return { version, error: null };
  } catch (err) {
    return { version: null, error: `Failed to inspect Node version: ${err.message || 'Unknown error'}` };
  }
}

// 3. Probe .NET
function probeDotnet() {
  try {
    const res = spawnSync('dotnet', ['--version'], {
      timeout: 10000,
      encoding: 'utf8',
      shell: false,
      windowsHide: true,
    });

    if (res.error) {
      if (res.error.code === 'ETIMEDOUT') {
        return { version: null, error: 'dotnet execution timed out after 10 seconds' };
      }
      if (res.error.code === 'ENOENT') {
        return { version: null, error: 'dotnet executable not found on PATH' };
      }
      return { version: null, error: `Failed to execute dotnet: ${res.error.code || 'Execution error'}` };
    }

    if (res.signal) {
      return { version: null, error: `dotnet terminated with signal ${res.signal}` };
    }

    if (res.status !== 0) {
      return { version: null, error: `dotnet exited with code ${res.status}` };
    }

    const version = (res.stdout || '').trim();
    if (!version) {
      return { version: null, error: 'dotnet produced empty output' };
    }

    return { version, error: null };
  } catch (err) {
    return { version: null, error: `Failed to probe dotnet: ${err.code || err.message || 'Unknown error'}` };
  }
}

// 4. Probe Playwright
function probePlaywright(pkgPath) {
  try {
    if (!existsSync(pkgPath)) {
      return { version: null, error: 'Frontend package.json not found' };
    }

    let playwrightCli;
    try {
      const req = createRequire(pkgPath);
      playwrightCli = req.resolve('@playwright/test/cli');
    } catch (err) {
      return {
        version: null,
        error: `Failed to resolve @playwright/test/cli: ${err.code || 'MODULE_NOT_FOUND'}`,
      };
    }

    const res = spawnSync(process.execPath, [playwrightCli, '--version'], {
      timeout: 10000,
      encoding: 'utf8',
      shell: false,
      windowsHide: true,
    });

    if (res.error) {
      if (res.error.code === 'ETIMEDOUT') {
        return { version: null, error: 'Playwright execution timed out after 10 seconds' };
      }
      if (res.error.code === 'ENOENT') {
        return { version: null, error: 'Playwright CLI runner executable not found' };
      }
      return { version: null, error: `Failed to execute Playwright CLI: ${res.error.code || 'Execution error'}` };
    }

    if (res.signal) {
      return { version: null, error: `Playwright CLI terminated with signal ${res.signal}` };
    }

    if (res.status !== 0) {
      return { version: null, error: `Playwright CLI exited with code ${res.status}` };
    }

    const raw = (res.stdout || '').trim();
    const version = raw.replace(/^Version\s*/i, '').trim();
    if (!version) {
      return { version: null, error: 'Playwright CLI produced empty output' };
    }

    return { version, error: null };
  } catch (err) {
    return { version: null, error: `Failed to probe Playwright: ${err.code || err.message || 'Unknown error'}` };
  }
}

// Execute probes
const nodeResult = probeNode();
const dotnetResult = probeDotnet();
const playwrightResult = probePlaywright(frontendPackagePath);

const report = {
  node: nodeResult,
  dotnet: dotnetResult,
  playwright: playwrightResult,
};

// Emit JSON report
console.log(JSON.stringify(report, null, 2));

const allSucceeded =
  nodeResult.version !== null &&
  nodeResult.error === null &&
  dotnetResult.version !== null &&
  dotnetResult.error === null &&
  playwrightResult.version !== null &&
  playwrightResult.error === null;

process.exit(allSucceeded ? 0 : 1);
