import { GRAFANA, login } from '../monitoring-14-common.mjs';

const SHOP = 'http://localhost:5117';

export default {
  title: 'Від умови до листа',
  subtitle: 'Стани, маршрути та silence',
  module: 'Моніторинг ASP.NET',
  forward: [3000, 8025, 5117],
  locale: 'en-US',
  timeout: 90000,
  // Перед записом: чисті томи, `dotnet run load.cs 5 1800`. Несправності вмикає сам сценарій.
  async setup(s, page) {
    await page.addInitScript(() => localStorage.setItem('grafana.navigation.docked', 'false'));
    await page.request.put(`${SHOP}/faults`, { data: { errorRate: 0.3, delayMs: 1500 } });
    // Чекаємо, доки обидва правила стануть Firing і піде лист.
    for (let i = 0; i < 60; i++) {
      const mail = await (await page.request.get('http://localhost:8025/api/v1/messages')).json();
      if (mail.messages.some((m) => m.Subject.includes('SlowRequests'))) break;
      await page.waitForTimeout(5000);
    }
    await login(page);
    await page.goto(`${GRAFANA}/alerting/grafana/namespaces/`);
    await page.goto(`${GRAFANA}/alerting/list`);
    await page.waitForTimeout(4000);
    await page.getByText('shop', { exact: true }).first().click();
    await page.getByText('HighErrorRate').first().waitFor();
    await page.waitForTimeout(3000);
  },
  steps: [
    { say: 'Магазин почав відповідати помилками й гальмувати. Подивимось, як це доходить до людей.', title: true },
    {
      say: 'У групі чотири правила. Два з них уже спрацювали: помилки та повільні запити.',
      async run(s) {
        await s.wait(1000);
      },
      pause: 2500,
    },
    {
      say: 'У правилі видно запит, графік і поріг. Лінія перетнула п’ять відсотків.',
      async run(s, page) {
        await s.click(page.getByText('HighErrorRate', { exact: true }).first());
        await s.wait(4000);
      },
      pause: 2500,
    },
    {
      say: 'В історії видно шлях: спочатку Pending, а через хвилину Alerting.',
      speak: 'В історії видно шлях: спочатку очікування, а через хвилину тривога.',
      async run(s, page) {
        await s.click(page.getByRole('tab', { name: 'History' }));
        await s.wait(3000);
      },
      pause: 2500,
    },
    {
      say: 'Кому писати, вирішує дерево маршрутів: критичне окремо, решта поштою.',
      async run(s, page) {
        await page.goto(`${GRAFANA}/alerting/routes`);
        await s.wait(4000);
      },
      pause: 2500,
    },
    {
      say: 'Лист про повільні запити вже в скриньці: що сталося, значення та що перевірити.',
      async run(s, page) {
        await page.goto('http://localhost:8025');
        await s.wait(2000);
        await s.click(page.getByText('[FIRING:1] SlowRequests').first());
        await s.wait(3000);
      },
      pause: 3000,
    },
    {
      say: 'Якщо причина відома й роботи тривають, сповіщення тимчасово вимикають через silence.',
      speak: 'Якщо причина відома й роботи тривають, сповіщення тимчасово вимикають тишею.',
      async run(s, page) {
        await page.goto(`${GRAFANA}/alerting/silence/new?alertmanager=grafana&matcher=alertname%3DSlowRequests`);
        await s.wait(4000);
        await s.click(page.getByRole('textbox', { name: 'Comment' }));
        await page.keyboard.press('Control+A');
        await page.keyboard.type('Планові роботи з базою даних', { delay: 40 });
        await s.click(page.getByRole('button', { name: 'Save silence' }));
        await s.wait(3000);
      },
      pause: 2500,
    },
  ],
};
