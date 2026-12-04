import { test as base, expect, Browser, BrowserContext, Page, TestInfo } from '@playwright/test';
import {
  setupMockApi,
  MockApiController,
  Role,
  SYNTHETIC_USERS,
  SYNTHETIC_PASSWORD,
  DiagnosticSink,
} from '../helpers/mock-api';

declare const require: (id: string) => unknown;

interface RuntimeProcess {
  readonly pid: number;
  readonly env: Record<string, string | undefined>;
}

interface RuntimeFs {
  existsSync(path: string): boolean;
  mkdirSync(path: string, options?: { recursive?: boolean }): string | undefined;
  writeFileSync(path: string, data: string, options?: { encoding?: string; flag?: string }): void;
  readFileSync(path: string, options?: { encoding?: string }): string;
  renameSync(from: string, to: string): void;
  unlinkSync(path: string): void;
}

interface RuntimePath {
  resolve(...segments: string[]): string;
  join(...segments: string[]): string;
  dirname(p: string): string;
}

const runtimeProcess = require('node:process') as RuntimeProcess;
const runtimeFs = require('node:fs') as RuntimeFs;
const runtimePath = require('node:path') as RuntimePath;

export interface AuthFixtureOptions {
  role: 'Guest' | Role;
}

export interface AuthFixtures {
  mockApi: MockApiController;
  page: Page;
  autoAudit: void;
}

interface ProjectUse {
  viewport?: { width: number; height: number } | null;
  locale?: string;
  timezoneId?: string;
}

const workerRoleStatePromises = new Map<string, Promise<string>>();

export async function generateRoleState(
  browser: Browser,
  workerIndex: number,
  projectName: string,
  projectUse: ProjectUse,
  role: Role,
): Promise<string> {
  const runId = runtimeProcess.env['MASARAK_RUN_ID'] || `run-${Date.now()}`;
  const dir = `tests/e2e/.auth/${runId}/${projectName}/worker-${workerIndex}`;

  if (runtimeFs && !runtimeFs.existsSync(dir)) {
    runtimeFs.mkdirSync(dir, { recursive: true });
  }

  const roleLower = role.toLowerCase();
  const tmpAuthFile = `${dir}/${roleLower}.tmp.json`;
  const finalAuthFile = `${dir}/${roleLower}.json`;

  const context = await browser.newContext({
    baseURL: 'http://127.0.0.1:4200',
    viewport: projectUse.viewport || { width: 1280, height: 800 },
    locale: projectUse.locale || 'ar-EG',
    timezoneId: projectUse.timezoneId || 'Africa/Cairo',
  });

  const mockApi = await setupMockApi(context, {
    purpose: 'bootstrap',
    projectName,
    workerIndex,
    testId: `bootstrap-${projectName}-${roleLower}`,
  });

  const page = await context.newPage();
  await mockApi.attachPage(page, `bootstrap-page-${roleLower}`);
  await page.clock.setFixedTime(new Date('2026-11-12T10:00:00.000Z'));

  try {
    await page.goto('/auth/login', { waitUntil: 'domcontentloaded' });
    await expect(page.locator('app-login')).toBeVisible({ timeout: 5000 });

    // Assert empty authentication before credentials entry
    const preAuth = await page.evaluate(() => ({
      accessToken: localStorage.getItem('masarak_access_token'),
      refreshToken: localStorage.getItem('masarak_refresh_token'),
      user: localStorage.getItem('masarak_user'),
    }));
    if (preAuth.accessToken !== null || preAuth.refreshToken !== null || preAuth.user !== null) {
      throw new Error(`Bootstrap context must start with clean storage, found: ${JSON.stringify(preAuth)}`);
    }

    await page.locator('#email').fill(SYNTHETIC_USERS[role].email);
    await page.locator('#password').fill(SYNTHETIC_PASSWORD);

    const submitBtn = page.locator('app-login button[type="submit"]');
    await expect(submitBtn).toBeEnabled();
    await submitBtn.click();

    // Fast storage check: tokens written upon login response (Correct 3rd argument for options)
    await page.waitForFunction(
      () => {
        return (
          localStorage.getItem('masarak_access_token') !== null &&
          localStorage.getItem('masarak_user') !== null
        );
      },
      undefined,
      { timeout: 5000 },
    );

    const storedAuth = await page.evaluate(() => ({
      accessToken: localStorage.getItem('masarak_access_token'),
      refreshToken: localStorage.getItem('masarak_refresh_token'),
      user: localStorage.getItem('masarak_user'),
    }));

    if (storedAuth.accessToken !== `fake-jwt-token-${roleLower}`) {
      throw new Error(`Bootstrap failed: invalid accessToken for ${role}: ${storedAuth.accessToken}`);
    }
    if (storedAuth.refreshToken !== `fake-refresh-token-${roleLower}`) {
      throw new Error(`Bootstrap failed: invalid refreshToken for ${role}: ${storedAuth.refreshToken}`);
    }
    if (!storedAuth.user) {
      throw new Error(`Bootstrap failed: missing masarak_user in storage for ${role}`);
    }
    const expectedUser = SYNTHETIC_USERS[role];
    const parsedUser = JSON.parse(storedAuth.user) as Record<string, unknown>;
    if (
      parsedUser.id !== expectedUser.userId ||
      parsedUser.email !== expectedUser.email ||
      parsedUser.fullName !== expectedUser.fullName ||
      parsedUser.role !== role
    ) {
      throw new Error(`Bootstrap failed: invalid user object for ${role}: ${storedAuth.user}`);
    }

    const roleRoutes: Record<Role, string> = {
      Admin: '/dashboard/admin',
      Teacher: '/dashboard/teacher',
      Student: '/dashboard/student',
      Parent: '/dashboard/parent',
    };
    await page.waitForURL(`**${roleRoutes[role]}`, { waitUntil: 'commit', timeout: 5000 });
    await mockApi.waitForDashboardReady(page, role);

    // Save storage state to temporary file
    await context.storageState({ path: tmpAuthFile });

    await page.close();
    const outcome = await mockApi.finalize({ closeContext: true });
    if (outcome.violations.length > 0) {
      throw new Error(`Bootstrap audit violations for ${role}: ${JSON.stringify(outcome.violations)}`);
    }

    // Publish final file atomically only after clean finalization
    if (runtimeFs) {
      runtimeFs.renameSync(tmpAuthFile, finalAuthFile);
    }
    return finalAuthFile;
  } catch (err) {
    if (runtimeFs && runtimeFs.existsSync(tmpAuthFile)) {
      try {
        runtimeFs.unlinkSync(tmpAuthFile);
      } catch {}
    }
    await context.close().catch(() => {});
    throw err;
  }
}

