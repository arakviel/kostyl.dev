import { open, quiet, warm, file, lines, unspot, terminal, newTerminal, run, PS } from '../monitoring-06-common.mjs';

export default {
  title: 'Огляд демо-проєкту',
  subtitle: 'Дві копії магазину під навантаженням',
  module: 'Моніторинг ASP.NET',
  forward: [8089],
  locale: 'en-US',
  timeout: 90000,
  async setup(s) {
    await open(s);
    await quiet(s);
    await warm(s);
  },
  steps: [
    { say: 'Щоб навчитися запитам, потрібні дані. Розберемо проєкт, який їх створює.', title: true },
    {
      say: 'У compose.yaml дві копії магазину з одного образу. Перша справна.',
      speak: 'У файлі компоуз дві копії магазину з одного образу. Перша справна.',
      async run(s) {
        await file(s, 'compose.yaml');
        await lines(s, 'api1:', '127.0.0.1:5106:8080');
      },
    },
    {
      say: 'Друга з проблемами: вісім відсотків замовлень отримують 500, а п’ятнадцять відсотків читань повільні.',
      speak: 'Друга з проблемами: вісім відсотків замовлень отримують помилку, а п’ятнадцять відсотків читань повільні.',
      async run(s) {
        await lines(s, 'api2:', '127.0.0.1:5107:8080');
      },
    },
    {
      say: 'У Program.cs ці проблеми задані двома налаштуваннями.',
      speak: 'У файлі програм ці проблеми задані двома налаштуваннями.',
      async run(s) {
        await file(s, 'Program.cs');
        await lines(s, 'var errorRate', 'return new[]');
      },
    },
    {
      say: 'Prometheus збирає обидві копії кожні п’ять секунд.',
      speak: 'Прометеус збирає обидві копії кожні п’ять секунд.',
      async run(s) {
        await file(s, 'prometheus.yml');
        await lines(s, 'scrape_configs:', 'api2:9464');
      },
    },
    {
      say: 'load.cs ділить навантаження між копіями: товари читають удвічі частіше, ніж роблять замовлення.',
      speak: 'Скрипт ділить навантаження між копіями: товари читають удвічі частіше, ніж роблять замовлення.',
      async run(s) {
        await file(s, 'load.cs');
        await lines(s, 'for (var sent', ': (Task)http.GetAsync');
      },
    },
    {
      say: 'Запускаємо сервіси, а потім навантаження на пів години. Дані почнуть накопичуватися.',
      async run(s) {
        await unspot(s);
        await newTerminal(s);
        await run(s, 'docker compose up -d --build', 14000);
        await run(s, PS, 2500);
        await run(s, 'dotnet run load.cs 20 1800', 6000);
      },
      pause: 2000,
    },
  ],
};
