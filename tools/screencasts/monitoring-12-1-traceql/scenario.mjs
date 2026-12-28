import { GRAFANA, login, tallEditor, explore, query } from '../monitoring-12-common.mjs';

export default {
  title: 'TraceQL і читання траси',
  subtitle: 'Знайти потрібний запит серед тисяч',
  module: 'Моніторинг ASP.NET',
  forward: [3000],
  locale: 'en-US',
  timeout: 60000,
  async setup(s, page) {
    await tallEditor(page);
    await login(page);
    await page.goto(explore('tempo', 'tempo', { queryType: 'traceql', query: '{}', limit: 20 }));
    await page.locator('.monaco-editor').first().waitFor();
    await page.waitForTimeout(3000);
  },
  steps: [
    { say: 'Знайдемо потрібні запити серед тисяч і прочитаємо, чому один із них зламався.', speak: 'Знайдемо потрібні запити серед тисяч і прочитаємо, чому один із них зламався.', title: true },
    {
      say: 'Перший запит: усі траси, де є хоча б один відрізок із помилкою.',
      async run(s, page) {
        await query(s, page, '{ status = error }');
      },
      pause: 2000,
    },
    {
      say: 'Звужуємо: тільки виклики банку, довші за пів секунди.',
      async run(s, page) {
        await query(s, page, '{ name = "call bank" && duration > 500ms }');
      },
      pause: 2000,
    },
    {
      say: 'За атрибутом span: платежі на суму понад чотири тисячі. Зверніть увагу на дробове число.',
      speak: 'За атрибутом відрізка: платежі на суму понад чотири тисячі. Зверніть увагу на дробове число.',
      async run(s, page) {
        await query(s, page, '{ span.payment.amount > 4000.0 }');
      },
      pause: 2000,
    },
    {
      say: 'І найцікавіше: замовлення, у яких десь у платежах сталася помилка.',
      async run(s, page) {
        await query(s, page, '{ resource.service.name = "shop" } >> { resource.service.name = "payment" && status = error }');
      },
      pause: 2000,
    },
    {
      say: 'Відкриваємо трасу. Grafana одразу показує, який відрізок зламався і скільки часу забрав.',
      speak: 'Відкриваємо трасу. Графана одразу показує, який відрізок зламався і скільки часу забрав.',
      async run(s, page) {
        await s.click(page.locator('a').filter({ hasText: /^[0-9a-f]{30,32}$/ }).first());
        await s.wait(4000);
        await page.getByText('Go to span').scrollIntoViewIfNeeded();
      },
      pause: 2500,
    },
    {
      say: 'Переходимо прямо до проблемного відрізка: тут статус і повідомлення про помилку.',
      async run(s, page) {
        await s.click(page.getByRole('button', { name: 'Go to span' }));
        await s.wait(3000);
      },
      pause: 3000,
    },
  ],
};
