import { defineConfig } from '@playwright/test';

export default defineConfig({
  testDir: './e2e',
  workers: 1,
  reporter: 'list',
  use: {
    channel: process.env['ELMS_BROWSER'] || 'msedge',
    baseURL: 'http://127.0.0.1:45271',
    screenshot: 'off', trace: 'off', video: 'off',
  }
});
