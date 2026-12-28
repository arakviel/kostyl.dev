import { DASHBOARD } from '../monitoring-11-common.mjs';

const rows = (page) => page.locator('tr.fluent-data-grid-row');

export default {
  title: 'Читаємо траси',
  subtitle: 'Де пройшов час і де зламалося',
  module: 'Моніторинг ASP.NET',
  forward: [18888],
  locale: 'en-US',
  timeout: 60000,
  async setup(s, page) {
    await page.goto(`${DASHBOARD}/traces`);
    await rows(page).first().waitFor();
    await page.waitForTimeout(3000);
    const close = page.getByRole('button', { name: 'Close' });
    if (await close.count()) await close.first().click();
  },
  steps: [
    { say: 'Кожен запит залишив трасу. Подивимось, де пройшов час і де щось зламалося.', title: true },
    {
      say: 'У списку траса на кожне замовлення. Підсвічені рядки містять помилки.',
      pause: 2000,
    },
    {
      say: 'Відкриваємо успішну. Сім відрізків у двох сервісах, і майже весь час забрав виклик платежів.',
      async run(s, page) {
        const ok = page.locator('tr.fluent-data-grid-row:not(.trace-row-error)', { hasText: 'payment (2)' });
        await s.click(ok.last().getByText('shop: POST /orders'));
        await s.wait(3000);
      },
      pause: 2500,
    },
    {
      say: 'Тепер траса, де банк не відповів. Помилка піднімається від виклику банку до самого запиту.',
      async run(s, page) {
        await page.goto(`${DASHBOARD}/traces`);
        await s.wait(2000);
        await s.click(rows(page).filter({ hasText: /1\.\d+s/ }).last().getByText('shop: POST /orders'));
        await s.wait(3000);
      },
      pause: 2000,
    },
    {
      say: 'Клацаємо відрізок виклику банку: тут статус, повідомлення про помилку та сума платежу.',
      async run(s, page) {
        await s.click(page.getByText('call bank').first());
        await s.wait(2500);
      },
      pause: 3000,
    },
  ],
};
