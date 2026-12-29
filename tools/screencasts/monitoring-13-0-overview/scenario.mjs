import { open, quiet, file, lines, unspot, newTerminal, run, terminal } from '../monitoring-13-common.mjs';

export default {
  title: 'Огляд демо-проєкту',
  subtitle: 'Весь стек в одному Compose',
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
    await terminal(s, 'docker compose down >/dev/null 2>&1', 10000);
    await s.command('Terminal: Kill All Terminals');
  },
  steps: [
    { say: 'Розберемо проєкт: два сервіси, база та весь стек моніторингу в одному файлі.', title: true },
    {
      say: 'Назовні відкриті тільки магазин і Grafana. Усе інше живе у внутрішній мережі.',
      speak: 'Назовні відкриті тільки магазин і графана. Усе інше живе у внутрішній мережі.',
      async run(s) {
        await file(s, 'compose.yaml');
        await lines(s, '# Звідси є порти на машину', 'internal: true');
      },
    },
    {
      say: 'Магазин чекає, доки база й платежі пройдуть перевірку стану.',
      async run(s) {
        await lines(s, 'healthcheck:', 'condition: service_healthy');
      },
    },
    {
      say: 'Паролі беруться з файла оточення. У репозиторії лежить лише приклад.',
      async run(s) {
        await file(s, '.env.example');
      },
      pause: 1500,
    },
    {
      say: 'Дашборд і джерела даних описані файлами, тому Grafana стартує вже налаштованою.',
      speak: 'Дашборд і джерела даних описані файлами, тому графана стартує вже налаштованою.',
      async run(s) {
        await file(s, 'grafana/provisioning/dashboards/shop.yml');
      },
      pause: 1500,
    },
    {
      say: 'У платіжному сервісі є перемикач несправності: платежі понад заданий поріг не проходять.',
      async run(s) {
        await file(s, 'Payment/Program.cs');
        await lines(s, 'var slowAbove', 'var slowAbove');
      },
      pause: 1500,
    },
    {
      say: 'Піднімаємо все й перевіряємо стан сервісів.',
      async run(s) {
        await unspot(s);
        await newTerminal(s);
        await run(s, 'docker compose up -d --build', 40000);
        await run(s, "docker compose ps --format '{{.Service}}: {{.Status}}'", 4000);
      },
      pause: 2500,
    },
  ],
};
