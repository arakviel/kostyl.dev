import { open, quiet, file, lines, unspot, newTerminal, run, PS } from '../monitoring-02-common.mjs';

export default {
  title: 'Health check у Docker',
  subtitle: 'Стан unhealthy і порядок запуску',
  module: 'Моніторинг ASP.NET',
  forward: [8089],
  locale: 'en-US',
  timeout: 60000,
  async setup(s) {
    await open(s);
    await quiet(s);
  },
  steps: [
    { say: 'Docker теж уміє перевіряти контейнер. Подивимось, що він робить з результатом.', speak: 'Докер теж уміє перевіряти контейнер. Подивимось, що він робить з результатом.', title: true },
    {
      say: 'У compose.yaml перевірка це команда: curl викликає readiness кожні п’ять секунд.',
      speak: 'У файлі компоуз перевірка це команда: курл викликає адресу готовності кожні п’ять секунд.',
      async run(s) {
        await file(s, 'compose.yaml');
        await lines(s, 'healthcheck:', 'start_period');
      },
      pause: 1500,
    },
    {
      say: 'Curl в образі ASP.NET немає, тому Dockerfile його встановлює.',
      speak: 'Курла в образі дот нет немає, тому докерфайл його встановлює.',
      async run(s) {
        await file(s, 'Dockerfile');
        await lines(s, 'FROM mcr.microsoft.com/dotnet/aspnet', 'RUN apt-get');
      },
    },
    {
      say: 'Зараз усі контейнери healthy.',
      speak: 'Зараз усі контейнери в стані хелсі.',
      async run(s) {
        await unspot(s);
        await newTerminal(s);
        await run(s, PS, 2000);
      },
      pause: 1000,
    },
    {
      say: 'Зупинимо базу й зачекаємо на три невдалі перевірки.',
      async run(s) {
        await run(s, 'docker compose stop db && sleep 20', 23000);
      },
    },
    {
      say: 'Обидві копії тепер unhealthy, але продовжують працювати.',
      speak: 'Обидві копії тепер анхелсі, але продовжують працювати.',
      async run(s) {
        await run(s, PS, 2000);
      },
      pause: 1500,
    },
    {
      say: 'Кількість перезапусків нуль. Docker лише позначає контейнер і не перезапускає його.',
      speak: 'Кількість перезапусків нуль. Докер лише позначає контейнер і не перезапускає його.',
      async run(s) {
        await run(s, "docker inspect -f '{{.RestartCount}}' health-demo-api1-1", 2000);
      },
      pause: 1500,
    },
    {
      say: 'Де цей стан справді діє, так це в depends_on: Compose запускає API лише після того, як база й кеш стали healthy.',
      speak: 'Де цей стан справді діє, так це в залежностях: компоуз запускає а пі ай лише після того, як база й кеш стали здоровими.',
      async run(s) {
        await run(s, 'docker compose start db', 4000);
        await s.command('View: Toggle Maximized Panel');
        await file(s, 'compose.yaml');
        await lines(s, 'depends_on:', 'healthcheck:');
      },
      pause: 2000,
    },
  ],
};
