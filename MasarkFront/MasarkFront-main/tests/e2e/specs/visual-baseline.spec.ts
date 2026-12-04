import { test, expect } from '../fixtures/auth.fixture';
import { Page } from '@playwright/test';

test.describe('Visual Baselines Foundation', () => {
  // Deterministic visual stabilization helper without mutation or retry loops
  async function prepareVisualSnapshot(page: Page, containerSelector: string): Promise<void> {
    const container = page.locator(containerSelector).first();
    await expect(container).toBeVisible({ timeout: 5000 });
    await expect(container).toHaveAttribute('dir', 'rtl', { timeout: 5000 });

    const computedDir = await container.evaluate((el: HTMLElement) =>
      window.getComputedStyle(el).direction,
    );
    expect(computedDir).toBe('rtl');

    // Bounded font readiness wait under 5000ms deadline
    await page.evaluate(async () => {
      await Promise.race([
        document.fonts.ready,
        new Promise((_, reject) =>
          setTimeout(() => reject(new Error('Font readiness deadline exceeded')), 5000),
        ),
      ]);
    });

    // Verify all rendered images are loaded with natural dimensions
    await expect.poll(
      () =>
        page.evaluate(() => {
          const images = Array.from(document.images);
          return images.every((img) => img.complete && img.naturalWidth > 0);
        }),
      { timeout: 5000 },
    ).toBe(true);

    // Close any open menus, blur focus, clear selection, neutral pointer, scroll top
    await page.mouse.move(0, 0);
    await page.evaluate(() => {
      window.getSelection()?.removeAllRanges();
      (document.activeElement as HTMLElement)?.blur?.();
      window.scrollTo(0, 0);
      void document.body.offsetHeight;
    });

    // Bounded wait for active finite animations without broad error swallowing
    await page.evaluate(async () => {
      const getFiniteAnimations = () =>
        document.getAnimations().filter((a) => {
          const iter = a.effect?.getTiming?.()?.iterations;
          return iter !== Infinity;
        });

      let finiteAnimations = getFiniteAnimations();
      if (finiteAnimations.length > 0) {
        await Promise.race([
          Promise.all(
            finiteAnimations.map((a) =>
              a.finished.catch((err: unknown) => {
                // Ignore recognized animation cancellation, rethrow unexpected failures
                if (err && typeof err === 'object' && 'name' in err && (err as { name: string }).name === 'AbortError') {
                  return null;
                }
                throw err;
              }),
            ),
          ),
          new Promise((_, reject) =>
            setTimeout(() => reject(new Error('Animation wait deadline exceeded')), 5000),
          ),
        ]);
      }
    });

    // Measured geometry stability across two successive double-RAF samples
    await page.evaluate(async (selector) => {
      const getGeometry = () => {
        const el = document.querySelector(selector);
        if (!el) return null;
        const rect = el.getBoundingClientRect();
        return {
          top: rect.top,
          left: rect.left,
          width: rect.width,
          height: rect.height,
        };
      };

      const sample1 = await new Promise((resolve) =>
        requestAnimationFrame(() => requestAnimationFrame(() => resolve(getGeometry()))),
      );
      const sample2 = await new Promise((resolve) =>
        requestAnimationFrame(() => requestAnimationFrame(() => resolve(getGeometry()))),
      );

      if (!sample1 || !sample2) {
        throw new Error(`Target container not found for geometry check: ${selector}`);
      }
      const s1 = sample1 as Record<string, number>;
      const s2 = sample2 as Record<string, number>;
      if (
        s1.top !== s2.top ||
        s1.left !== s2.left ||
        s1.width !== s2.width ||
        s1.height !== s2.height
      ) {
        throw new Error(`Geometry unstable between consecutive frames: ${JSON.stringify({ s1, s2 })}`);
      }
    }, containerSelector);

    // Final recheck on fonts and images
    const finalCheck = await page.evaluate(() => {
      const fontsReady = document.fonts.status === 'loaded';
      const imagesReady = Array.from(document.images).every((i) => i.complete && i.naturalWidth > 0);
      return fontsReady && imagesReady;
    });
    expect(finalCheck).toBe(true);
  }

  // 1. Login Viewport Baseline
  test('Visual Baseline: Login Page', async ({ page }) => {
    await page.goto('/auth/login', { waitUntil: 'load' });
    await page.waitForLoadState('networkidle');
    await expect(page.locator('app-login')).toBeVisible({ timeout: 5000 });
    await expect(page.locator('#email')).toBeVisible({ timeout: 5000 });
    await expect(page.locator('#password')).toBeVisible({ timeout: 5000 });
    await expect(page.locator('button[type="submit"]')).toBeVisible({ timeout: 5000 });

    await prepareVisualSnapshot(page, 'app-login main[dir="rtl"]');

    await expect(page).toHaveScreenshot('login.png', {
      fullPage: false,
      animations: 'disabled',
      caret: 'hide',
      scale: 'css',
      threshold: 0,
      maxDiffPixels: 0,
      timeout: 5000,
    });
  });

  // 2. Admin Dashboard Viewport Baseline
  test.describe('Visual Baseline - Admin', () => {
    test.use({ role: 'Admin' });

    test('Visual Baseline: Admin Dashboard', async ({ page, mockApi }) => {
      await page.goto('/dashboard/admin', { waitUntil: 'domcontentloaded' });
      await mockApi.waitForDashboardReady(page, 'Admin');
      await prepareVisualSnapshot(page, 'app-dashboard-layout > div[dir="rtl"]');

      await expect(page).toHaveScreenshot('admin.png', {
        fullPage: false,
        animations: 'disabled',
        caret: 'hide',
        scale: 'css',
        threshold: 0,
        maxDiffPixels: 0,
        timeout: 5000,
      });
    });
  });

  // 3. Teacher Dashboard Viewport Baseline
  test.describe('Visual Baseline - Teacher', () => {
    test.use({ role: 'Teacher' });

    test('Visual Baseline: Teacher Dashboard', async ({ page, mockApi }) => {
      await page.goto('/dashboard/teacher', { waitUntil: 'domcontentloaded' });
      await mockApi.waitForDashboardReady(page, 'Teacher');
      await prepareVisualSnapshot(page, 'app-dashboard-layout > div[dir="rtl"]');

      await expect(page).toHaveScreenshot('teacher.png', {
        fullPage: false,
        animations: 'disabled',
        caret: 'hide',
        scale: 'css',
        threshold: 0,
        maxDiffPixels: 0,
        timeout: 5000,
      });
    });
  });

  // 4. Student Dashboard Viewport Baseline
  test.describe('Visual Baseline - Student', () => {
    test.use({ role: 'Student' });

    test('Visual Baseline: Student Dashboard', async ({ page, mockApi }) => {
      await page.goto('/dashboard/student', { waitUntil: 'domcontentloaded' });
      await mockApi.waitForDashboardReady(page, 'Student');
      await prepareVisualSnapshot(page, 'app-dashboard-layout > div[dir="rtl"]');

      await expect(page).toHaveScreenshot('student.png', {
        fullPage: false,
        animations: 'disabled',
        caret: 'hide',
        scale: 'css',
        threshold: 0,
        maxDiffPixels: 0,
        timeout: 5000,
      });
    });
  });

  // 5. Parent Dashboard Viewport Baseline
  test.describe('Visual Baseline - Parent', () => {
    test.use({ role: 'Parent' });

    test('Visual Baseline: Parent Dashboard', async ({ page, mockApi }) => {
      await page.goto('/dashboard/parent', { waitUntil: 'domcontentloaded' });
      await mockApi.waitForDashboardReady(page, 'Parent');
      await prepareVisualSnapshot(page, 'app-dashboard-layout > div[dir="rtl"]');

      await expect(page).toHaveScreenshot('parent.png', {
        fullPage: false,
        animations: 'disabled',
        caret: 'hide',
        scale: 'css',
        threshold: 0,
        maxDiffPixels: 0,
        timeout: 5000,
      });
    });
  });
});
