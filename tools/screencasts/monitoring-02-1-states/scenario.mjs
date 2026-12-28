import { open, quiet, newTerminal, run, HEALTH, inside } from '../monitoring-02-common.mjs';

export default {
  title: 'Три стани перевірки',
  subtitle: 'Healthy, Degraded, Unhealthy',
  module: 'Моніторинг ASP.NET',
  forward: [8089],
  locale: 'en-US',
  timeout: 60000,
  async setup(s) {
    await open(s);
    await quiet(s);
    await newTerminal(s);
  },
  steps: [
    { say: 'Подивимось, як відповідає health check, коли залежності зникають одна за одною.', speak: 'Подивимось, як відповідає хелс чек, коли залежності зникають одна за одною.', title: true },
    {
      say: 'Усе працює: стан Healthy, код 200, усі три перевірки зелені.',
      speak: 'Усе працює: стан хелсі, код двісті, усі три перевірки пройдені.',
      async run(s) {
        await run(s, HEALTH);
      },
      pause: 1500,
    },
    {
      say: 'Зупинимо кеш.',
      async run(s) {
        await run(s, 'docker compose stop cache', 3000);
      },
    },
    {
      say: 'Тепер стан Degraded, але код досі 200. Копія працює гірше, проте запити приймає.',
      speak: 'Тепер стан деґрейдед, але код досі двісті. Копія працює гірше, проте запити приймає.',
      async run(s) {
        await run(s, HEALTH);
      },
      pause: 1500,
    },
    {
      say: 'Справді: список товарів віддається, тільки тепер з бази, а не з кешу.',
      async run(s) {
        await run(s, 'curl localhost:5090/products');
      },
      pause: 1500,
    },
    {
      say: 'Повернемо кеш і зупинимо базу даних.',
      async run(s) {
        await run(s, 'docker compose start cache && docker compose stop db', 8000);
      },
    },
    {
      say: 'Балансувальник уже прибрав обидві копії, тому запитаємо одну з них зсередини контейнера.',
      async run(s) {
        await run(s, inside('api1', '/health'), 3000);
      },
    },
    {
      say: 'Стан Unhealthy і код 503. Звіт показує причину: не пройшла перевірка database.',
      speak: 'Стан анхелсі і код п’ятсот три. Звіт показує причину: не пройшла перевірка бази.',
      pause: 1500,
    },
    {
      say: 'А liveness тієї самої копії відповідає 200: процес справний, і перезапускати його не треба.',
      speak: 'А лайвнес тієї самої копії відповідає двісті: процес справний, і перезапускати його не треба.',
      async run(s) {
        await run(s, inside('api1', '/health/live'), 2500);
      },
      pause: 1500,
    },
    {
      say: 'Повертаємо базу. Копії знову стануть готовими самі.',
      async run(s) {
        await run(s, 'docker compose start db', 6000);
        await run(s, HEALTH);
      },
      pause: 1500,
    },
  ],
};
