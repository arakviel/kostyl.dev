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
  },
  steps: [
    { say: 'Два прогони одного тесту: ліворуч пул із п’яти з’єднань, праворуч із двадцяти.', title: true },
    {
      say: 'Частота запитів росте. У першому прогоні вона впирається в стелю, у другому доходить до плану.',
      async run(s) {
        await s.move({ x: 450, y: 230 });
        await s.wait(2500);
      },
      pause: 2500,
    },
    {
      say: 'Час відповіді в першому прогоні злітає до двох секунд. Це межа очікування з’єднання.',
      async run(s) {
        await s.move({ x: 1400, y: 230 });
        await s.wait(2500);
      },
      pause: 2500,
    },
    {
      say: 'Причину видно тут: усі з’єднання зайняті, а в черзі чекають сотні запитів.',
      async run(s) {
        await s.move({ x: 450, y: 530 });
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
