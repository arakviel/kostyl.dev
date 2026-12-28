import { GRAFANA, login, panel } from '../monitoring-08-common.mjs';

const variables = (page) => page.getByTestId('data-testid dashboard controls');

export default {
  title: 'Змінні та повторення панелей',
  subtitle: 'Один дашборд на всі копії сервісу',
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
    { say: 'Один дашборд на всі копії сервісу замість окремого на кожну. Це дають змінні.', title: true },
    {
      say: 'Угорі три списки: копія, маршрут і квантиль. Перші два Grafana заповнює з міток Prometheus.',
      speak: 'Угорі три списки: копія, маршрут і квантиль. Перші два графана заповнює з міток прометеуса.',
      async run(s, page) {
        await s.spot(variables(page), 0);
      },
      pause: 1500,
    },
    {
      say: 'Панель помилок у файлі одна, а на екрані їх дві: вона повторюється для кожної копії.',
      async run(s, page) {
        await s.spot(page.locator('[data-viz-panel-key*="panel-1"]').last(), 0);
      },
      pause: 2000,
    },
    {
      say: 'Виберемо лише другу копію, яка помиляється частіше.',
      async run(s, page) {
        await s.spot(null);
        await s.click(page.getByRole('combobox').first());
        await s.wait(800);
        await s.click(page.getByRole('option', { name: 'api2:9464' }));
        await s.wait(600);
        // вибір застосовується, коли список втрачає фокус
        await s.move({ x: 960, y: 105 });
        await s.tap();
        await s.wait(2500);
      },
    },
    {
      say: 'Тепер усі панелі показують тільки її. Вибір записано в адресу, тож таким станом можна поділитися.',
      pause: 2500,
    },
    {
      say: 'Квантиль це список зі своїми значеннями. Переключимо його на медіану.',
      async run(s, page) {
        await s.click(page.getByRole('combobox').nth(2));
        await s.wait(800);
        await s.click(page.getByRole('option', { name: '0.5', exact: true }));
        await s.wait(3000);
      },
      pause: 2000,
    },
  ],
};
