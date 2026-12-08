import { test, expect } from '../fixtures/auth.fixture';
import { Page } from '@playwright/test';

const APPROVED_VIEWPORTS = [
  { name: 'desktop-1440', width: 1440, height: 900 },
  { name: 'desktop-1280', width: 1280, height: 800 },
  { name: 'tablet-768', width: 768, height: 1024 },
  { name: 'mobile-390', width: 390, height: 844 },
  { name: 'mobile-767', width: 767, height: 800 },
] as const;

const PER_SUBJECT_COURSES = [
  {
    id: 301,
    subjectId: 301,
    title: 'الرياضيات المتقدمة',
    name: 'الرياضيات المتقدمة',
    subjectName: 'الرياضيات المتقدمة',
    progress: 75,
    instructor: 'أ. أحمد محمود',
    teacherName: 'أ. أحمد محمود',
  },
  {
    id: 302,
    subjectId: 302,
    title: 'الفيزياء التطبيقية',
    name: 'الفيزياء التطبيقية',
    subjectName: 'الفيزياء التطبيقية',
    progress: 60,
    instructor: 'أ. سارة علي',
    teacherName: 'أ. سارة علي',
  },
  {
    id: 303,
    subjectId: 303,
    title: 'الكيمياء العضوية',
    name: 'الكيمياء العضوية',
    subjectName: 'الكيمياء العضوية',
    progress: 50,
    instructor: 'أ. خالد حسن',
    teacherName: 'أ. خالد حسن',
  },
  {
    id: 304,
    subjectId: 304,
    title: 'اللغة العربية',
    name: 'اللغة العربية',
    subjectName: 'اللغة العربية',
    progress: 85,
    instructor: 'أ. منى إبراهيم',
    teacherName: 'أ. منى إبراهيم',
  },
  {
    id: 305,
    subjectId: 305,
    title: 'الأحياء الجزيئية',
    name: 'الأحياء الجزيئية',
    subjectName: 'الأحياء الجزيئية',
    progress: 40,
    instructor: 'أ. طارق يوسف',
    teacherName: 'أ. طارق يوسف',
  },
];

async function mockActivePerSubjectSubscription(page: Page): Promise<void> {
  await page.route('**/api/subscriptions/me', async (route) => {
    await route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify({
        hasActiveSubscription: true,
        activeSubscription: {
          subscriptionId: 901,
          planId: 1,
          planName: 'باقة المواد المختارة (هجين)',
          planType: 'PerSubject',
          status: 'Active',
          startDate: '2026-09-01T00:00:00.000Z',
          endDate: '2027-06-30T23:59:59.000Z',
        },
      }),
    });
  });
}

