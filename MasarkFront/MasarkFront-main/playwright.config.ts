import { defineConfig } from '@playwright/test';

declare const process: { env: Record<string, string | undefined> };

const ALLOWED_CONTROL_MODES = [
  'transport',
  'audit-default',
  'audit-pageerror',
  'audit-assertion',
  'audit-manual',
  'audit-bootstrap',
  'audit-prewarm',
  'visual-error',
  'visual-abort',
  'visual-pending',
  'visual-diff',
] as const;

const controlMode = process.env['MASARAK_CYCLE04_CONTROL'];
if (controlMode && !ALLOWED_CONTROL_MODES.includes(controlMode as typeof ALLOWED_CONTROL_MODES[number])) {
  throw new Error(`Invalid MASARAK_CYCLE04_CONTROL: ${controlMode}`);
}

const runId = process.env['MASARAK_RUN_ID'] || 'cycle04-default';
const artifactsBase = `tests/e2e/.artifacts/mas-01.2-cycle04/${runId}`;

export default defineConfig({
  globalSetup: './tests/e2e/helpers/mock-api.ts',
  testDir: './tests/e2e',
  testMatch: 'specs/**/*.spec.ts',
  fullyParallel: true,
  forbidOnly: true,
  retries: 0,
  failOnFlakyTests: true,
  workers: 2,
  timeout: 30000,
  updateSnapshots: 'none',

  expect: {
    timeout: 5000,
    toHaveScreenshot: {
      animations: 'disabled',
      caret: 'hide',
      scale: 'css',
      threshold: 0,
      maxDiffPixels: 0,
    },
  },

  outputDir: `${artifactsBase}/results`,
  snapshotPathTemplate: '{testDir}/snapshots/baseline/{projectName}/{arg}{ext}',

  reporter: [
    ['line'],
    ['html', { outputFolder: `${artifactsBase}/html`, open: 'never' }],
    ['json', { outputFile: `${artifactsBase}/results.json` }],
    ['json', { outputFile: 'tests/e2e/.artifacts/results.json' }],
  ],

  use: {
    baseURL: 'http://127.0.0.1:4200',
    browserName: 'chromium',
    deviceScaleFactor: 1,
    locale: 'ar-EG',
    timezoneId: 'Africa/Cairo',
    colorScheme: 'light',
    reducedMotion: 'reduce',
    serviceWorkers: 'block',
    launchOptions: {
      args: [
        '--run-all-compositor-stages-before-draw',
        '--disable-threaded-animation',
        '--disable-threaded-scrolling',
        '--disable-background-networking',
        '--disable-background-timer-throttling',
        '--disable-backgrounding-occluded-windows',
        '--disable-renderer-backgrounding',
        '--disable-ipc-flooding-protection',
        '--disable-async-dns',
        '--disable-quic',
      ],
    },
    screenshot: 'only-on-failure',
    trace: 'retain-on-failure',
    video: 'retain-on-failure',
  },

  projects: [
    {
      name: 'chromium',
      use: {
        viewport: { width: 1280, height: 800 },
        isMobile: false,
        hasTouch: false,
      },
    },
    {
      name: 'chromium-1440',
      use: {
        viewport: { width: 1440, height: 900 },
        isMobile: false,
        hasTouch: false,
      },
    },
    {
      name: 'chromium-mobile-375',
      use: {
        viewport: { width: 375, height: 667 },
        isMobile: true,
        hasTouch: true,
      },
    },
    {
      name: 'chromium-mobile-390',
      use: {
        viewport: { width: 390, height: 844 },
        isMobile: true,
        hasTouch: true,
      },
    },
  ],

  webServer: {
    command: 'npm run start -- --host 127.0.0.1 --port 4200 --configuration development --prebundle=false --hmr=false --live-reload=false',
    url: 'http://127.0.0.1:4200/auth/login',
    timeout: 120_000,
    reuseExistingServer: false,
  },
});
