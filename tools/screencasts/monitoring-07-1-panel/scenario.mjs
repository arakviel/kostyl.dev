import { GRAFANA, login, tallEditor, RPS } from '../monitoring-07-common.mjs';

export default {
  title: 'Перша панель',
  subtitle: 'Від запиту до графіка',
  module: 'Моніторинг ASP.NET',
  forward: [3000],
  locale: 'en-US',
  timeout: 60000,
  async setup(s, page) {
    await tallEditor(page);
    await login(page);
    await page.goto(`${GRAFANA}/connections/datasources`);
    await page.getByText('http://prometheus:9090').waitFor();
    // банер про Advisor з'являється пізніше й зсуває картку з-під підсвічування
    await page.getByText('Try the new Advisor').waitFor({ timeout: 15000 }).catch(() => {});
    await page.waitForTimeout(2000);
  },
  steps: [
    { say: 'Створимо в Grafana першу панель: кількість запитів за секунду.', speak: 'Створимо в графані першу панель: кількість запитів за секунду.', title: true },
    {
      say: 'Джерело даних Prometheus уже додане з файла, і воно основне.',
      speak: 'Джерело даних уже додане з файла, і воно основне.',
      async run(s, page) {
        await s.spot(page.getByText('http://prometheus:9090'), 0);
      },
      pause: 1500,
    },
    {
      say: 'Створюємо новий дашборд, додаємо панель і відкриваємо налаштування візуалізації.',
      async run(s, page) {
        await s.spot(null);
        await page.goto(`${GRAFANA}/dashboard/new?from=now-5m&to=now`);
        await s.wait(3000);
        // кнопка з великим плюсом не має власних розмірів, тому цілимось під підписом
        const hint = await page.getByText('Drag or click to add a panel').boundingBox();
        await s.move({ x: hint.x + hint.width / 2, y: hint.y + 66 });
        await s.tap();
        await s.wait(1500);
        await s.click(page.getByRole('button', { name: 'Configure visualization' }));
        await s.wait(2500);
      },
    },
    {
      say: 'У запиті вмикаємо режим Code і вставляємо PromQL.',
      speak: 'У запиті вмикаємо текстовий режим і вставляємо запит.',
      async run(s, page) {
        await s.click(page.getByTestId('data-testid radio-button-option code'));
        await s.wait(1500);
        await s.click(page.locator('.monaco-editor').first());
        await page.keyboard.type(RPS, { delay: 15 });
        await page.keyboard.press('Escape');
        await s.click(page.getByRole('button', { name: 'Run queries' }));
        await s.wait(2000);
      },
      pause: 1500,
    },
    {
      say: 'Серед візуалізацій вибираємо Time series.',
      speak: 'Серед візуалізацій вибираємо графік у часі.',
      async run(s, page) {
        await s.click(page.getByText('All visualizations', { exact: true }));
        await s.wait(1000);
        await s.click(page.getByText('Time series', { exact: true }).first());
        await s.wait(2000);
      },
    },
    {
      say: 'Даємо панелі назву.',
      async run(s, page) {
        const title = await page.locator('input[value="New panel"]').elementHandle();
        await title.click();
        await title.fill('');
        await page.keyboard.type('Запити за секунду', { delay: 60 });
        await page.keyboard.press('Tab');
        await s.wait(1000);
      },
    },
    {
      say: 'І одиницю виміру: запити за секунду. Тепер вісь читається без здогадок.',
      async run(s, page) {
        const unit = page.locator('[data-testid*="Standard options Unit"]').first();
        await unit.scrollIntoViewIfNeeded();
        await s.click(unit.locator('input').first());
        await page.keyboard.type('requests/sec', { delay: 50 });
        await s.wait(800);
        await s.click(page.getByText('Throughput / requests/sec (rps)'));
        await s.wait(2000);
      },
      pause: 1500,
    },
    {
      say: 'Повертаємось на дашборд: панель готова.',
      async run(s, page) {
        await s.click(page.getByRole('button', { name: 'Back', exact: true }).filter({ hasText: 'Back' }).last());
        await s.wait(3000);
      },
      pause: 2000,
    },
  ],
};
