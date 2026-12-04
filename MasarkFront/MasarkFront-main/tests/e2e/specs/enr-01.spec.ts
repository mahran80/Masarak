import { test, expect } from '../fixtures/auth.fixture';
import { Page } from '@playwright/test';

test.describe('ENR-01: Hybrid Enrollment and Subscription User Journey', () => {
  test.use({ role: 'Parent' });

  test('TC-ENR-01-01: Parent selects linked child, views plans and opens hybrid selection', async ({
    page,
  }) => {
    // 1. Navigate to parent subscriptions page
    await page.goto('/dashboard/parent/subscriptions', { waitUntil: 'domcontentloaded' });
    await expect(page.locator('app-dashboard-layout')).toBeVisible({ timeout: 5000 });
    await expect(page.locator('app-parent-subscriptions')).toBeVisible({ timeout: 5000 });

    // 2. Verify Arabic RTL layout and header
    await expect(page.locator('h1').first()).toContainText('إدارة الاشتراكات');

    // 3. Verify student selector has linked child
    const select = page.locator('select');
    await expect(select).toBeVisible();
    await expect(select).toContainText('E2E Student');

    // 4. Verify hybrid PerSubject plan card is rendered
    await expect(page.locator('text=باقة المواد المختارة (هجين)').first()).toBeVisible({ timeout: 5000 });

    // Take screenshot of parent subscriptions dashboard
    await page.screenshot({ path: 'tests/e2e/.artifacts/enr-01-parent-subscriptions-desktop.png' });
  });

  test('TC-ENR-01-02: Parent selects hybrid plan, picks subject & section, and initiates checkout', async ({
    page,
  }) => {
    await page.goto('/plans', { waitUntil: 'domcontentloaded' });

    // 1. Select the PerSubject hybrid plan
    const hybridPlanBtn = page.locator('button:has-text("اختيار المواد والفصل")').first();
    await expect(hybridPlanBtn).toBeVisible({ timeout: 5000 });
    await hybridPlanBtn.click();

    // 2. Step 1: Hybrid Wizard opens — Subject Selection
    await expect(page.locator('text=الخطوة الأولى: اختيار المواد الدراسية')).toBeVisible({ timeout: 5000 });

    // Select the subject "اللغة العربية"
    const subjectBtn = page.locator('button:has-text("اللغة العربية")').first();
    await expect(subjectBtn).toBeVisible();
    await subjectBtn.click();

    // 3. Step 2: Schedule & Section Selection
    await expect(page.locator('text=فصل الأوائل (أ)')).toBeVisible({ timeout: 5000 });

    // Take screenshot of hybrid subject & section selection
    await page.screenshot({ path: 'tests/e2e/.artifacts/enr-01-hybrid-picker-desktop.png' });

    // 4. Initiate checkout
    const proceedBtn = page.locator('button:has-text("المتابعة إلى الدفع وحجز المقعد")');
    await expect(proceedBtn).toBeVisible({ timeout: 5000 });
    await proceedBtn.click();

    // Navigation redirects to checkout-success with mock session
    await page.waitForURL(/.*checkout-success.*session_id=cs_mock_confirmed/, { timeout: 8000 });

    // 5. Verify Confirmed State
    await expect(page.locator('text=تسكين مؤكد')).toBeVisible({ timeout: 5000 });
    await expect(page.locator('text=تم تأكيد الاشتراك والتسكين الأكاديمي بنجاح!')).toBeVisible();

    await page.screenshot({ path: 'tests/e2e/.artifacts/enr-01-checkout-confirmed-desktop.png' });
  });

  test('TC-ENR-01-03: Return Flow — PaidReview displays amber badge and truthful messaging', async ({
    page,
  }) => {
    await page.goto('/checkout-success?session_id=cs_mock_paid_review', { waitUntil: 'domcontentloaded' });

    // Verify amber badge
    const badge = page.locator('span:has-text("سداد مؤكد — قيد تخصيص الشعبة")');
    await expect(badge).toBeVisible({ timeout: 5000 });

    // Verify heading and truthful message
    await expect(page.locator('h1')).toContainText('تم تأكيد السداد — بانتظار تخصيص الشعبة');
    await expect(page.locator('text=نظراً لاكتمال سعة الشعبة المفضلة')).toBeVisible();

    await page.screenshot({ path: 'tests/e2e/.artifacts/enr-01-checkout-paidreview-desktop.png' });
  });

  test('TC-ENR-01-04: Return Flow — AdminReview displays sky blue badge (no charges deducted)', async ({
    page,
  }) => {
    await page.goto('/checkout-success?session_id=cs_mock_admin_review', { waitUntil: 'domcontentloaded' });

    // Verify sky blue badge
    const badge = page.locator('span:has-text("طلب قيد مراجعة الإدارة (دون خصم مالي)")');
    await expect(badge).toBeVisible({ timeout: 5000 });

    // Verify heading
    await expect(page.locator('h1')).toContainText('طلب التسكين مسجل لدى الإدارة');

    await page.screenshot({ path: 'tests/e2e/.artifacts/enr-01-checkout-adminreview-desktop.png' });
  });

  test('TC-ENR-01-05: Return Flow — Failed / Expired session displays error alert', async ({
    page,
  }) => {
    await page.goto('/checkout-success?session_id=cs_mock_failed', { waitUntil: 'domcontentloaded' });

    // Verify failed state
    await expect(page.locator('text=لم نتمكن من التحقق من التسكين')).toBeVisible({ timeout: 5000 });
    await expect(page.locator('button:has-text("العودة لاختيار باقة أخرى")')).toBeVisible();

    await page.screenshot({ path: 'tests/e2e/.artifacts/enr-01-checkout-failed-desktop.png' });
  });

  test('TC-ENR-01-06: Mobile 390px Viewport — Responsive layout and RTL integrity', async ({
    page,
  }) => {
    await page.setViewportSize({ width: 390, height: 844 });
    await page.goto('/checkout-success?session_id=cs_mock_confirmed', { waitUntil: 'domcontentloaded' });

    await expect(page.locator('text=تسكين مؤكد')).toBeVisible({ timeout: 5000 });
    await expect(page.locator('h1')).toBeVisible();

    await page.screenshot({ path: 'tests/e2e/.artifacts/enr-01-checkout-confirmed-mobile-390.png' });
  });
});
