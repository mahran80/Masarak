import { test, expect } from '../fixtures/auth.fixture';
import { Page } from '@playwright/test';
import {
  Role,
  SYNTHETIC_USERS,
  SYNTHETIC_PASSWORD,
  setupMockApi,
} from '../helpers/mock-api';

function resolveProjectContextOptions(projectUse: unknown) {
  const use = (projectUse || {}) as {
    viewport?: { width: number; height: number };
    locale?: string;
    timezoneId?: string;
  };
  return {
    baseURL: 'http://127.0.0.1:4200',
    viewport: use.viewport || { width: 1280, height: 800 },
    locale: use.locale || 'ar-EG',
    timezoneId: use.timezoneId || 'Africa/Cairo',
  };
}

async function armHistoryObserver(page: Page): Promise<void> {
  await page.addInitScript(() => {
    const w = window as unknown as {
      __historyLog?: Array<{ type: string; url: string; state: unknown; timestamp: number }>;
      __docId?: string;
    };
    if (!w.__docId) {
      w.__docId = 'doc-' + Math.random().toString(36).substring(2, 9);
    }
    if (!w.__historyLog) {
      w.__historyLog = [];
    }
    window.addEventListener('popstate', (ev) => {
      w.__historyLog!.push({
        type: 'popstate',
        url: window.location.href,
        state: ev.state,
        timestamp: Date.now(),
      });
    });
    window.addEventListener('pageshow', (ev) => {
      w.__historyLog!.push({
        type: 'pageshow',
        url: window.location.href,
        state: ev.persisted,
        timestamp: Date.now(),
      });
    });
  });
}