export function getCachedRoleState(
  browser: Browser,
  workerIndex: number,
  projectName: string,
  projectUse: ProjectUse,
  role: Role,
): Promise<string> {
  const runId = runtimeProcess.env['MASARAK_RUN_ID'] || 'run-default';
  const cacheKey = `${runId}:${projectName}:${workerIndex}:${role}`;
  let existing = workerRoleStatePromises.get(cacheKey);
  if (!existing) {
    existing = generateRoleState(browser, workerIndex, projectName, projectUse, role);
    workerRoleStatePromises.set(cacheKey, existing);
  }
  return existing;
}

export const test = base.extend<AuthFixtureOptions & AuthFixtures>({
  role: ['Guest', { option: true }],

  storageState: async ({ browser, role }, use, testInfo) => {
    if (role === 'Guest') {
      await use(undefined);
      return;
    }

    const statePath = await getCachedRoleState(
      browser,
      testInfo.workerIndex,
      testInfo.project.name,
      testInfo.project.use as ProjectUse,
      role as Role,
    );
    await use(statePath);
  },

  mockApi: async ({ context }, use, testInfo) => {
    const controller = await setupMockApi(context, {
      purpose: 'test',
      projectName: testInfo.project.name,
      workerIndex: testInfo.workerIndex,
      testId: testInfo.testId,
    });
    await use(controller);
  },

  page: async ({ page, mockApi }, use, testInfo) => {
    await mockApi.attachPage(page, `test-page-${testInfo.testId}`);
    await page.clock.setFixedTime(new Date('2026-11-12T10:00:00.000Z'));
    await use(page);
  },

  autoAudit: [
    async ({ context, mockApi }, use, testInfo) => {
      let testThrew = false;
      try {
        await use();
      } catch (err) {
        testThrew = true;
        throw err;
      } finally {
        const sink: DiagnosticSink = {
          attach: async (name, opts) => {
            await testInfo.attach(name, opts);
          },
        };

        const outcome = await mockApi.finalize({
          failed: testThrew,
          testInfoStatus: testInfo.status,
          testInfoErrors: testInfo.errors as unknown[],
          sink,
        });

        if (outcome.violations.length > 0 && !testThrew) {
          throw new Error(`Audit failures detected at teardown:\n${JSON.stringify(outcome.violations, null, 2)}`);
        }
      }
    },
    { auto: true },
  ],
});

export { expect };
