import { expect, test, type Page } from '@playwright/test';

declare const process: { env: Record<string, string | undefined> };

function requireEnv(name: string): string {
  const value = process.env[name];
  if (!value) {
    throw new Error(`Missing required environment variable: ${name}`);
  }
  return value;
}

async function loginAs(page: Page, email: string, password: string): Promise<void> {
  await page.goto('/auth/login');
  await page.locator('input[type="email"], input[name="email"]').first().fill(email);
  await page.locator('input[type="password"], input[name="password"]').first().fill(password);

  const loginResponsePromise = page.waitForResponse(
    (res) =>
      res.request().method() === 'POST' &&
      new URL(res.url()).pathname === '/api/auth/login',
    { timeout: 15000 }
  );
  await page.locator('button[type="submit"]').first().click();
  const loginResponse = await loginResponsePromise;
  expect(loginResponse.status()).toBe(200);

  await page.waitForURL((url) => url.pathname.startsWith('/dashboard/teacher'), {
    timeout: 15000,
  });
}

async function assertRtlAndNoHorizontalOverflow(page: Page): Promise<void> {
  const layout = await page.evaluate(() => {
    const docEl = document.documentElement;
    const dir = docEl.getAttribute('dir') || getComputedStyle(docEl).direction;
    return {
      dir,
      scrollWidth: docEl.scrollWidth,
      clientWidth: docEl.clientWidth,
    };
  });

  expect(layout.dir).toBe('rtl');
  expect(layout.scrollWidth).toBeLessThanOrEqual(layout.clientWidth);
}

const VIEWPORTS = [
  { name: '1440x900', width: 1440, height: 900 },
  { name: '1280x800', width: 1280, height: 800 },
  { name: '768x1024', width: 768, height: 1024 },
  { name: '767x800', width: 767, height: 800 },
  { name: '390x844', width: 390, height: 844 },
] as const;