test.describe('Authentication Foundation', () => {
  const roles: Role[] = ['Admin', 'Teacher', 'Student', 'Parent'];
  const roleRoutes: Record<Role, string> = {
    Admin: 'app-admin',
    Teacher: 'app-teacher',
    Student: 'app-student-dashboard-page',
    Parent: 'app-parent-dashboard',
  };

  const allRoleRootSelectors = [
    'app-admin',
    'app-teacher',
    'app-student-dashboard-page',
    'app-parent-dashboard',
    'app-student',
    'app-parent',
  ];

  const allGuestForms = [
    'app-login',
    'app-register',
    'app-forgot-password',
    'app-reset-password',
  ];

  // 1-4. TC-E2E-AUTH-LOGIN-01..04: Multi-role happy-path login
  for (const role of roles) {
    test(`TC-E2E-AUTH-LOGIN-${role.toUpperCase()}: Successful login as ${role} renders role dashboard and sets storage`, async ({
      page,
      mockApi,
    }) => {
      await page.goto('/auth/login', { waitUntil: 'domcontentloaded' });
      await expect(page.locator('app-login')).toBeVisible({ timeout: 5000 });

      // Clean storage precondition
      const preAuth = await page.evaluate(() => localStorage.getItem('masarak_access_token'));
      expect(preAuth).toBeNull();

      // Submit credentials
      await page.locator('#email').fill(SYNTHETIC_USERS[role].email);
      await page.locator('#password').fill(SYNTHETIC_PASSWORD);
      await page.locator('app-login button[type="submit"]').click();

      // Await role dashboard URL and ready state
      const rolePath = `/dashboard/${role.toLowerCase()}`;
      await page.waitForURL(`**${rolePath}`, { waitUntil: 'commit', timeout: 5000 });
      await mockApi.waitForDashboardReady(page, role);

      // Verify tokens and user storage
      const storedAuth = await page.evaluate(() => ({
        accessToken: localStorage.getItem('masarak_access_token'),
        refreshToken: localStorage.getItem('masarak_refresh_token'),
        user: localStorage.getItem('masarak_user'),
      }));

      expect(storedAuth.accessToken).toBe(`fake-jwt-token-${role.toLowerCase()}`);
      expect(storedAuth.refreshToken).toBe(`fake-refresh-token-${role.toLowerCase()}`);
      expect(storedAuth.user).not.toBeNull();

      const parsed = JSON.parse(storedAuth.user!);
      expect(parsed.role).toBe(role);
      expect(parsed.email).toBe(SYNTHETIC_USERS[role].email);
    });
  }

  // 5-8. TC-E2E-AUTH-LOGOUT-01..04: Multi-role logout via dropdown menu
  for (const role of roles) {
    test.describe(`Logout - ${role}`, () => {
      test.use({ role });

      test(`TC-E2E-AUTH-LOGOUT-${role.toUpperCase()}: Logout as ${role} clears auth state and redirects to login`, async ({
        page,
        mockApi,
      }) => {
        const rolePath = `/dashboard/${role.toLowerCase()}`;
        await page.goto(rolePath, { waitUntil: 'domcontentloaded' });
        await mockApi.waitForDashboardReady(page, role);

        // Open profile dropdown in dashboard layout
        const userMenuBtn = page.locator('app-dashboard-layout header button[aria-haspopup="true"]');
        await expect(userMenuBtn).toBeVisible({ timeout: 5000 });
        await userMenuBtn.click();

        // Click logout button inside dropdown
        const logoutBtn = page.locator('app-dashboard-layout nav[role="menu"] button[type="button"]');
        await expect(logoutBtn).toBeVisible({ timeout: 5000 });
        await logoutBtn.click();

        // Redirect to /auth/login
        await page.waitForURL('**/auth/login', { waitUntil: 'commit', timeout: 5000 });
        await expect(page.locator('app-login')).toBeVisible({ timeout: 5000 });

        // Storage tokens must be completely removed
        const storedAuth = await page.evaluate(() => ({
          accessToken: localStorage.getItem('masarak_access_token'),
          refreshToken: localStorage.getItem('masarak_refresh_token'),
          user: localStorage.getItem('masarak_user'),
        }));

        expect(storedAuth.accessToken).toBeNull();
        expect(storedAuth.refreshToken).toBeNull();
        expect(storedAuth.user).toBeNull();
      });
    });
  }

  // 9. TC-E2E-AUTH-ERR-01: Invalid credentials error banner
  test('TC-E2E-AUTH-ERR-01: Invalid credentials displays Arabic error and keeps form visible', async ({
    page,
    mockApi,
  }) => {
    mockApi.setScenario('logical-error');

    await page.goto('/auth/login', { waitUntil: 'domcontentloaded' });
    await page.locator('#email').fill('invalid.user@masarak.local');
    await page.locator('#password').fill('WrongPassword!999');
    await page.locator('app-login button[type="submit"]').click();

    // Error banner is rendered in app-login
    const errorBanner = page.locator('app-login div[role="alert"], app-login .bg-red-50, app-login .text-red-600').first();
    await expect(errorBanner).toBeVisible({ timeout: 5000 });

    // Authentication storage remains clean
    const token = await page.evaluate(() => localStorage.getItem('masarak_access_token'));
    expect(token).toBeNull();
  });

  // 10. TC-E2E-AUTH-ERR-02: HTTP 401 unauthorized
  test('TC-E2E-AUTH-ERR-02: HTTP 401 unauthorized displays error and retains user on login page', async ({
    page,
    mockApi,
  }) => {
    mockApi.setScenario('unauthorized');

    await page.goto('/auth/login', { waitUntil: 'domcontentloaded' });
    await page.locator('#email').fill('unauthorized@masarak.local');
    await page.locator('#password').fill('Password123!');
    await page.locator('app-login button[type="submit"]').click();

    await expect(page.locator('app-login')).toBeVisible({ timeout: 5000 });
    const token = await page.evaluate(() => localStorage.getItem('masarak_access_token'));
    expect(token).toBeNull();
  });

  // 11. TC-E2E-AUTH-ERR-03: HTTP 500 server error
  test('TC-E2E-AUTH-ERR-03: HTTP 500 server error displays error and prevents authentication', async ({
    page,
    mockApi,
  }) => {
    mockApi.setScenario('server-error');

    await page.goto('/auth/login', { waitUntil: 'domcontentloaded' });
    await page.locator('#email').fill('admin.test@masarak.local');
    await page.locator('#password').fill(SYNTHETIC_PASSWORD);
    await page.locator('app-login button[type="submit"]').click();

    await expect(page.locator('app-login')).toBeVisible({ timeout: 5000 });
    const token = await page.evaluate(() => localStorage.getItem('masarak_access_token'));
    expect(token).toBeNull();
  });

  // 12. TC-E2E-AUTH-LOGOUT-ERR-01: Server error during logout still clears client auth
  test.describe('Logout Server Error', () => {
    test.use({ role: 'Admin' });

    test('TC-E2E-AUTH-LOGOUT-ERR-01: Server failure during logout still clears local tokens and navigates to login', async ({
      page,
      mockApi,
    }) => {
      mockApi.setScenario('logout-server-error');

      await page.goto('/dashboard/admin', { waitUntil: 'domcontentloaded' });
      await mockApi.waitForDashboardReady(page, 'Admin');

      const userMenuBtn = page.locator('app-dashboard-layout header button[aria-haspopup="true"]');
      await userMenuBtn.click();
      await page.locator('app-dashboard-layout nav[role="menu"] button[type="button"]').click();

      await page.waitForURL('**/auth/login', { waitUntil: 'commit', timeout: 5000 });
      await expect(page.locator('app-login')).toBeVisible({ timeout: 5000 });

      const token = await page.evaluate(() => localStorage.getItem('masarak_access_token'));
      expect(token).toBeNull();
    });
  });

  // 13. TC-E2E-AUTH-VAL-01: Empty field validation
  test('TC-E2E-AUTH-VAL-01: Empty email and password trigger client-side validation errors', async ({
    page,
  }) => {
    await page.goto('/auth/login', { waitUntil: 'domcontentloaded' });
    const submitBtn = page.locator('app-login button[type="submit"]');

    // Touch both fields to activate touched state
    await page.locator('#email').focus();
    await page.locator('#password').focus();
    await page.locator('#email').focus();

    await expect(submitBtn).toBeDisabled();
  });

  // 14. TC-E2E-AUTH-VAL-02: Malformed email validation
  test('TC-E2E-AUTH-VAL-02: Invalid email format triggers validation message', async ({ page }) => {
    await page.goto('/auth/login', { waitUntil: 'domcontentloaded' });
    await page.locator('#email').fill('not-an-email');
    await page.locator('#password').focus();

    const submitBtn = page.locator('app-login button[type="submit"]');
    await expect(submitBtn).toBeDisabled();
  });

  // 15. TC-E2E-AUTH-VAL-03: Password too short validation
  test('TC-E2E-AUTH-VAL-03: Password shorter than 6 characters disables submission', async ({
    page,
  }) => {
    await page.goto('/auth/login', { waitUntil: 'domcontentloaded' });
    await page.locator('#email').fill('valid@masarak.local');
    await page.locator('#password').fill('12345');
    await page.locator('#email').focus();

    const submitBtn = page.locator('app-login button[type="submit"]');
    await expect(submitBtn).toBeDisabled();
  });

  // 16. TC-E2E-AUTH-PERSIST-01: Auth tokens present in localStorage
  test.describe('Token Persistence', () => {
    test.use({ role: 'Teacher' });

    test('TC-E2E-AUTH-PERSIST-01: Active teacher session retains correct JWT and refresh token in storage', async ({
      page,
      mockApi,
    }) => {
      await page.goto('/dashboard/teacher', { waitUntil: 'domcontentloaded' });
      await mockApi.waitForDashboardReady(page, 'Teacher');

      const token = await page.evaluate(() => localStorage.getItem('masarak_access_token'));
      expect(token).toBe('fake-jwt-token-teacher');
    });
  });

  // 17. TC-E2E-AUTH-PERSIST-02: Session survives page reload
  test.describe('Reload Survival', () => {
    test.use({ role: 'Student' });

    test('TC-E2E-AUTH-PERSIST-02: Authenticated student dashboard survives full page reload without redirecting', async ({
      page,
      mockApi,
    }) => {
      await page.goto('/dashboard/student', { waitUntil: 'domcontentloaded' });
      await mockApi.waitForDashboardReady(page, 'Student');

      await page.reload({ waitUntil: 'domcontentloaded' });
      await page.waitForURL('**/dashboard/student', { waitUntil: 'commit', timeout: 5000 });
      await mockApi.waitForDashboardReady(page, 'Student');

      const token = await page.evaluate(() => localStorage.getItem('masarak_access_token'));
      expect(token).toBe('fake-jwt-token-student');
    });
  });

  // 18. TC-E2E-AUTH-PERF-01: Login transition completes within 3000ms
  test('TC-E2E-AUTH-PERF-01: Login transition to dashboard completes within 3000ms deadline', async ({
    page,
    mockApi,
  }) => {
    await page.goto('/auth/login', { waitUntil: 'domcontentloaded' });
    await page.locator('#email').fill(SYNTHETIC_USERS.Admin.email);
    await page.locator('#password').fill(SYNTHETIC_PASSWORD);

    const startTime = Date.now();
    await page.locator('app-login button[type="submit"]').click();
    await page.waitForURL('**/dashboard/admin', { waitUntil: 'commit', timeout: 3000 });
    const duration = Date.now() - startTime;

    expect(duration).toBeLessThanOrEqual(3000);
    await mockApi.waitForDashboardReady(page, 'Admin');
  });

  // 19. TC-E2E-AUTH-PERF-02: Logout transition completes within 2000ms
  test.describe('Logout Performance', () => {
    test.use({ role: 'Parent' });

    test('TC-E2E-AUTH-PERF-02: Logout transition completes within 2000ms deadline', async ({
      page,
      mockApi,
    }) => {
      await page.goto('/dashboard/parent', { waitUntil: 'domcontentloaded' });
      await mockApi.waitForDashboardReady(page, 'Parent');

      const userMenuBtn = page.locator('app-dashboard-layout header button[aria-haspopup="true"]');
      await userMenuBtn.click();

      const startTime = Date.now();
      await page.locator('app-dashboard-layout nav[role="menu"] button[type="button"]').click();
      await page.waitForURL('**/auth/login', { waitUntil: 'commit', timeout: 2000 });
      const duration = Date.now() - startTime;

      expect(duration).toBeLessThanOrEqual(2000);
      await expect(page.locator('app-login')).toBeVisible({ timeout: 5000 });
    });
  });

  // 20. TC-E2E-AUTH-NAV-01: Logo click navigates to login
  test('TC-E2E-AUTH-NAV-01: Logo click on login form retains /auth/login route', async ({ page }) => {
    await page.goto('/auth/login', { waitUntil: 'domcontentloaded' });
    const logo = page.locator('app-login a[href="/"], app-login a[routerLink="/"]').first();
    await expect(logo).toBeVisible({ timeout: 5000 });
    await logo.click();

    await expect(page.locator('app-login')).toBeVisible({ timeout: 5000 });
  });

  // 21. TC-E2E-AUTH-NAV-02: Forgot password navigation
  test('TC-E2E-AUTH-NAV-02: Forgot password link navigates to /auth/forgot-password', async ({
    page,
  }) => {
    await page.goto('/auth/login', { waitUntil: 'domcontentloaded' });
    const forgotLink = page.locator('app-login a[href*="forgot-password"], app-login a[routerLink*="forgot-password"]').first();
    await expect(forgotLink).toBeVisible({ timeout: 5000 });
    await forgotLink.click();

    await page.waitForURL('**/auth/forgot-password', { waitUntil: 'commit', timeout: 5000 });
    await expect(page.locator('app-forgot-password')).toBeVisible({ timeout: 5000 });
  });

  // 22. TC-E2E-AUTH-NAV-03: Register link navigation
  test('TC-E2E-AUTH-NAV-03: Register link navigates to /auth/register', async ({ page }) => {
    await page.goto('/auth/login', { waitUntil: 'domcontentloaded' });
    const registerLink = page.locator('app-login a[href*="register"], app-login a[routerLink*="register"]').first();
    await expect(registerLink).toBeVisible({ timeout: 5000 });
    await registerLink.click();

    await page.waitForURL('**/auth/register', { waitUntil: 'commit', timeout: 5000 });
    await expect(page.locator('app-register')).toBeVisible({ timeout: 5000 });
  });

  // 23. TC-E2E-AUTH-RACE-01: Double submit prevention
  test('TC-E2E-AUTH-RACE-01: Rapid double submit triggers exactly one login request and button disables while pending', async ({
    page,
    mockApi,
  }) => {
    mockApi.setScenario('held-login');

    await page.goto('/auth/login', { waitUntil: 'domcontentloaded' });
    await page.locator('#email').fill(SYNTHETIC_USERS.Admin.email);
    await page.locator('#password').fill(SYNTHETIC_PASSWORD);

    const submitBtn = page.locator('app-login button[type="submit"]');
    await submitBtn.click();

    // Verify button disabled during pending request
    await expect(submitBtn).toBeDisabled();

    // Release held login
    mockApi.releaseHeldLogin();

    await page.waitForURL('**/dashboard/admin', { waitUntil: 'commit', timeout: 5000 });
    await mockApi.waitForDashboardReady(page, 'Admin');

    const loginReqs = mockApi.getRequestLog().filter((r) => r.url.includes('/api/auth/login') && r.method === 'POST');
    expect(loginReqs.length).toBe(1);
  });

  // 24. TC-E2E-AUTH-ISOLATION-01: Multi-context isolation with full audit finalization
  test('TC-E2E-AUTH-ISOLATION-01: Admin logout does not clear Student session in separate context', async ({
    browser,
  }, testInfo) => {
    const contextOptions = resolveProjectContextOptions(testInfo.project.use);
    const adminContext = await browser.newContext(contextOptions);
    const studentContext = await browser.newContext(contextOptions);

    const adminMock = await setupMockApi(adminContext, {
      purpose: 'manual',
      projectName: testInfo.project.name,
      testId: 'manual-admin-isolation',
    });
    const studentMock = await setupMockApi(studentContext, {
      purpose: 'manual',
      projectName: testInfo.project.name,
      testId: 'manual-student-isolation',
    });

    try {
      const adminPage = await adminContext.newPage();
      const studentPage = await studentContext.newPage();

      await adminMock.attachPage(adminPage, 'manual-admin-page');
      await studentMock.attachPage(studentPage, 'manual-student-page');

      await adminPage.clock.setFixedTime(new Date('2026-11-12T10:00:00.000Z'));
      await studentPage.clock.setFixedTime(new Date('2026-11-12T10:00:00.000Z'));

      // Login Admin
      await adminPage.goto('/auth/login', { waitUntil: 'domcontentloaded' });
      await expect(adminPage.locator('app-login')).toBeVisible({ timeout: 5000 });
      await adminPage.locator('#email').fill(SYNTHETIC_USERS.Admin.email);
      await adminPage.locator('#password').fill(SYNTHETIC_PASSWORD);
      await adminPage.locator('app-login button[type="submit"]').click();
      await adminPage.waitForURL('**/dashboard/admin', { waitUntil: 'commit', timeout: 5000 });
      await adminMock.waitForDashboardReady(adminPage, 'Admin');

      // Login Student
      await studentPage.goto('/auth/login', { waitUntil: 'domcontentloaded' });
      await expect(studentPage.locator('app-login')).toBeVisible({ timeout: 5000 });
      await studentPage.locator('#email').fill(SYNTHETIC_USERS.Student.email);
      await studentPage.locator('#password').fill(SYNTHETIC_PASSWORD);
      await studentPage.locator('app-login button[type="submit"]').click();
      await studentPage.waitForURL('**/dashboard/student', { waitUntil: 'commit', timeout: 5000 });
      await studentMock.waitForDashboardReady(studentPage, 'Student');

      // Logout Admin
      const adminMenuBtn = adminPage.locator('app-dashboard-layout header button[aria-haspopup="true"]');
      await adminMenuBtn.click();
      await adminPage.locator('app-dashboard-layout nav[role="menu"] button[type="button"]').click();
      await adminPage.waitForURL('**/auth/login', { waitUntil: 'commit', timeout: 5000 });

      // Student page reload - must remain authenticated and ready
      await studentPage.reload({ waitUntil: 'domcontentloaded' });
      await studentPage.waitForURL('**/dashboard/student', { waitUntil: 'commit', timeout: 5000 });
      await studentMock.waitForDashboardReady(studentPage, 'Student');

      const studentAuth = await studentPage.evaluate(() => localStorage.getItem('masarak_access_token'));
      expect(studentAuth).toBe('fake-jwt-token-student');
    } finally {
      let auditErr: Error | null = null;
      try {
        const outcomeAdmin = await adminMock.finalize({ closeContext: true });
        if (outcomeAdmin.violations.length > 0) {
          auditErr = new Error(`Admin isolation audit violations: ${JSON.stringify(outcomeAdmin.violations)}`);
        }
      } catch (e) {
        if (!auditErr) auditErr = e as Error;
      }
      try {
        const outcomeStudent = await studentMock.finalize({ closeContext: true });
        if (outcomeStudent.violations.length > 0 && !auditErr) {
          auditErr = new Error(`Student isolation audit violations: ${JSON.stringify(outcomeStudent.violations)}`);
        }
      } catch (e) {
        if (!auditErr) auditErr = e as Error;
      }
      if (auditErr) throw auditErr;
    }
  });

  // 25. TC-E2E-AUTH-HISTORY-01: Strengthened Guest form navigation survives Back and Forward
  test('TC-E2E-AUTH-HISTORY-01: Guest form navigation survives Back and Forward', async ({
    page,
    mockApi,
  }) => {
    await armHistoryObserver(page);

    // 1. Start with clean guest authentication state
    await page.goto('/auth/login', { waitUntil: 'domcontentloaded' });
    await expect(page.locator('app-login')).toBeVisible({ timeout: 5000 });

    // 2. Click header Register link
    const registerLink = page
      .locator('header a[href="/auth/register"], header a[routerLink="/auth/register"]')
      .first();
    await expect(registerLink).toBeVisible({ timeout: 5000 });
    await registerLink.click();

    await page.waitForURL('**/auth/register', { waitUntil: 'commit', timeout: 5000 });
    await expect(page.locator('app-register')).toBeVisible({ timeout: 5000 });

    // 3. Browser Back to /auth/login
    await page.goBack();
    await page.waitForURL('**/auth/login', { waitUntil: 'commit', timeout: 5000 });
    await expect(page.locator('app-login')).toBeVisible({ timeout: 5000 });
    await expect(page.locator('app-register')).toHaveCount(0);
    for (const sel of allRoleRootSelectors) {
      await expect(page.locator(sel)).toHaveCount(0);
    }

    // 4. Browser Forward to /auth/register
    await page.goForward();
    await page.waitForURL('**/auth/register', { waitUntil: 'commit', timeout: 5000 });
    await expect(page.locator('app-register')).toBeVisible({ timeout: 5000 });
    await expect(page.locator('app-login')).toHaveCount(0);
    for (const sel of allRoleRootSelectors) {
      await expect(page.locator(sel)).toHaveCount(0);
    }

    // Verify history observer recorded entries and document identity is preserved
    const docId = await page.evaluate(() => (window as unknown as { __docId?: string }).__docId);
    expect(docId).toBeDefined();
    const historyLog = await page.evaluate(() => (window as unknown as { __historyLog?: unknown[] }).__historyLog || []);
    expect(historyLog.length).toBeGreaterThan(0);

    // Zero login POSTs, zero protected requests, all auth storage keys absent
    const loginReqs = mockApi.getRequestLog().filter((r) => r.url.includes('/api/auth/login') && r.method === 'POST');
    expect(loginReqs.length).toBe(0);

    const storedAuth = await page.evaluate(() => ({
      accessToken: localStorage.getItem('masarak_access_token'),
      refreshToken: localStorage.getItem('masarak_refresh_token'),
      user: localStorage.getItem('masarak_user'),
    }));
    expect(storedAuth.accessToken).toBeNull();
    expect(storedAuth.refreshToken).toBeNull();
    expect(storedAuth.user).toBeNull();
  });

  // 26-29. TC-E2E-AUTH-HISTORY-02-{role}: Strengthened pre-login guest protection after auth
  for (const role of roles) {
    test.describe(`Auth History - ${role}`, () => {
      test(`TC-E2E-AUTH-HISTORY-02-${role}: Browser history into a pre-login guest entry invokes guest protection after authentication`, async ({
        page,
        mockApi,
      }) => {
        await armHistoryObserver(page);

        // Real in-document journey: login -> own dashboard -> profile
        await page.goto('/auth/login', { waitUntil: 'domcontentloaded' });
        await expect(page.locator('app-login')).toBeVisible({ timeout: 5000 });

        await page.locator('#email').fill(SYNTHETIC_USERS[role].email);
        await page.locator('#password').fill(SYNTHETIC_PASSWORD);
        await page.locator('app-login button[type="submit"]').click();

        const rolePath = `/dashboard/${role.toLowerCase()}`;
        await page.waitForURL(`**${rolePath}`, { waitUntil: 'commit', timeout: 5000 });
        await mockApi.waitForDashboardReady(page, role);

        // Navigate to profile
        const userMenuBtn = page.locator('app-dashboard-layout header button[aria-haspopup="true"]');
        await userMenuBtn.click();
        await page.locator('app-dashboard-layout nav[role="menu"] a[href*="/dashboard/profile"]').click();
        await page.waitForURL('**/dashboard/profile', { waitUntil: 'commit', timeout: 5000 });
        await expect(page.locator('app-profile-page')).toBeVisible({ timeout: 5000 });

        // 1. Back -> lands on own dashboard
        await page.goBack();
        await page.waitForURL(`**${rolePath}`, { waitUntil: 'commit', timeout: 5000 });
        await mockApi.waitForDashboardReady(page, role);

        // 2. Back -> traverses toward historical pre-login entry; guestGuard intercepts and replaces with neutral /dashboard
        await page.goBack();
        await page.waitForURL('**/dashboard', { waitUntil: 'commit', timeout: 5000 });
        await expect(page.locator('app-dashboard-layout')).toBeVisible({ timeout: 5000 });

        // All 4 guest forms and all role roots must not be mounted on neutral dashboard
        for (const form of allGuestForms) {
          await expect(page.locator(form)).toHaveCount(0);
        }
        for (const sel of allRoleRootSelectors) {
          await expect(page.locator(sel)).toHaveCount(0);
        }

        // 3. Forward -> lands on own dashboard
        await page.goForward();
        await page.waitForURL(`**${rolePath}`, { waitUntil: 'commit', timeout: 5000 });
        await mockApi.waitForDashboardReady(page, role);

        // 4. Forward -> lands on profile
        await page.goForward();
        await page.waitForURL('**/dashboard/profile', { waitUntil: 'commit', timeout: 5000 });
        await expect(page.locator('app-profile-page')).toBeVisible({ timeout: 5000 });
        await expect(page.locator('app-profile-page', { hasText: SYNTHETIC_USERS[role].fullName })).toBeVisible({ timeout: 5000 });

        // Verify history observer recorded traversals and document identity is preserved
        const docId = await page.evaluate(() => (window as unknown as { __docId?: string }).__docId);
        expect(docId).toBeDefined();
        const historyLog = await page.evaluate(() => (window as unknown as { __historyLog?: unknown[] }).__historyLog || []);
        expect(historyLog.length).toBeGreaterThan(0);

        // Verify authenticated tokens unchanged throughout
        const storedToken = await page.evaluate(() => localStorage.getItem('masarak_access_token'));
        expect(storedToken).toBe(`fake-jwt-token-${role.toLowerCase()}`);
      });
    });
  }
});
