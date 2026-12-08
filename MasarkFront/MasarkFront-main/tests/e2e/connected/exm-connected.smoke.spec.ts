import { expect, test } from '@playwright/test';

declare const process: { env: Record<string, string | undefined> };

test.describe('EXM Connected Browser Smoke', () => {
  test('student logs in via real API, views exams list, and starts open exam', async ({ page, context }) => {
    test.setTimeout(60000);
    const email = process.env['EXM_STUDENT_EMAIL'];
    const password = process.env['EXM_STUDENT_PASSWORD'];
    const expectedExamTitle = process.env['EXM_OPEN_EXAM_TITLE'] || 'EXM-Connected-Open-Exam';
    const disallowedExamTitle = process.env['EXM_DISALLOWED_EXAM_TITLE'] || 'EXM-Connected-Disallowed-Exam';
    const disallowedExamId = process.env['EXM_DISALLOWED_EXAM_ID'];

    if (!email || !password || !disallowedExamId) {
      throw new Error('EXM_STUDENT_EMAIL, EXM_STUDENT_PASSWORD, and EXM_DISALLOWED_EXAM_ID must be provided.');
    }

    await page.goto('/auth/login');
    await expect(page.locator('#email')).toBeVisible();
    await expect(page.locator('#password')).toBeVisible();

    const loginResponsePromise = page.waitForResponse(
      (res) => res.url().includes('/api/auth/login') && res.request().method() === 'POST',
    );

    await page.locator('#email').fill(email);
    await page.locator('#password').fill(password);
    await page.locator('button[type="submit"]').click();

    const loginResponse = await loginResponsePromise;
    expect(loginResponse.status()).toBe(200);

    await expect(page).toHaveURL(/\/dashboard\/student/);

    await page.goto('/dashboard/student/exams');
    await expect(page.locator('h1')).toContainText('الاختبارات');
    await expect(page.getByText(expectedExamTitle).first()).toBeVisible();
    await expect(page.getByText(disallowedExamTitle)).toHaveCount(0);

    const examCard = page.locator('button', { hasText: expectedExamTitle }).first();
    await examCard.click();

    const startButton = page.getByRole('button', { name: 'ابدأ الاختبار', exact: true });
    await expect(startButton).toBeVisible();

    const startResponsePromise = page.waitForResponse(
      (res) =>
        res.request().method() === 'POST' &&
        /\/api\/student\/assessment\/exams\/[^/]+\/start$/.test(new URL(res.url()).pathname),
    );
    await startButton.click();
    const startResponse = await startResponsePromise;
    expect(startResponse.status()).toBe(200);
    const startBody = await startResponse.json();
    const studentExamId = startBody.studentExamId ?? startBody.data?.studentExamId;
    expect(studentExamId).toBeTruthy();

    const authHeader = startResponse.request().headers()['authorization'] ?? '';
    expect(authHeader.startsWith('Bearer ')).toBe(true);

    const disallowedResponse = await page.request.post(
      `/api/student/assessment/exams/${disallowedExamId}/start`,
      {
        headers: {
          authorization: authHeader,
        },
      },
    );
    expect(disallowedResponse.status()).toBe(403);

    const examId = startBody.examId;
    const questionId = startBody.questions[1].questionId;
    const answerPath = `/api/student/assessment/student-exams/${studentExamId}/answers`;
    const attemptPath = `/api/student/assessment/exams/${examId}/attempt`;
    await page.getByRole('button', { name: '2', exact: true }).first().click();

    const answerInput = page
      .locator('app-answer-input input[type="text"], app-answer-input input:not([type]), app-answer-input textarea')
      .first();
    await expect(answerInput).toBeVisible();

    const saveAnswer1Promise = page.waitForResponse(
      (res) =>
        res.request().method() === 'POST' &&
        new URL(res.url()).pathname === answerPath,
      { timeout: 15000 },
    );
    await answerInput.fill('0');
    const saveAnswer1Res = await saveAnswer1Promise;
    expect(saveAnswer1Res.status()).toBeGreaterThanOrEqual(200);
    expect(saveAnswer1Res.status()).toBeLessThan(300);
    const saveAnswer1Body = await saveAnswer1Res.json();
    expect(saveAnswer1Body.revision ?? saveAnswer1Body.data?.revision).toBeDefined();

    // Offline edit: observe failed save request and modified DOM
    await context.setOffline(true);
    const failedSavePromise = page.waitForEvent('requestfailed', {
      predicate: (req) => req.method() === 'POST' && new URL(req.url()).pathname === answerPath,
      timeout: 15000,
    });
    await answerInput.fill('42');
    await failedSavePromise;
    await expect(answerInput).toHaveValue('42');

    // Reconnect, reload, select same exam, resume, verify same studentExamId
    await context.setOffline(false);
    await page.reload();
    await expect(page.getByText(expectedExamTitle).first()).toBeVisible();
    await page.locator('button', { hasText: expectedExamTitle }).first().click();

    const resumeButton = page.getByRole('button', { name: 'ابدأ الاختبار', exact: true });
    await expect(resumeButton).toBeVisible();

    const resumeResponsePromise = page.waitForResponse(
      (res) =>
        res.request().method() === 'POST' &&
        /\/api\/student\/assessment\/exams\/[^/]+\/start$/.test(new URL(res.url()).pathname),
    );
    await resumeButton.click();
    const resumeResponse = await resumeResponsePromise;
    expect(resumeResponse.status()).toBeGreaterThanOrEqual(200);
    expect(resumeResponse.status()).toBeLessThan(300);
    const resumeBody = await resumeResponse.json();
    const resumedStudentExamId = resumeBody.studentExamId ?? resumeBody.data?.studentExamId;
    expect(resumedStudentExamId).toBe(studentExamId);

    await expect(answerInput).toHaveValue('42');

    // Trigger reconnection retry by normal user re-edit and verify canonical result from real GET attempt
    const retrySavePromise = page.waitForResponse(
      (res) =>
        res.request().method() === 'POST' &&
        new URL(res.url()).pathname === answerPath,
      { timeout: 15000 },
    );
    await answerInput.fill('43');
    const retrySaveRes = await retrySavePromise;
    expect(retrySaveRes.status()).toBeGreaterThanOrEqual(200);
    expect(retrySaveRes.status()).toBeLessThan(300);

    const getAttemptAfterRetry = await page.request.get(
      attemptPath,
      { headers: { authorization: authHeader } },
    );
    expect(getAttemptAfterRetry.status()).toBeGreaterThanOrEqual(200);
    expect(getAttemptAfterRetry.status()).toBeLessThan(300);
    const attemptAfterRetryBody = await getAttemptAfterRetry.json();
    expect(attemptAfterRetryBody.savedAnswers).toEqual(expect.arrayContaining([
      expect.objectContaining({ questionId, answerText: '43' }),
    ]));
    const answerCount = page.getByRole('status', { name: 'عدد الأسئلة المجاب عنها' });
    await expect(answerCount).toHaveText('1 / 2');

    // Clear text, observe real successful save, and confirm cleared via GET attempt
    const clearSavePromise = page.waitForResponse(
      (res) =>
        res.request().method() === 'POST' &&
        new URL(res.url()).pathname === answerPath,
      { timeout: 15000 },
    );
    await answerInput.fill('');
    const clearSaveRes = await clearSavePromise;
    expect(clearSaveRes.status()).toBeGreaterThanOrEqual(200);
    expect(clearSaveRes.status()).toBeLessThan(300);

    const getAttemptAfterClear = await page.request.get(
      attemptPath,
      { headers: { authorization: authHeader } },
    );
    expect(getAttemptAfterClear.status()).toBeGreaterThanOrEqual(200);
    expect(getAttemptAfterClear.status()).toBeLessThan(300);
    const attemptAfterClearBody = await getAttemptAfterClear.json();
    const cleared = attemptAfterClearBody.savedAnswers.find((answer: { questionId: number }) =>
      answer.questionId === questionId,
    );
    expect(cleared).toBeDefined();
    expect(cleared.answerText ?? '').toBe('');
    await expect(answerCount).toHaveText('0 / 2');
  });

  test('teacher logs in via real API and grades manual essay answer', async ({ page }) => {
    const email = process.env['EXM_TEACHER_EMAIL'];
    const password = process.env['EXM_TEACHER_PASSWORD'];
    const studentExamId = process.env['EXM_TEACHER_STUDENT_EXAM_ID'];
    const answerId = process.env['EXM_TEACHER_ANSWER_ID'];

    if (!email || !password || !studentExamId || !answerId) {
      throw new Error(
        'EXM_TEACHER_EMAIL, EXM_TEACHER_PASSWORD, EXM_TEACHER_STUDENT_EXAM_ID, and EXM_TEACHER_ANSWER_ID must be provided.',
      );
    }

    await page.goto('/auth/login');
    await expect(page.locator('#email')).toBeVisible();
    await expect(page.locator('#password')).toBeVisible();

    const loginResponsePromise = page.waitForResponse(
      (res) => res.url().includes('/api/auth/login') && res.request().method() === 'POST',
    );

    await page.locator('#email').fill(email);
    await page.locator('#password').fill(password);
    await page.locator('button[type="submit"]').click();

    const loginResponse = await loginResponsePromise;
    expect(loginResponse.status()).toBe(200);

    await expect(page).toHaveURL(/\/dashboard\/teacher/);

    await page.goto(`/dashboard/teacher/assessment/grading/exam/${studentExamId}`);

    const marksInput = page.locator('input[formControlName="marksAwarded"]').first();
    await expect(marksInput).toBeVisible();
    await marksInput.fill('5');

    const gradeResponsePromise = page.waitForResponse(
      (res) =>
        res.request().method() === 'POST' &&
        new URL(res.url()).pathname === `/api/teacher/assessment/grading/answers/${answerId}`,
    );

    await page.locator('button[type="submit"]').first().click();

    const gradeResponse = await gradeResponsePromise;
    expect(gradeResponse.status()).toBe(204);

    const gradeAuthHeader = gradeResponse.request().headers()['authorization'] ?? '';
    expect(gradeAuthHeader.startsWith('Bearer ')).toBe(true);

    await expect(page).toHaveURL(/\/dashboard\/teacher\/assessment\/grading$/);
    await expect(page.getByRole('heading', { name: 'لوحة التصحيح', exact: true })).toBeVisible();

    const statsPromise = page.waitForResponse(response =>
      response.request().method() === 'GET' &&
      new URL(response.url()).pathname === '/api/teacher/dashboard/stats',
    );
    await page.goto('/dashboard/teacher');
    const statsResponse = await statsPromise;
    expect(statsResponse.status()).toBe(200);
    const stats = await statsResponse.json();
    expect(stats.averagePerformance).toBe(50);
  });
});
