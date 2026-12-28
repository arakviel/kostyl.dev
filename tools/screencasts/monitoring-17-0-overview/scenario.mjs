import { open, quiet, file, lines, unspot, newTerminal, run, terminal } from '../monitoring-17-common.mjs';

export default {
  title: 'Огляд демо-проєкту',
  subtitle: 'Магазин із двома помилками та профайлер',
  module: 'Моніторинг ASP.NET',
  forward: [8089],
  locale: 'en-US',
  timeout: 90000,
  async setup(s) {
    await open(s);
    await quiet(s);
    await file(s, 'compose.yaml');
    await s.wait(8000);
    await s.command('Notifications: Clear All Notifications');
    await s.command('View: Close All Editors');
    await newTerminal(s);
    await terminal(s, 'docker compose down -v >/dev/null 2>&1; docker compose build >/dev/null 2>&1', 300000);
    await s.command('Terminal: Kill All Terminals');
  },
  steps: [
    { say: 'Розберемо проєкт: у магазині сховані повільний звіт і витік пам’яті.', title: true },
    {
      say: 'Звіт шукає кожен товар перебором і склеює рядки по одному.',
      async run(s) {
        await file(s, 'Shop/Reports.cs');
        await lines(s, 'public static string Slow', 'return report;');
      },
    },
    {
      say: 'А пошук кладе кожну нову сторінку в кеш, з якого нічого не видаляється.',
      async run(s) {
        await file(s, 'Shop/Program.cs');
        await lines(s, 'var pages = new ConcurrentDictionary', 'pages.GetOrAdd(q, Pages.Render);');
      },
    },
    {
      say: 'Профайлер підключається змінними середовища: код застосунку для цього не міняється.',
      async run(s) {
        await file(s, 'Shop/Dockerfile');
        await lines(s, 'ENV CORECLR_ENABLE_PROFILING=1', 'LD_LIBRARY_PATH=/pyroscope');
      },
      pause: 2500,
    },
    {
      say: 'Запускаємо стек. Навантаження стартує разом із ним.',
      async run(s) {
        await unspot(s);
        await newTerminal(s);
        await run(s, 'docker compose up -d', 90000);
      },
      pause: 2500,
    },
  ],
};