for (const vp of VIEWPORTS) {
  test.describe(`EXM-GRD-ENTRY (${vp.name})`, () => {
    test.use({ viewport: { width: vp.width, height: vp.height } });

    test('EXM-GRD-ENTRY-01: owning teacher selects each pending attempt from GradingDashboard and verifies review', async ({
      page,
    }) => {
      const teacherEmail = requireEnv('EXM_TEACHER_EMAIL');
      const teacherPassword = requireEnv('EXM_TEACHER_PASSWORD');
      const attempt1Id = requireEnv('EXM_GRD_ENTRY_ATTEMPT1_ID');
      const student1Name = requireEnv('EXM_GRD_ENTRY_STUDENT1_NAME');
      const answer1Text = requireEnv('EXM_GRD_ENTRY_ANSWER1_TEXT');
      const attempt2Id = requireEnv('EXM_GRD_ENTRY_ATTEMPT2_ID');
      const student2Name = requireEnv('EXM_GRD_ENTRY_STUDENT2_NAME');
      const answer2Text = requireEnv('EXM_GRD_ENTRY_ANSWER2_TEXT');

      await loginAs(page, teacherEmail, teacherPassword);

      const attempts = [
        { attemptId: attempt1Id, studentName: student1Name, answerText: answer1Text },
        { attemptId: attempt2Id, studentName: student2Name, answerText: answer2Text },
      ];

      for (const attempt of attempts) {
        const pendingListPromise = page.waitForResponse(
          (res) =>
            res.request().method() === 'GET' &&
            new URL(res.url()).pathname === '/api/teacher/assessment/grading/pending',
          { timeout: 15000 }
        );
        await page.goto('/dashboard/teacher/assessment/grading');
        const pendingListResponse = await pendingListPromise;
        expect(pendingListResponse.status()).toBe(200);
        await expect(page.getByRole('heading').first()).toBeVisible({ timeout: 15000 });
        await expect(page.getByText(attempt.studentName)).toBeVisible({ timeout: 15000 });
        await assertRtlAndNoHorizontalOverflow(page);

        const reviewResponsePromise = page.waitForResponse(
          (res) =>
            res.request().method() === 'GET' &&
            new URL(res.url()).pathname ===
              `/api/teacher/assessment/grading/student-exams/${attempt.attemptId}`,
          { timeout: 15000 }
        );

        const attemptLink = page
          .locator(`a[href="/dashboard/teacher/assessment/grading/exam/${attempt.attemptId}"]`)
          .first();
        await attemptLink.click();

        const reviewResponse = await reviewResponsePromise;
        expect(reviewResponse.status()).toBe(200);
        await expect(page).toHaveURL(
          new RegExp(`/dashboard/teacher/assessment/grading/exam/${attempt.attemptId}(?:\\?|$)`)
        );
        await expect(page.getByText(attempt.studentName)).toBeVisible();
        await expect(page.getByText(attempt.answerText)).toBeVisible();
      }
    });

    test('EXM-GRD-ENTRY-02: foreign teacher is excluded/403 and owning teacher wrong ID returns 404', async ({
      page,
      browser,
    }) => {
      const foreignEmail = requireEnv('EXM_GRD_ENTRY_FOREIGN_TEACHER_EMAIL');
      const foreignPassword = requireEnv('EXM_GRD_ENTRY_FOREIGN_TEACHER_PASSWORD');
      const teacherEmail = requireEnv('EXM_TEACHER_EMAIL');
      const teacherPassword = requireEnv('EXM_TEACHER_PASSWORD');
      const attempt1Id = requireEnv('EXM_GRD_ENTRY_ATTEMPT1_ID');
      const student1Name = requireEnv('EXM_GRD_ENTRY_STUDENT1_NAME');
      const answer1Text = requireEnv('EXM_GRD_ENTRY_ANSWER1_TEXT');
      const attempt2Id = requireEnv('EXM_GRD_ENTRY_ATTEMPT2_ID');
      const student2Name = requireEnv('EXM_GRD_ENTRY_STUDENT2_NAME');
      const answer2Text = requireEnv('EXM_GRD_ENTRY_ANSWER2_TEXT');
      const wrongAttemptId = requireEnv('EXM_GRD_ENTRY_WRONG_ATTEMPT_ID');

      // Foreign teacher: dashboard excludes both attempts, direct review returns 403
      const foreignStatsPromise = page.waitForResponse((res) =>
        res.request().method() === 'GET' &&
        new URL(res.url()).pathname === '/api/teacher/dashboard/stats',
      );
      await loginAs(page, foreignEmail, foreignPassword);
      const foreignStatsResponse = await foreignStatsPromise;
      expect(foreignStatsResponse.status()).toBe(200);
      expect((await foreignStatsResponse.json()).averagePerformance).toBe(0);
      const foreignPendingPromise = page.waitForResponse(
        (res) =>
          res.request().method() === 'GET' &&
          new URL(res.url()).pathname === '/api/teacher/assessment/grading/pending',
        { timeout: 15000 }
      );
      await page.goto('/dashboard/teacher/assessment/grading');
      const foreignPendingResponse = await foreignPendingPromise;
      expect(foreignPendingResponse.status()).toBe(200);
      await expect(page.getByRole('heading').first()).toBeVisible({ timeout: 15000 });
      await assertRtlAndNoHorizontalOverflow(page);

      await expect(page.getByText(student1Name)).toHaveCount(0);
      await expect(page.getByText(student2Name)).toHaveCount(0);
      await expect(
        page.locator(`a[href="/dashboard/teacher/assessment/grading/exam/${attempt1Id}"]`)
      ).toHaveCount(0);
      await expect(
        page.locator(`a[href="/dashboard/teacher/assessment/grading/exam/${attempt2Id}"]`)
      ).toHaveCount(0);

      const forbiddenResponsePromise = page.waitForResponse(
        (res) =>
          res.request().method() === 'GET' &&
          new URL(res.url()).pathname ===
            `/api/teacher/assessment/grading/student-exams/${attempt1Id}`,
        { timeout: 15000 }
      );
      await page.goto(`/dashboard/teacher/assessment/grading/exam/${attempt1Id}`);
      const forbiddenResponse = await forbiddenResponsePromise;
      expect(forbiddenResponse.status()).toBe(403);
      await expect(page.getByRole('alert').filter({ hasText: 'ليس لديك صلاحية لعرض هذه المحاولة.' })).toBeVisible();
      await expect(page.getByText(answer1Text)).toHaveCount(0);
      await expect(page.getByText(answer2Text)).toHaveCount(0);

      // Owning teacher in an independent BrowserContext: wrong ID returns 404 and shows no attempt/answer
      const teacherContext = await browser.newContext({ viewport: { width: vp.width, height: vp.height } });
      try {
        const teacherPage = await teacherContext.newPage();
        await loginAs(teacherPage, teacherEmail, teacherPassword);
        const notFoundResponsePromise = teacherPage.waitForResponse(
          (res) =>
            res.request().method() === 'GET' &&
            new URL(res.url()).pathname ===
              `/api/teacher/assessment/grading/student-exams/${wrongAttemptId}`,
          { timeout: 15000 }
        );
        await teacherPage.goto(`/dashboard/teacher/assessment/grading/exam/${wrongAttemptId}`);
        const notFoundResponse = await notFoundResponsePromise;
        expect(notFoundResponse.status()).toBe(404);
        await expect(teacherPage.getByRole('alert').filter({ hasText: 'محاولة الاختبار غير موجودة.' })).toBeVisible();
        await expect(teacherPage.getByText(student1Name)).toHaveCount(0);
        await expect(teacherPage.getByText(student2Name)).toHaveCount(0);
        await expect(teacherPage.getByText(answer1Text)).toHaveCount(0);
        await expect(teacherPage.getByText(answer2Text)).toHaveCount(0);
      } finally {
        await teacherContext.close();
      }
    });
  });
}
