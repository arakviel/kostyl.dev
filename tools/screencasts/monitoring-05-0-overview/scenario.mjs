import { open, quiet, warm, file, lines, unspot, terminal, newTerminal, run, PS } from '../monitoring-05-common.mjs';

export default {
  title: 'Огляд демо-проєкту',
  subtitle: 'Магазин і Prometheus поруч',
  module: 'Моніторинг ASP.NET',
  forward: [8089],
  locale: 'en-US',
  timeout: 90000,
  async setup(s) {
    await open(s);
    await quiet(s);
    await warm(s);
    await newTerminal(s);
    await terminal(s, 'docker compose down >/dev/null 2>&1', 6000);
    await s.command('Terminal: Kill All Terminals');
  },
  steps: [
    { say: 'Розберемо проєкт: магазин із власними метриками та Prometheus, який їх збирає.', speak: 'Розберемо проєкт: магазин із власними метриками та прометеус, який їх збирає.', title: true },
    {
      say: 'У папці Shop код застосунку і Dockerfile, у папці prometheus його налаштування. load.cs створює навантаження.',
      speak: 'У папці шоп код застосунку, в іншій папці налаштування прометеуса. Окремий скрипт створює навантаження.',
      async run(s, page) {
        await s.click(page.locator('.explorer-viewlet .monaco-list-row').filter({ hasText: /^Shop$/ }));
        await s.spot(page.locator('.part.sidebar'), 0);
      },
    },
    {
      say: 'У compose.yaml два сервіси. API слухає два порти, але назовні відкритий лише один.',
      speak: 'У файлі компоуз два сервіси. Застосунок слухає два порти, але назовні відкритий лише один.',
      async run(s) {
        await file(s, 'compose.yaml');
        await lines(s, 'api:', '127.0.0.1:5105:8080');
      },
    },
    {
      say: 'Другий сервіс Prometheus. Він запускається після API.',
      speak: 'Другий сервіс прометеус. Він запускається після застосунку.',
      async run(s) {
        await lines(s, 'prometheus:', '- api');
      },
    },
    {
      say: 'Налаштування Prometheus: одна задача shop, яка ходить на порт 9464.',
      speak: 'У налаштуваннях одна задача, яка ходить на окремий порт метрик.',
      async run(s) {
        await file(s, 'prometheus.yml');
        await lines(s, 'scrape_configs:', 'api:9464');
      },
    },
    {
      say: 'Запускаємо все й перевіряємо стан сервісів.',
      async run(s) {
        await unspot(s);
        await newTerminal(s);
        await run(s, 'docker compose up -d --build', 14000);
        await run(s, PS, 3000);
      },
      pause: 2000,
    },
  ],
};
