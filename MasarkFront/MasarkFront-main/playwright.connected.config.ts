import { defineConfig } from '@playwright/test';

declare const process: { env: Record<string, string | undefined> };

const rawBaseURL = process.env['EXM_BROWSER_BASE_URL'];
if (!rawBaseURL) {
  throw new Error('EXM_BROWSER_BASE_URL must be provided.');
}

const parsedBaseURL = new URL(rawBaseURL);
if (
  parsedBaseURL.protocol !== 'http:' ||
  parsedBaseURL.hostname !== '127.0.0.1' ||
  !parsedBaseURL.port
) {
  throw new Error('EXM_BROWSER_BASE_URL must be an HTTP URL on 127.0.0.1 with an explicit port.');
}

const baseURL = parsedBaseURL.origin;

export default defineConfig({
  testDir: './tests/e2e/connected',
  testMatch: '**/*.spec.ts',
  fullyParallel: false,
  forbidOnly: true,
  retries: 0,
  workers: 1,
  timeout: 30000,

  expect: {
    timeout: 10000,
  },

  reporter: [['line']],

  use: {
    baseURL,
    browserName: 'chromium',
    locale: 'ar-EG',
    timezoneId: 'Africa/Cairo',
    screenshot: 'off',
    trace: 'off',
    video: 'off',
  },

  projects: [
    {
      name: 'chromium',
      use: {
        viewport: { width: 1280, height: 800 },
      },
    },
  ],
});
