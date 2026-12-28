import { GRAFANA, login, panel } from '../monitoring-08-common.mjs';

export default {
  title: 'Таблиця, посилання та деплої',
  subtitle: 'Від огляду до причини',
  module: 'Моніторинг ASP.NET',
  forward: [3000],
  locale: 'en-US',
  timeout: 60000,
  async setup(s, page) {
    await login(page);
    await page.goto(`${GRAFANA}/d/shop-instances?from=now-5m&to=now`);
    await panel(page, 4).waitFor();
    await page.waitForTimeout(5000);
  },
  steps: [
    { say: 'Як з огляду перейти до причини й зіставити графіки з деплоєм.', title: true },
    {
      say: 'Внизу таблиця маршрутів. Вона зібрана з двох запитів: запити за секунду та частка помилок.',
      async run(s, page) {
        await panel(page, 4).scrollIntoViewIfNeeded();
        await s.spot(panel(page, 4), 0);
      },
      pause: 1500,
    },
    {
      say: 'Маршрут у таблиці це посилання. Клацаємо замовлення й потрапляємо на другий дашборд із тим самим проміжком часу.',
      async run(s, page) {
        await s.spot(null);
        await s.click(page.getByRole('link', { name: '/orders' }).first());
        await s.wait(3500);
      },
    },
    {
      say: 'Тут видно, якими кодами відповідає саме цей маршрут: двісті два і п’ятсот.',
      async run(s, page) {
        await s.spot(panel(page, 1), 0);
      },
      pause: 2000,
    },
    {
      say: 'Повертаємось до огляду.',
      async run(s, page) {
        await s.spot(null);
        await s.click(page.getByRole('link', { name: 'До огляду' }));
        await s.wait(3500);
      },
    },
    {
      say: 'Тепер деплой. Крок у конвеєрі надсилає позначку через API, і вона з’являється на всіх графіках.',
      speak: 'Тепер викладення нової версії. Крок у конвеєрі надсилає позначку через програмний інтерфейс, і вона з’являється на всіх графіках.',
      async run(s, page) {
        await page.request.post(`${GRAFANA}/api/annotations`, {
          headers: { Authorization: `Basic ${Buffer.from('admin:admin').toString('base64')}` },
          data: { tags: ['deploy'], text: 'shop 1.1.0' },
        });
        const marker = page.getByTestId('data-testid annotation-marker').first();
        await marker.waitFor();
        await s.spot(panel(page, 3), 0);
      },
      pause: 3000,
    },
  ],
};
