import { open, quiet, file, lines, unspot, newTerminal, run, terminal } from '../monitoring-16-common.mjs';

export default {
  title: 'Огляд демо-проєкту',
  subtitle: 'Магазин із тісним пулом з’єднань і k6',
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
    await terminal(s, 'docker compose down -v >/dev/null 2>&1; docker compose up -d --build >/dev/null 2>&1', 120000);
    await s.command('Terminal: Kill All Terminals');
  },
  steps: [
    { say: 'Розберемо проєкт: магазин, який ми навмисно перевантажимо.', title: true },
    {
      say: 'Замовлення тримає з’єднання з базою щонайменше двадцять мілісекунд.',
      async run(s) {
        await file(s, 'Shop/Program.cs');
        await lines(s, 'app.MapPost("/orders"', 'await command.ExecuteNonQueryAsync();');
      },
    },
    {
      say: 'А пул з’єднань навмисно малий: лише п’ять.',
      async run(s) {
        await file(s, 'compose.yaml');
        await lines(s, 'ConnectionStrings__Shop', 'ConnectionStrings__Shop');
      },
    },
    {
      say: 'Сценарій k6 поступово піднімає частоту покупців і задає пороги успіху.',
      speak: 'Сценарій кей шість поступово піднімає частоту покупців і задає пороги успіху.',
      async run(s) {
        await file(s, 'k6/load.js');
        await lines(s, 'stages: [', "'http_req_duration{name:order}'");
      },
      pause: 2500,
    },
    {
      say: 'Короткий прогін із п’ятдесятьма віртуальними користувачами.',
      async run(s) {
        await unspot(s);
        await newTerminal(s);
        await run(s, 'docker compose run --rm k6 run /scripts/vus.js', 90000);
      },
      pause: 3000,
    },
  ],
};
