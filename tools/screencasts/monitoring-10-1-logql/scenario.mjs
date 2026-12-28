import { GRAFANA, login, explore, tallEditor } from '../monitoring-10-common.mjs';

const query = (page, expr, from = 'now-5m') =>
  page.goto(explore('loki', { expr, queryType: 'range', editorMode: 'code' }, from));

export default {
  title: 'Пошук у логах з LogQL',
  subtitle: 'Від усіх записів до одного замовлення',
  module: 'Моніторинг ASP.NET',
  forward: [3000],
  locale: 'en-US',
  timeout: 60000,
  async setup(s, page) {
    await tallEditor(page);
    await login(page);
    await query(page, '{service_name="api"}');
    await page.waitForTimeout(8000);
  },
  steps: [
    { say: 'Знайдемо в логах магазину потрібне: від усіх записів до одного замовлення.', title: true },
    {
      say: 'Селектор за міткою повертає всі записи сервісу. Угорі видно, скільки з них помилок і попереджень.',
      pause: 2000,
    },
    {
      say: 'Рядковий фільтр залишає тільки відмови оплати.',
      async run(s, page) {
        await query(page, '{service_name="api"} |= "declined"');
        await s.wait(4000);
      },
      pause: 1500,
    },
    {
      say: 'За ідентифікатором кореляції бачимо обидва записи одного замовлення й нічого зайвого.',
      async run(s, page) {
        await query(page, '{service_name="api"} | correlation_id="demo-declined"', 'now-30m');
        await s.wait(4000);
      },
      pause: 2000,
    },
    {
      say: 'Парсер JSON перетворює рядок на поля. Залишаємо замовлення понад п’ять тисяч і переписуємо вигляд рядка.',
      speak: 'Парсер перетворює рядок на поля. Залишаємо замовлення понад п’ять тисяч і переписуємо вигляд рядка.',
      async run(s, page) {
        await query(page, '{service_name="api"} | json | Total > 5000 | line_format "{{.OrderId}}  {{.Total}}  {{._m}}"');
        await s.wait(4000);
      },
      pause: 2500,
    },
    {
      say: 'Ті самі логи можна порахувати: скільки записів кожного рівня було за пів хвилини.',
      async run(s, page) {
        await query(page, 'sum by (level) (count_over_time({service_name="api"}[30s]))');
        await s.wait(4000);
      },
      pause: 2500,
    },
  ],
};
