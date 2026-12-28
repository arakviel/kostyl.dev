import fs from 'node:fs';
import { GRAFANA, login, tallEditor, P95 } from '../monitoring-07-common.mjs';
import { explore } from '../monitoring-01-common.mjs';

const dashboard = JSON.parse(fs.readFileSync(new URL('../../../samples/aspnet/monitoring/07-grafana/grafana/shop-api.json', import.meta.url)));
const panel = (page, n) => page.locator(`[data-viz-panel-key="panel-${n}"]`);

export default {
  title: 'Дашборд і Explore',
  subtitle: 'Чотири панелі, які відповідають на головні питання',
  module: 'Моніторинг ASP.NET',
  forward: [3000],
  locale: 'en-US',
  timeout: 60000,
  async setup(s, page) {
    await tallEditor(page);
    await login(page);
    await page.request.post(`${GRAFANA}/api/dashboards/db`, { data: { dashboard: { ...dashboard, id: null }, overwrite: true } });
    await page.goto(`${GRAFANA}/d/shop-api?from=now-5m&to=now`);
    await panel(page, 4).waitFor();
    await page.waitForTimeout(5000);
  },
  steps: [
    { say: 'Ось готовий дашборд API: чотири панелі, які відповідають на головні питання про сервіс.', speak: 'Ось готовий дашборд сервісу: чотири панелі, які відповідають на головні питання про нього.', title: true },
    {
      say: 'Перше: скільки запитів. Читання товарів удвічі частіші за замовлення.',
      async run(s, page) {
        await s.spot(panel(page, 1), 0);
      },
      pause: 1500,
    },
    {
      say: 'Друге: чи є помилки. Колір змінюється за порогами: понад один відсоток уже помаранчевий.',
      async run(s, page) {
        await s.spot(panel(page, 2), 0);
      },
      pause: 1500,
    },
    {
      say: 'Третє: скільки з’єднань відкрито до API.',
      speak: 'Третє: скільки з’єднань відкрито до сервісу.',
      async run(s, page) {
        await s.spot(panel(page, 3), 0);
      },
      pause: 1500,
    },
    {
      say: 'Четверте: затримка. Перцентиль дев’яносто п’ять для товарів понад пів секунди.',
      async run(s, page) {
        await s.spot(panel(page, 4), 0);
      },
      pause: 2000,
    },
    {
      say: 'Для разового розслідування є Explore: той самий запит без дашборду.',
      speak: 'Для разового розслідування є окремий редактор запитів без дашборду.',
      async run(s, page) {
        await s.spot(null);
        await page.goto(explore('prometheus', { expr: P95, range: true, editorMode: 'code' }, 'now-5m'));
        await s.wait(4000);
      },
      pause: 3000,
    },
  ],
};
