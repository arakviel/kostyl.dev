import { open, quiet, file, lines, unspot, newTerminal, run, terminal } from '../monitoring-14-common.mjs';

export default {
  title: 'Огляд демо-проєкту',
  subtitle: 'Магазин із перемикачами несправностей',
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
    { say: 'Розберемо проєкт: магазин, який уміє ламатися на замовлення, і все для сповіщень.', title: true },
    {
      say: 'Магазин має перемикачі: частка помилок, затримка та витік пам’яті.',
      async run(s) {
        await file(s, 'Shop/Program.cs');
        await lines(s, 'app.MapPut("/faults"', 'return Results.NoContent();');
      },
    },
    {
      say: 'У файлі Compose є навчальна пошта й отримувач webhook. Листи нікуди назовні не йдуть.',
      speak: 'У файлі компоуз є навчальна пошта й отримувач вебхуків. Листи нікуди назовні не йдуть.',
      async run(s) {
        await file(s, 'compose.yaml');
        await lines(s, 'hooks:', 'GF_SMTP_FROM_NAME');
      },
    },
    {
      say: 'Правила лежать у файлі: запит, поріг, скільки чекати та текст повідомлення.',
      async run(s) {
        await file(s, 'grafana/provisioning/alerting/rules.yml');
        await lines(s, '- uid: high-error-rate', 'params: [0.05]');
      },
    },
    {
      say: 'Маршрути: критичне йде черговому через webhook, решта листом команді.',
      speak: 'Маршрути: критичне йде черговому через вебхук, решта листом команді.',
      async run(s) {
        await file(s, 'grafana/provisioning/alerting/policies.yml');
        await lines(s, 'receiver: team-email', 'critical]');
      },
    },
    {
      say: 'Запускаємо все.',
      async run(s) {
        await unspot(s);
        await newTerminal(s);
        await run(s, 'docker compose up -d --build', 25000);
      },
      pause: 2000,
    },
  ],
};
