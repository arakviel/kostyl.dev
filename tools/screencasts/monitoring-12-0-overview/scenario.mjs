import { open, quiet, file, lines, unspot, newTerminal, run, terminal } from '../monitoring-12-common.mjs';

export default {
  title: 'Огляд демо-проєкту',
  subtitle: 'Tempo, Loki, Prometheus і Grafana',
  module: 'Моніторинг ASP.NET',
  forward: [8089],
  locale: 'en-US',
  timeout: 90000,
  async setup(s) {
    await open(s);
    await quiet(s);
    await file(s, 'tempo/tempo.yaml');
    await s.wait(8000);
    await s.command('Notifications: Clear All Notifications');
    await s.command('View: Close All Editors');
    await newTerminal(s);
    await terminal(s, 'docker compose down >/dev/null 2>&1', 10000);
    await s.command('Terminal: Kill All Terminals');
  },
  steps: [
    { say: 'Розберемо проєкт: той самий магазин з платежами, але траси тепер зберігаються.', title: true },
    {
      say: 'У файлі Compose вісім сервісів. Застосунки відправляють траси в Tempo.',
      speak: 'У файлі компоуз вісім сервісів. Застосунки відправляють траси в темпо.',
      async run(s) {
        await file(s, 'compose.yaml');
        await lines(s, 'x-otel:', 'http://tempo:4317');
      },
    },
    {
      say: 'Конфігурація Tempo: чим приймати, куди складати і скільки зберігати.',
      speak: 'Конфігурація темпо: чим приймати, куди складати і скільки зберігати.',
      async run(s) {
        await file(s, 'tempo/tempo.yaml');
        await lines(s, 'distributor:', 'block_retention: 72h');
      },
    },
    {
      say: 'Нижче генератор метрик: з потоку трас він рахує графіки й граф сервісів для Prometheus.',
      speak: 'Нижче генератор метрик: з потоку трас він рахує графіки й граф сервісів для прометеуса.',
      async run(s) {
        await lines(s, 'metrics_generator:', 'service-graphs');
      },
    },
    {
      say: 'Grafana отримує три джерела з файла, разом із переходами між трасами, логами та метриками.',
      speak: 'Графана отримує три джерела з файла, разом із переходами між трасами, логами та метриками.',
      async run(s) {
        await file(s, 'grafana/provisioning/datasources/datasources.yml');
        await lines(s, 'tracesToLogsV2:', 'serviceMap:');
      },
    },
    {
      say: 'Запускаємо стек і потік замовлень.',
      async run(s) {
        await unspot(s);
        await newTerminal(s);
        await run(s, 'docker compose up -d --build', 25000);
        await run(s, 'dotnet run load.cs 3 60', 8000);
      },
      pause: 2000,
    },
  ],
};
