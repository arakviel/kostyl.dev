import { open, quiet, warm, file, lines, unspot, terminal, newTerminal, run } from '../monitoring-05-common.mjs';

export default {
  title: 'Підключаємо OpenTelemetry',
  subtitle: 'Кілька рядків до сторінки /metrics',
  module: 'Моніторинг ASP.NET',
  forward: [8089],
  locale: 'en-US',
  timeout: 90000,
  async setup(s) {
    await open(s);
    await quiet(s);
    await warm(s);
    await newTerminal(s);
    await terminal(s, 'docker compose up -d >/dev/null 2>&1; dotnet build load.cs >/dev/null', 12000);
    await terminal(s, '(dotnet run load.cs 20 60 >/dev/null 2>&1 &)', 2000);
    await s.command('Terminal: Kill All Terminals');
    await file(s, 'Shop.csproj');
  },
  steps: [
    { say: 'Тепер подивимось, що треба додати в застосунок, щоб Prometheus його бачив.', speak: 'Тепер подивимось, що треба додати в застосунок, щоб прометеус його бачив.', title: true },
    {
      say: 'Чотири пакети OpenTelemetry. Експортер Prometheus поки що має статус beta.',
      speak: 'Чотири пакети опен телеметрі. Експортер для прометеуса поки що має статус бета.',
      async run(s) {
        await lines(s, '<ItemGroup>', '</ItemGroup>');
      },
    },
    {
      say: 'У Program.cs називаємо сервіс і вмикаємо метрики ASP.NET Core та середовища виконання.',
      speak: 'У файлі програм називаємо сервіс і вмикаємо метрики веб застосунку та середовища виконання.',
      async run(s) {
        await file(s, 'Program.cs');
        await lines(s, 'AddOpenTelemetry()', 'AddRuntimeInstrumentation()');
      },
    },
    {
      say: 'AddMeter підключає власні метрики магазину за іменем. А AddPrometheusExporter готує їх до видачі.',
      speak: 'Окремий рядок підключає власні метрики магазину за іменем. Експортер готує все до видачі.',
      async run(s) {
        await lines(s, 'AddMeter(', 'AddPrometheusExporter()');
      },
    },
    {
      say: 'Сторінка /metrics відповідає лише на порту метрик. Перевіряється порт з’єднання.',
      speak: 'Сторінка метрик відповідає лише на своєму порту. Перевіряється саме порт з’єднання.',
      async run(s) {
        await lines(s, 'UseOpenTelemetryPrometheusScrapingEndpoint', 'LocalPort == metricsPort');
      },
    },
    {
      say: 'Зовні, на порту API, сторінки метрик немає: відповідь 404.',
      speak: 'Зовні, на порту застосунку, сторінки метрик немає: відповідь чотириста чотири.',
      async run(s) {
        await unspot(s);
        await newTerminal(s);
        await run(s, 'curl -i localhost:5105/metrics', 3000);
      },
      pause: 1500,
    },
    {
      say: 'А зсередини мережі Compose вона є. Виберемо рядки магазину: крапки стали підкресленнями, лічильники отримали суфікс total.',
      speak: 'А зсередини мережі вона є. Виберемо рядки магазину: крапки стали підкресленнями, а лічильники отримали суфікс тотал.',
      async run(s) {
        await run(s, "docker compose exec prometheus wget -qO- http://api:9464/metrics | grep -E '^shop_(orders|queue)' | sed 's/otel_scope_name=\"Shop.Orders\",*//; s/{}//'", 4000);
      },
      pause: 2500,
    },
  ],
};
