// Курсор ставиться на момент найдовшої черги в першому прогоні, щоб підказка показувала саме його.
let peak;
async function atPeak(s, page, panel) {
  const box = await page.locator('.u-over').nth(panel).boundingBox();
  const share = (peak - (Date.now() / 1000 - 600)) / 600;
  await s.move({ x: box.x + share * box.width, y: box.y + box.height / 2 });
}

const DASHBOARD = 'http://localhost:3000/d/load?from=now-10m&to=now&kiosk';

export default {
  title: 'Знаходимо вузьке місце',
  subtitle: 'Той самий тест з пулом 5 і 20',
  module: 'Моніторинг ASP.NET',
  forward: [3000],
  locale: 'en-US',
  timeout: 90000,
  // Перед записом: `docker compose up -d`, load.js з пулом 5, потім `POOL_SIZE=20 docker compose up -d shop`
  // і load.js ще раз (див. лекцію).
  async setup(s, page) {
    await page.goto('http://localhost:3000/login');
    await page.locator('input[name="user"]').fill('admin');
    await page.locator('input[name="password"]').fill('admin');
    await page.getByRole('button', { name: 'Log in' }).click();
    await page.getByRole('button', { name: 'Skip' }).click();
    await page.goto(DASHBOARD);
    await page.getByText('Запитів за секунду').waitFor();
    await page.waitForTimeout(4000);
    const now = Math.floor(Date.now() / 1000);
    const query = new URLSearchParams({
      query: 'sum(db_client_connection_npgsql_pending_requests)', start: String(now - 600), end: String(now), step: '5',
    });
    const reply = await page.request.get(`http://localhost:3000/api/datasources/proxy/uid/prometheus/api/v1/query_range?${query}`);
    const points = (await reply.json()).data.result[0].values;
    const max = Math.max(...points.map(([, value]) => Number(value)));
    const top = points.filter(([, value]) => Number(value) >= max * 0.95);
    peak = top[Math.floor(top.length / 2)][0];
  },
  steps: [
    { say: 'Два прогони одного тесту: ліворуч пул із п’яти з’єднань, праворуч із двадцяти.', title: true },
    {
      say: 'Частота запитів росте. У першому прогоні вона впирається в стелю, у другому доходить до плану.',
      async run(s, page) {
        await atPeak(s, page, 0);
        await s.wait(2500);
      },
      pause: 2500,
    },
    {
      say: 'Час відповіді в першому прогоні злітає до двох секунд. Це межа очікування з’єднання.',
      async run(s, page) {
        await atPeak(s, page, 1);
        await s.wait(2500);
      },
      pause: 2500,
    },
    {
      say: 'Причину видно тут: усі з’єднання зайняті, а в черзі чекають сотні запитів.',
      async run(s, page) {
        await atPeak(s, page, 2);
        await s.wait(2500);
      },
      pause: 3000,
    },
    {
      say: 'Процесор при цьому майже вільний. Без навантажувального тесту це з’ясувалося б у день розпродажу.',
      async run(s, page) {
        await page.mouse.wheel(0, 600);
        await s.wait(1500);
        await s.move({ x: 450, y: 650 });
        await s.wait(2000);
      },
      pause: 3000,
    },
  ],
};
