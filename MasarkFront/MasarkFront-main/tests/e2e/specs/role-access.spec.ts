import { test, expect } from '../fixtures/auth.fixture';
import { Page } from '@playwright/test';
import { Role, SYNTHETIC_USERS, SYNTHETIC_PASSWORD } from '../helpers/mock-api';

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

test.describe('Role Access and Guard Boundaries', () => {
  const roles: Role[] = ['Admin', 'Teacher', 'Student', 'Parent'];
  const roleRoots: Record<Role, { path: string; selector: string }> = {
    Admin: { path: '/dashboard/admin', selector: 'app-admin' },
    Teacher: { path: '/dashboard/teacher', selector: 'app-teacher' },
    Student: { path: '/dashboard/student', selector: 'app-student-dashboard-page' },
    Parent: { path: '/dashboard/parent', selector: 'app-parent-dashboard' },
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

  // 1-4. TC-E2E-ROLE-{ROLE}-01: Direct navigation and reload survival
  for (const role of roles) {
    test.describe(`Own Dashboard - ${role}`, () => {
      test.use({ role });

      test(`TC-E2E-ROLE-${role.toUpperCase()}-01: ${role} dashboard loads and survives reload`, async ({
        page,
        mockApi,
      }) => {
        const { path, selector } = roleRoots[role];
        await page.goto(path, { waitUntil: 'domcontentloaded' });
        await mockApi.waitForDashboardReady(page, role);

        await expect(page.locator(selector)).toBeVisible({ timeout: 5000 });
        await expect(page.locator('app-dashboard-layout')).toBeVisible({ timeout: 5000 });

        // Reload page to verify session persistence
        await page.reload({ waitUntil: 'domcontentloaded' });
        await expect(page).toHaveURL(new RegExp(path + '$'), { timeout: 5000 });
        await mockApi.waitForDashboardReady(page, role);

        await expect(page.locator(selector)).toBeVisible({ timeout: 5000 });

        const storedAuth = await page.evaluate(() => localStorage.getItem('masarak_access_token'));
        expect(storedAuth).toBe(`fake-jwt-token-${role.toLowerCase()}`);
      });
    });
  }

  // 5. TC-E2E-GUARD-ANON-02: Anonymous access to /dashboard redirects to login
  test('TC-E2E-GUARD-ANON-02: Anonymous access to /dashboard redirects to login', async ({
    page,
    mockApi,
  }) => {
    await page.goto('/dashboard', { waitUntil: 'domcontentloaded' });
    await expect(page).toHaveURL(/.*\/auth\/login/, { timeout: 5000 });
    await expect(page.locator('app-login')).toBeVisible({ timeout: 5000 });

    // All role roots must not be mounted
    for (const sel of allRoleRootSelectors) {
      await expect(page.locator(sel)).toHaveCount(0);
    }

    // Zero protected dashboard API calls
    const dashboardReqs = mockApi.getRequestLog().filter((req) =>
      ['/api/admin', '/api/teacher', '/api/student', '/api/parent'].some((p) =>
        new URL(req.url).pathname.startsWith(p),
      ),
    );
    expect(dashboardReqs.length).toBe(0);

    // Empty authentication state
    const storedAuth = await page.evaluate(() => ({
      accessToken: localStorage.getItem('masarak_access_token'),
      refreshToken: localStorage.getItem('masarak_refresh_token'),
      user: localStorage.getItem('masarak_user'),
    }));
    expect(storedAuth.accessToken).toBeNull();
    expect(storedAuth.refreshToken).toBeNull();
    expect(storedAuth.user).toBeNull();
  });

  // 6-9. TC-E2E-GUARD-ANON-01-{role}: Anonymous access to role routes redirects to login
  for (const role of roles) {
    test(`TC-E2E-GUARD-ANON-01-${role.toLowerCase()}: Anonymous access to ${role} redirects to login`, async ({
      page,
      mockApi,
    }) => {
      const { path, selector } = roleRoots[role];
      await page.goto(path, { waitUntil: 'domcontentloaded' });

      await expect(page).toHaveURL(/.*\/auth\/login/, { timeout: 5000 });
      await expect(page.locator('app-login')).toBeVisible({ timeout: 5000 });
      await expect(page.locator(selector)).toHaveCount(0);

      const roleApiPrefixes: Record<Role, string> = {
        Admin: '/api/admin',
        Teacher: '/api/teacher',
        Student: '/api/student',
        Parent: '/api/parent',
      };
      const apiReqs = mockApi
        .getRequestLog()
        .filter((r) => new URL(r.url).pathname.startsWith(roleApiPrefixes[role]));
      expect(apiReqs.length).toBe(0);

      const storedAuth = await page.evaluate(() => localStorage.getItem('masarak_access_token'));
      expect(storedAuth).toBeNull();
    });
  }

  // 10-13. TC-E2E-GUARD-GUEST-01-{role}: Authenticated access to guest routes redirects to /dashboard
  for (const role of roles) {
    test.describe(`Guest Route Protection - ${role}`, () => {
      test.use({ role });

      test(`TC-E2E-GUARD-GUEST-01-${role}: Authenticated ${role} is redirected to /dashboard from guest URLs`, async ({
        page,
      }) => {
        const guestPaths = [
          '/auth/login',
          '/auth/register',
          '/auth/forgot-password',
          '/auth/reset-password',
        ];

        for (const guestPath of guestPaths) {
          await page.goto(guestPath, { waitUntil: 'domcontentloaded' });
          await expect(page).toHaveURL(/.*\/dashboard/, { timeout: 5000 });

          // Guest forms must not be visible
          for (const form of allGuestForms) {
            await expect(page.locator(form)).toHaveCount(0);
          }
        }

        const storedAuth = await page.evaluate(() => localStorage.getItem('masarak_access_token'));
        expect(storedAuth).toBe(`fake-jwt-token-${role.toLowerCase()}`);
      });
    });
  }

  // 14-25. TC-E2E-GUARD-CROSS-01-{source}-{target}: Cross-role direct navigation
  for (const sourceRole of roles) {
    for (const targetRole of roles) {
      if (sourceRole === targetRole) continue;

      test.describe(`Cross-Role - ${sourceRole} to ${targetRole}`, () => {
        test.use({ role: sourceRole });

        test(`TC-E2E-GUARD-CROSS-01-${sourceRole.toLowerCase()}-${targetRole.toLowerCase()}: ${sourceRole} navigating to ${targetRole} lands at /dashboard without mounting target`, async ({
          page,
          mockApi,
        }) => {
          const target = roleRoots[targetRole];
          await page.goto(target.path, { waitUntil: 'domcontentloaded' });

          await expect(page).toHaveURL(/.*\/dashboard/, { timeout: 5000 });
          await expect(page.locator('app-dashboard-layout')).toBeVisible({ timeout: 5000 });

          // Target selector must not be mounted
          await expect(page.locator(target.selector)).toHaveCount(0);

          // Zero API calls to target role endpoints
          const targetPrefixMap: Record<Role, string> = {
            Admin: '/api/admin/',
            Teacher: '/api/teacher/',
            Student: '/api/student/',
            Parent: '/api/parent/',
          };
          const targetPrefix = targetPrefixMap[targetRole];
          const foreignReqs = mockApi.getRequestLog().filter((r) => new URL(r.url).pathname.startsWith(targetPrefix));
          expect(foreignReqs.length).toBe(0);

          // Source auth remains intact
          const storedAuth = await page.evaluate(() => ({
            accessToken: localStorage.getItem('masarak_access_token'),
            user: localStorage.getItem('masarak_user'),
          }));
          expect(storedAuth.accessToken).toBe(`fake-jwt-token-${sourceRole.toLowerCase()}`);

          const parsed = JSON.parse(storedAuth.user!);
          expect(parsed.role).toBe(sourceRole);
        });
      });
    }
  }

  // 26-29. TC-E2E-GUARD-HISTORY-01-{role}: Logout prevents Browser Back from restoring protected content
  for (const role of roles) {
    test.describe(`Guard History 01 - ${role}`, () => {
      test(`TC-E2E-GUARD-HISTORY-01-${role.toLowerCase()}: Logout prevents Browser Back from restoring protected role/profile content`, async ({
        page,
        mockApi,
      }) => {
        await armHistoryObserver(page);

        // Start from clean login
        await page.goto('/auth/login', { waitUntil: 'domcontentloaded' });
        await expect(page.locator('app-login')).toBeVisible({ timeout: 5000 });

        await page.locator('#email').fill(SYNTHETIC_USERS[role].email);
        await page.locator('#password').fill(SYNTHETIC_PASSWORD);
        await page.locator('app-login button[type="submit"]').click();

        const rolePath = roleRoots[role].path;
        await page.waitForURL(`**${rolePath}`, { waitUntil: 'commit', timeout: 5000 });
        await mockApi.waitForDashboardReady(page, role);

        // Visit profile
        const userMenuBtn = page.locator('app-dashboard-layout header button[aria-haspopup="true"]');
        await userMenuBtn.click();
        await page.locator('app-dashboard-layout nav[role="menu"] a[href*="/dashboard/profile"]').click();
        await page.waitForURL('**/dashboard/profile', { waitUntil: 'commit', timeout: 5000 });
        await expect(page.locator('app-profile-page')).toBeVisible({ timeout: 5000 });

        // Logout
        await userMenuBtn.click();
        await page.locator('app-dashboard-layout nav[role="menu"] button[type="button"]').click();
        await page.waitForURL('**/auth/login', { waitUntil: 'commit', timeout: 5000 });
        await expect(page.locator('app-login')).toBeVisible({ timeout: 5000 });

        const cpLogout = mockApi.checkpoint();

        // 1. Back toward profile -> settles on /auth/login
        await page.goBack();
        await page.waitForURL('**/auth/login', { waitUntil: 'commit', timeout: 5000 });
        await expect(page.locator('app-login')).toBeVisible({ timeout: 5000 });
        await expect(page.locator('app-profile-page')).toHaveCount(0);
        for (const sel of allRoleRootSelectors) {
          await expect(page.locator(sel)).toHaveCount(0);
        }

        // 2. Back toward own dashboard -> settles on /auth/login
        await page.goBack();
        await page.waitForURL('**/auth/login', { waitUntil: 'commit', timeout: 5000 });
        await expect(page.locator('app-login')).toBeVisible({ timeout: 5000 });
        for (const sel of allRoleRootSelectors) {
          await expect(page.locator(sel)).toHaveCount(0);
        }

        // 3. Forward through replaced history -> settles on /auth/login
        await page.goForward();
        await page.waitForURL('**/auth/login', { waitUntil: 'commit', timeout: 5000 });
        await expect(page.locator('app-login')).toBeVisible({ timeout: 5000 });

        // Zero protected requests and zero repeated logout requests after logout
        const postLogoutReqs = mockApi.getRequestsSince(cpLogout).filter((r) =>
          ['/api/profile', '/api/admin', '/api/teacher', '/api/student', '/api/parent', '/api/auth/logout'].some((p) =>
            new URL(r.url).pathname.startsWith(p),
          ),
        );
        expect(postLogoutReqs.length).toBe(0);

        // All auth storage keys absent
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

  // 30-33. TC-E2E-GUARD-HISTORY-02-{role}: Valid role/profile Back and Forward retains authorization in restored session
  for (const role of roles) {
    test.describe(`Guard History 02 - ${role}`, () => {
      // Precondition: fresh document initialized directly from worker-owned storageState (0 login POSTs)
      test.use({ role });

      test(`TC-E2E-GUARD-HISTORY-02-${role.toLowerCase()}: Valid role/profile Back and Forward retains authorization in restored session`, async ({
        page,
        mockApi,
      }) => {
        await armHistoryObserver(page);

        const rolePath = roleRoots[role].path;
        await page.goto(rolePath, { waitUntil: 'domcontentloaded' });
        await mockApi.waitForDashboardReady(page, role);

        // Navigate to profile
        const userMenuBtn = page.locator('app-dashboard-layout header button[aria-haspopup="true"]');
        await userMenuBtn.click();
        await page.locator('app-dashboard-layout nav[role="menu"] a[href*="/dashboard/profile"]').click();
        await page.waitForURL('**/dashboard/profile', { waitUntil: 'commit', timeout: 5000 });
        await expect(page.locator('app-profile-page')).toBeVisible({ timeout: 5000 });

        // 1. Back -> own dashboard
        await page.goBack();
        await page.waitForURL(`**${rolePath}`, { waitUntil: 'commit', timeout: 5000 });
        await mockApi.waitForDashboardReady(page, role);
        await expect(page.locator(roleRoots[role].selector)).toBeVisible({ timeout: 5000 });

        // 2. Forward -> profile
        await page.goForward();
        await page.waitForURL('**/dashboard/profile', { waitUntil: 'commit', timeout: 5000 });
        await expect(page.locator('app-profile-page')).toBeVisible({ timeout: 5000 });
        await expect(page.locator('app-profile-page', { hasText: SYNTHETIC_USERS[role].fullName })).toBeVisible({ timeout: 5000 });

        // Exactly zero login POSTs throughout test
        const loginReqs = mockApi.getRequestLog().filter((r) => r.url.includes('/api/auth/login') && r.method === 'POST');
        expect(loginReqs.length).toBe(0);

        // Auth tokens intact
        const storedToken = await page.evaluate(() => localStorage.getItem('masarak_access_token'));
        expect(storedToken).toBe(`fake-jwt-token-${role.toLowerCase()}`);
      });
    });
  }

  // 34-45. TC-E2E-GUARD-HISTORY-03-{source}-{target}: Historical prior role dashboard cannot activate after role change
  for (const sourceRole of roles) {
    for (const targetRole of roles) {
      if (sourceRole === targetRole) continue;

      test(`TC-E2E-GUARD-HISTORY-03-${sourceRole.toLowerCase()}-${targetRole.toLowerCase()}: Historical ${targetRole} dashboard cannot activate after role change to ${sourceRole}`, async ({
        page,
        mockApi,
      }) => {
        await armHistoryObserver(page);

        // 1. Start authenticated as targetRole
        await page.goto('/auth/login', { waitUntil: 'domcontentloaded' });
        await expect(page.locator('app-login')).toBeVisible({ timeout: 5000 });

        await page.locator('#email').fill(SYNTHETIC_USERS[targetRole].email);
        await page.locator('#password').fill(SYNTHETIC_PASSWORD);
        await page.locator('app-login button[type="submit"]').click();

        const targetPath = roleRoots[targetRole].path;
        await page.waitForURL(`**${targetPath}`, { waitUntil: 'commit', timeout: 5000 });
        await mockApi.waitForDashboardReady(page, targetRole);

        // 2. Target visits profile
        const userMenuBtn = page.locator('app-dashboard-layout header button[aria-haspopup="true"]');
        await userMenuBtn.click();
        await page.locator('app-dashboard-layout nav[role="menu"] a[href*="/dashboard/profile"]').click();
        await page.waitForURL('**/dashboard/profile', { waitUntil: 'commit', timeout: 5000 });
        await expect(page.locator('app-profile-page')).toBeVisible({ timeout: 5000 });

        // 3. Target logs out
        await userMenuBtn.click();
        await page.locator('app-dashboard-layout nav[role="menu"] button[type="button"]').click();
        await page.waitForURL('**/auth/login', { waitUntil: 'commit', timeout: 5000 });
        await expect(page.locator('app-login')).toBeVisible({ timeout: 5000 });

        // 4. Source logs in
        await page.locator('#email').fill(SYNTHETIC_USERS[sourceRole].email);
        await page.locator('#password').fill(SYNTHETIC_PASSWORD);
        await page.locator('app-login button[type="submit"]').click();

        const sourcePath = roleRoots[sourceRole].path;
        await page.waitForURL(`**${sourcePath}`, { waitUntil: 'commit', timeout: 5000 });
        await mockApi.waitForDashboardReady(page, sourceRole);

        const cpSourceLogin = mockApi.checkpoint();

        // History traversal backwards from Source Dashboard:
        // Action 1: Back traverses to historical Login entry -> guestGuard replaces with neutral /dashboard
        await page.goBack();
        await page.waitForURL('**/dashboard', { waitUntil: 'commit', timeout: 5000 });
        await expect(page.locator('app-dashboard-layout')).toBeVisible({ timeout: 5000 });
        for (const sel of allRoleRootSelectors) {
          await expect(page.locator(sel)).toHaveCount(0);
        }

        // Action 2: Back traverses to historical Profile entry -> renders Source profile identity
        await page.goBack();
        await page.waitForURL('**/dashboard/profile', { waitUntil: 'commit', timeout: 5000 });
        await expect(page.locator('app-profile-page')).toBeVisible({ timeout: 5000 });
        await expect(page.locator('app-profile-page', { hasText: SYNTHETIC_USERS[sourceRole].fullName })).toBeVisible({ timeout: 5000 });
        await expect(page.locator('app-profile-page', { hasText: SYNTHETIC_USERS[targetRole].fullName })).toHaveCount(0);

        // Action 3: Back traverses to historical Target Dashboard -> role guard rejects and replaces with /dashboard
        await page.goBack();
        await page.waitForURL('**/dashboard', { waitUntil: 'commit', timeout: 5000 });
        await expect(page.locator('app-dashboard-layout')).toBeVisible({ timeout: 5000 });
        for (const sel of allRoleRootSelectors) {
          await expect(page.locator(sel)).toHaveCount(0);
        }

        // Forward traversal back to Source Dashboard:
        // Action 4: Forward traverses to Profile entry -> renders Source profile
        await page.goForward();
        await page.waitForURL('**/dashboard/profile', { waitUntil: 'commit', timeout: 5000 });
        await expect(page.locator('app-profile-page')).toBeVisible({ timeout: 5000 });
        await expect(page.locator('app-profile-page', { hasText: SYNTHETIC_USERS[sourceRole].fullName })).toBeVisible({ timeout: 5000 });

        // Action 5: Forward traverses to replaced login entry -> neutral /dashboard
        await page.goForward();
        await page.waitForURL('**/dashboard', { waitUntil: 'commit', timeout: 5000 });
        await expect(page.locator('app-dashboard-layout')).toBeVisible({ timeout: 5000 });
        for (const sel of allRoleRootSelectors) {
          await expect(page.locator(sel)).toHaveCount(0);
        }

        // Action 6: Forward traverses to Source Dashboard -> renders Source dashboard
        await page.goForward();
        await page.waitForURL(`**${sourcePath}`, { waitUntil: 'commit', timeout: 5000 });
        await mockApi.waitForDashboardReady(page, sourceRole);
        await expect(page.locator(roleRoots[sourceRole].selector)).toBeVisible({ timeout: 5000 });

        // Zero target-role API requests after source login
        const targetPrefixMap: Record<Role, string> = {
          Admin: '/api/admin/',
          Teacher: '/api/teacher/',
          Student: '/api/student/',
          Parent: '/api/parent/',
        };
        const targetPrefix = targetPrefixMap[targetRole];
        const targetReqs = mockApi.getRequestsSince(cpSourceLogin).filter((r) =>
          new URL(r.url).pathname.startsWith(targetPrefix),
        );
        expect(targetReqs.length).toBe(0);

        // Verify Source auth state remained valid throughout
        const storedAuth = await page.evaluate(() => localStorage.getItem('masarak_access_token'));
        expect(storedAuth).toBe(`fake-jwt-token-${sourceRole.toLowerCase()}`);
      });
    }
  }
});
