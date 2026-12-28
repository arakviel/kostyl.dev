import { GRAFANA, login, explore } from '../monitoring-01-common.mjs';

export default {
  title: 'Три сигнали в Grafana',
  subtitle: 'Де шукати метрики, логи та трейси',
  module: 'Моніторинг ASP.NET',
  forward: [3000],
  locale: 'en-US',
  timeout: 40000,
  async setup(s, page) {
    await page.addInitScript(() => localStorage.setItem('grafana.navigation.docked', 'false'));
    await page.goto(`${GRAFANA}/login`);
    await page.getByLabel('Email or username').waitFor();
  },
  steps: [
    { say: 'Той самий магазин, але тепер дивимось на нього через Grafana.', speak: 'Той самий магазин, але тепер дивимось на нього через графану.', title: true },
    {
      say: 'Grafana відкривається на порту 3000. Логін і пароль для локального демо: admin та admin.',
      speak: 'Графана відкривається на порту три тисячі. Логін і пароль для локального демо: адмін та адмін.',
      async run(s, page) {
        await s.type(page.getByLabel('Email or username'), 'admin');
        await s.type(page.locator('input[name=password]'), 'admin');
        await s.click(page.getByRole('button', { name: 'Log in' }));
      },
    },
    {
      say: 'Grafana пропонує змінити пароль. Для локального демо натискаємо Skip.',
      speak: 'Графана пропонує змінити пароль. Для локального демо натискаємо скіп.',
      async run(s, page) {
        await s.click(page.getByText('Skip', { exact: true }));
        await s.wait(2000);
      },
    },
    {
      say: 'Перший сигнал, метрики. Відкриємо дашборд магазину.',
      async run(s, page) {
        await s.click(page.getByRole('button', { name: 'Main menu' }));
        await s.click(page.getByRole('link', { name: 'Dashboards' }).first());
        await s.click(page.getByRole('link', { name: /Shop:/ }));
        await s.wait(3000);
      },
    },
    {
      say: 'Метрика це число, виміряне в часі. Перший графік показує, скільки запитів за секунду обробляє сервіс.',
      async run(s, page) {
        await s.spot(page.locator('[data-viz-panel-key="panel-1"]'), 0);
      },
    },
    {
      say: 'Другий показує p95: 95 відсотків запитів виконуються швидше за це значення.',
      speak: 'Другий показує пе дев’яносто п’ять: дев’яносто п’ять відсотків запитів виконуються швидше за це значення.',
      async run(s, page) {
        await s.spot(page.locator('[data-viz-panel-key="panel-2"]'), 0);
      },
    },
    {
      say: 'Третій показує частку запитів, які завершилися помилкою сервера.',
      async run(s, page) {
        await s.spot(page.locator('[data-viz-panel-key="panel-3"]'), 0);
      },
    },
    {
      say: 'Другий сигнал, логи. Вони зберігаються в Loki, а шукаємо їх у розділі Explore.',
      speak: 'Другий сигнал, логи. Вони зберігаються в локі, а шукаємо їх у розділі експлор.',
      async run(s, page) {
        await s.spot(null);
        await page.goto(explore('loki', { expr: '{service_name="shop"}', queryType: 'range', editorMode: 'code' }));
        await s.wait(3500);
        await s.scrollBy(0);
      },
    },
    {
      say: 'Це ті самі повідомлення, що й у консолі, але тепер їх можна фільтрувати й шукати за полями.',
      async run(s, page) {
        await s.click(page.getByText('Checkout processed').first());
      },
      pause: 1500,
    },
    {
      say: 'Третій сигнал, трейси. Їх зберігає Tempo.',
      speak: 'Третій сигнал, трейси. Їх зберігає темпо.',
      async run(s, page) {
        await page.goto(explore('tempo', { queryType: 'traceql', query: '{resource.service.name="shop" && duration>300ms}', limit: 20 }));
        await s.wait(3500);
      },
    },
    {
      say: 'Трейс це шлях одного запиту. Тут запити, довші за 300 мілісекунд. Відкриємо один.',
      speak: 'Трейс це шлях одного запиту. Тут запити, довші за триста мілісекунд. Відкриємо один.',
      async run(s, page) {
        await s.click(page.locator('[role="table"] a, [role="row"] a').first());
        await s.wait(3000);
        await s.click(page.getByRole('button', { name: 'Show more items' }).first());
        await s.click(page.getByRole('button', { name: 'Close split pane' }).filter({ visible: true }).first());
        await s.wait(1500);
      },
    },
    {
      say: 'Кожна смужка це span, окрема операція: сам HTTP-запит і звернення до бази даних.',
      speak: 'Кожна смужка це спен, окрема операція: сам ейч ті ті пі запит і звернення до бази даних.',
      async run(s, page) {
        await page.getByRole('switch', { name: /^postgresql/ }).nth(6).scrollIntoViewIfNeeded();
        await s.page.mouse.move(720, 500);
        await s.page.mouse.wheel(0, 150);
      },
      pause: 2000,
    },
    { say: 'Далі використаємо всі три сигнали разом, щоб знайти причину скарг.' },
  ],
};
