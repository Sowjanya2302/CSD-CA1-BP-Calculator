const { defineConfig } = require('@playwright/test');

module.exports = defineConfig({
    testDir: '.',
    fullyParallel: false,
    workers: 1,
    retries: 0,
    timeout: 30000,

    reporter: [
        ['list'],
        ['html', {
            outputFolder: 'playwright-report',
            open: 'never'
        }]
    ],

    use: {
        browserName: 'chromium',
        headless: true,
        screenshot: 'only-on-failure',
        trace: 'retain-on-failure'
    }
});