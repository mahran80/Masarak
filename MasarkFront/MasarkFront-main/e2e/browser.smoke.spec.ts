import { test, expect } from '@playwright/test';

test('Chromium launches successfully', async ({ page }) => {
  await page.goto('about:blank');
  await expect(page.locator('body')).toBeVisible();
});