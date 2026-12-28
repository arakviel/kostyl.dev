import { login, tallEditor, explore } from '../monitoring-12-common.mjs';

const P95 = 'histogram_quantile(0.95, sum by (le) (rate(traces_spanmetrics_latency_bucket{service="shop", span_name="POST /orders"}[1m])))';

export default {
  title: 'Від графіка до траси й логів',
  subtitle: 'Три сигнали без копіювання ідентифікаторів',
  module: 'Моніторинг ASP.NET',
  forward: [3000],
  locale: 'en-US',
  timeout: 60000,
  async setup(s, page) {
    await tallEditor(page);
    await login(page);
    await page.goto(explore('prometheus', 'prometheus', { range: true, editorMode: 'code', exemplar: true, expr: P95 }));
    await page.getByTestId('data-testid Exemplar marker').first().waitFor();
    await page.waitForTimeout(3000);
  },
  steps: [
    { say: 'Пройдемо весь шлях: від повільної точки на графіку до рядка в лозі.', title: true },
    {
      say: 'Графік тривалості замовлень, порахований із трас. Ромби — це конкретні запити, вгорі найповільніші.',
      async run(s, page) {
        await s.wait(1000);
      },
      pause: 2000,
    },
    {
      say: 'Наводимо на один із верхніх: значення, ідентифікатор траси та посилання в Tempo.',
      speak: 'Наводимо на один із верхніх: значення, ідентифікатор траси та посилання в темпо.',
      async run(s, page) {
        const markers = page.getByTestId('data-testid Exemplar marker');
        // ромби біля верхнього краю — найповільніші запити
        const boxes = [];
        for (const marker of await markers.all()) boxes.push(await marker.boundingBox());
        const top = Math.min(...boxes.map((b) => b.y));
        const slow = boxes.filter((b) => b.y < top + 4);
        const box = slow[Math.floor(slow.length / 2)];
        await s.move({ x: box.x + box.width / 2, y: box.y + box.height / 2 });
        await s.wait(1500);
      },
      pause: 1500,
    },
    {
      say: 'Переходимо до траси цього запиту.',
      async run(s, page) {
        await s.click(page.getByText('Query with Tempo'));
        await s.wait(4000);
      },
      pause: 2000,
    },
    {
      say: 'Звідси кнопка Related logs відкриває поруч логи з тим самим ідентифікатором.',
      speak: 'Звідси одна кнопка відкриває поруч логи з тим самим ідентифікатором.',
      async run(s, page) {
        await s.click(page.getByText('Related logs').first());
        await s.wait(4000);
      },
      pause: 3000,
    },
  ],
};
