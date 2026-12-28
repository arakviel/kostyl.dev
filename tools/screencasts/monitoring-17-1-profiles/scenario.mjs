import { login, profile, CPU, INUSE } from '../monitoring-17-common.mjs';

export default {
  title: 'Шукаємо повільний метод і витік',
  subtitle: 'CPU та жива пам’ять у Pyroscope',
  module: 'Моніторинг ASP.NET',
  forward: [3000],
  locale: 'en-US',
  timeout: 90000,
  // Перед записом: `docker compose up -d` і близько семи хвилин роботи.
  async setup(s, page) {
    await login(page);
    await page.goto(profile(CPU));
    await page.getByText('Reports.Slow').first().waitFor();
    await page.waitForTimeout(3000);
  },
  steps: [
    { say: 'Процесор зайнятий, але чим саме? Дивимось профіль.', title: true },
    {
      say: 'Майже весь процесорний час забирає метод звіту.',
      async run(s, page) {
        await s.move({ x: 250, y: 815 });
        await s.wait(2500);
      },
      pause: 2500,
    },
    {
      say: 'Нижче копіювання пам’яті: це рядок, який щоразу створюється наново.',
      async run(s) {
        await s.move({ x: 250, y: 880 });
        await s.wait(2500);
      },
      pause: 2500,
    },
    {
      say: 'Тепер жива пам’ять за останні дві хвилини. Більшість тримає формування сторінок пошуку: це наш кеш.',
      async run(s, page) {
        await page.goto(profile(INUSE, 'now-2m'));
        await page.getByText('Pages.Render').first().waitFor();
        await s.wait(3000);
      },
      pause: 3500,
    },
  ],
};
