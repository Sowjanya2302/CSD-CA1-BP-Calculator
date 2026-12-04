const { test, expect } = require('@playwright/test');

const baseURL = process.env.BASE_URL || 'http://127.0.0.1:8081';

const categories = [
    { systolic: 80, diastolic: 50, category: 'Low Blood Pressure' },
    { systolic: 110, diastolic: 70, category: 'Ideal Blood Pressure' },
    { systolic: 130, diastolic: 85, category: 'Pre-High Blood Pressure' },
    { systolic: 150, diastolic: 95, category: 'High Blood Pressure' }
];

async function submitReading(page, systolic, diastolic) {
    await page.goto(baseURL);
    await page.locator('#BP_Systolic').fill(String(systolic));
    await page.locator('#BP_Diastolic').fill(String(diastolic));
    await page.getByRole('button', { name: 'Submit' }).click();
}

test('Application home page loads', async ({ page }) => {
    await page.goto(baseURL);

    await expect(
        page.getByRole('heading', {
            name: 'BP Category Calculator'
        })
    ).toBeVisible();
});

for (const reading of categories) {
    test(`Displays ${reading.category}`, async ({ page }) => {
        await submitReading(
            page,
            reading.systolic,
            reading.diastolic
        );

        await expect(
            page.getByText(reading.category, { exact: true })
        ).toBeVisible();
    });
}

test('Displays correct pulse pressure', async ({ page }) => {
    await submitReading(page, 120, 80);

    await expect(
        page.getByText('Pulse Pressure:', { exact: true })
    ).toBeVisible();

    await expect(page.locator('#form1')).toContainText('40 mmHg');
});

test('Rejects invalid systolic pressure', async ({ page }) => {
    await submitReading(page, 200, 80);

    await expect(
        page.locator('[data-valmsg-for="BP.Systolic"]')
    ).toContainText('Invalid Systolic Value');
});

test('Rejects invalid diastolic pressure', async ({ page }) => {
    await submitReading(page, 120, 110);

    await expect(
        page.locator('[data-valmsg-for="BP.Diastolic"]')
    ).toContainText('Invalid Diastolic Value');
});

test('Rejects systolic pressure below diastolic pressure', async ({ page }) => {
    await submitReading(page, 80, 90);

    await expect(
        page.locator('[data-valmsg-for="BP.Systolic"]')
    ).toContainText(
        'Systolic pressure must be greater than diastolic pressure.'
    );
});

test('Health endpoint is available', async ({ request }) => {
    const response = await request.get(`${baseURL}/health`);

    expect(response.status()).toBe(200);
    expect(await response.text()).toContain('Healthy');
});