test.describe('STU-01: Student PerSubject Dashboard', () => {
  test.use({ role: 'Student' });

  for (const vp of APPROVED_VIEWPORTS) {
    test(`T_STU_01-${vp.name}: Five PerSubject courses (5th present), 3-item schedule with live join only, and real class/year labels (${vp.width}x${vp.height})`, async ({
      page,
    }) => {
      await page.setViewportSize({ width: vp.width, height: vp.height });

      await mockActivePerSubjectSubscription(page);

      await page.route('**/api/student/my-class**', async (route) => {
        await route.fulfill({
          status: 200,
          contentType: 'application/json',
          body: JSON.stringify({
            classId: 201,
            className: 'الصف الثالث الثانوي - أ',
            gradeName: 'الثالث الثانوي',
            academicYear: 2026,
          }),
        });
      });

      await page.route('**/api/student/courses', async (route) => {
        await route.fulfill({
          status: 200,
          contentType: 'application/json',
          body: JSON.stringify(PER_SUBJECT_COURSES),
        });
      });

      const now = Date.now();
      await page.route('**/api/student/schedule**', async (route) => {
        await route.fulfill({
          status: 200,
          contentType: 'application/json',
          body: JSON.stringify({
            sessions: [
              {
                sessionId: 1001,
                title: 'حصة مراجعة الرياضيات المباشرة',
                scheduledAt: new Date(now - 5 * 60_000).toISOString(),
                durationMinutes: 60,
                status: 'Live',
                subjectName: 'الرياضيات المتقدمة',
                className: 'الصف الثالث الثانوي - أ',
                teacherName: 'أ. أحمد محمود',
              },
              {
                sessionId: 1002,
                title: 'حصة الفيزياء القادمة',
                scheduledAt: new Date(now + 2 * 3600_000).toISOString(),
                durationMinutes: 60,
                status: 'Scheduled',
                subjectName: 'الفيزياء التطبيقية',
                className: 'الصف الثالث الثانوي - أ',
                teacherName: 'أ. سارة علي',
              },
              {
                sessionId: 1003,
                title: 'حصة الكيمياء القادمة',
                scheduledAt: new Date(now + 4 * 3600_000).toISOString(),
                durationMinutes: 60,
                status: 'Scheduled',
                subjectName: 'الكيمياء العضوية',
                className: 'الصف الثالث الثانوي - أ',
                teacherName: 'أ. خالد حسن',
              },
              {
                sessionId: 1004,
                title: 'حصة اللغة العربية الرابعة (مخفية)',
                scheduledAt: new Date(now + 6 * 3600_000).toISOString(),
                durationMinutes: 60,
                status: 'Scheduled',
                subjectName: 'اللغة العربية',
                className: 'الصف الثالث الثانوي - أ',
                teacherName: 'أ. منى إبراهيم',
              },
            ],
          }),
        });
      });

      await page.goto('/dashboard/student', { waitUntil: 'domcontentloaded' });
      await expect(page.locator('app-student-dashboard-page')).toBeVisible({ timeout: 5000 });

      // Real class & academic year labels
      const cardsSection = page.locator('app-student-dashboard-cards');
      await expect(cardsSection).toBeVisible();
      await expect(cardsSection).toContainText('الصف الثالث الثانوي - أ');
      await expect(cardsSection).toContainText('2026');

      // Five authorized PerSubject courses with fifth present
      const courseCards = page.locator('app-student-course-card');
      await expect(courseCards).toHaveCount(5);
      await expect(courseCards.nth(4)).toContainText('الأحياء الجزيئية');

      // Schedule: first three only, with current live join only
      const scheduleCards = page.locator('app-student-schedule-card');
      await expect(scheduleCards).toHaveCount(3);
      await expect(scheduleCards.nth(0)).toContainText('حصة مراجعة الرياضيات المباشرة');
      await expect(page.getByText('حصة اللغة العربية الرابعة (مخفية)')).toHaveCount(0);

      const joinButtons = scheduleCards.locator('button');
      await expect(joinButtons).toHaveCount(1);
      await expect(scheduleCards.nth(0).locator('button')).toBeVisible();
    });
  }

  test('T_STU_04: Active subscription without class placement shows active_unplaced state', async ({
    page,
    mockApi,
  }) => {
    await mockActivePerSubjectSubscription(page);

    mockApi.registerExpectedFailure({
      type: 'response',
      method: 'GET',
      url: '/api/student/my-class',
      status: 404,
    });
    mockApi.registerExpectedFailure({
      type: 'console-error',
      substring: 'Failed to load resource: the server responded with a status of 404 (Not Found)',
    });

    await page.route('**/api/student/my-class**', async (route) => {
      await route.fulfill({
        status: 404,
        contentType: 'application/json',
        body: JSON.stringify({
          message: 'Not enrolled in any class for this academic year.',
        }),
      });
    });

    await page.goto('/dashboard/student', { waitUntil: 'domcontentloaded' });
    await expect(page.locator('app-student-dashboard-page')).toBeVisible({ timeout: 5000 });
    await expect(page.getByText('بانتظار التسكين في الصف الدراسي')).toBeVisible();
    await expect(page.locator('app-student-course-card')).toHaveCount(0);
  });

  test('T_STU_04 (inactive): Inactive subscription blocks protected academic requests', async ({
    page,
    mockApi,
  }) => {
    const protectedAcademicUrls: string[] = [];
    page.on('request', (req) => {
      const pathname = new URL(req.url()).pathname;
      if (
        pathname.startsWith('/api/student/my-class') ||
        pathname.startsWith('/api/student/courses') ||
        pathname.startsWith('/api/student/schedule') ||
        pathname.startsWith('/api/student/attendance') ||
        pathname.startsWith('/api/student/assessment/performance')
      ) {
        protectedAcademicUrls.push(pathname);
      }
    });

    await page.route('**/api/subscriptions/me', async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify({
          hasActiveSubscription: false,
          activeSubscription: null,
          requiresPayment: true,
          statusCode: 402,
        }),
      });
    });

    const cp = mockApi.checkpoint();
    await page.goto('/dashboard/student', { waitUntil: 'domcontentloaded' });
    await expect(page.locator('app-student-dashboard-page')).toBeVisible({ timeout: 5000 });
    await expect(page.getByText('لا يوجد اشتراك فعّال')).toBeVisible();

    expect(protectedAcademicUrls).toHaveLength(0);
    const reqs = mockApi.getRequestsSince(cp).filter((r) =>
      ['/api/student/my-class', '/api/student/courses', '/api/student/schedule'].some((p) =>
        new URL(r.url).pathname.startsWith(p),
      ),
    );
    expect(reqs).toHaveLength(0);
  });

  test('T_STU_05: Dashboard error state recovers on retry', async ({ page, mockApi }) => {
    await mockActivePerSubjectSubscription(page);

    await page.route('**/api/student/my-class**', async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify({
          classId: 201,
          className: 'الصف الثالث الثانوي - أ',
          gradeName: 'الثالث الثانوي',
          academicYear: 2026,
        }),
      });
    });

    let coursesAttempt = 0;
    mockApi.registerExpectedFailure({
      type: 'response',
      method: 'GET',
      url: '/api/student/courses',
      status: 500,
    });
    mockApi.registerExpectedFailure({
      type: 'console-error',
      substring: 'Failed to load resource: the server responded with a status of 500 (Internal Server Error)',
    });

    await page.route('**/api/student/courses', async (route) => {
      coursesAttempt += 1;
      if (coursesAttempt === 1) {
        await route.fulfill({
          status: 500,
          contentType: 'application/json',
          body: JSON.stringify({ message: 'Mocked server error' }),
        });
        return;
      }
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify(PER_SUBJECT_COURSES),
      });
    });

    await page.goto('/dashboard/student', { waitUntil: 'domcontentloaded' });
    await expect(page.getByText('تعذّر تحميل لوحة التحكم')).toBeVisible({ timeout: 5000 });

    const retryBtn = page.getByRole('button', { name: 'إعادة المحاولة' });
    await expect(retryBtn).toBeVisible();
    await retryBtn.click();

    await expect(page.locator('app-student-course-card')).toHaveCount(5, { timeout: 5000 });
  });
});
