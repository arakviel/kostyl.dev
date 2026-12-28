import { open, quiet, warm, file, lines, unspot, newTerminal, run, PS, terminal } from '../monitoring-11-common.mjs';

export default {
  title: 'Огляд демо-проєкту',
  subtitle: 'Магазин, платежі, база та перегляд трас',
  module: 'Моніторинг ASP.NET',
  forward: [8089],
  locale: 'en-US',
  timeout: 90000,
  async setup(s) {
    await open(s);
    await quiet(s);
    await file(s, 'Shop/Program.cs');
    await s.wait(12000);
    await s.command('Notifications: Clear All Notifications');
    await s.command('View: Close All Editors');
    await newTerminal(s);
    await terminal(s, 'docker compose down >/dev/null 2>&1', 10000);
    await s.command('Terminal: Kill All Terminals');
  },
  steps: [
    { say: 'Розберемо проєкт: магазин приймає замовлення, зберігає його в базі й викликає платіжний сервіс.', title: true },
    {
      say: 'Чотири сервіси. Змінні на початку файла кажуть, куди відправляти траси та яку частку зберігати.',
      async run(s) {
        await file(s, 'compose.yaml');
        await lines(s, 'x-otel:', 'Tracing__Console');
      },
    },
    {
      say: 'У магазині підписуємось на чотири джерела: власні spans, вхідні запити, вихідні та SQL.',
      speak: 'У магазині підписуємось на чотири джерела: власні відрізки, вхідні запити, вихідні та запити до бази.',
      async run(s) {
        await file(s, 'Shop/Program.cs');
        await lines(s, '.WithTracing(', 'AddConsoleExporter');
      },
    },
    {
      say: 'Далі сам сценарій замовлення: перевірка, запис у базу, оплата, ще один запис.',
      async run(s) {
        await lines(s, 'app.MapPost("/orders"', 'Status402PaymentRequired);');
      },
    },
    {
      say: 'Платіжний сервіс імітує банк: інколи повільний, а картка на чотири дев’ятки лишається без відповіді.',
      async run(s) {
        await file(s, 'Payment/Program.cs');
        await lines(s, 'static async Task CallBankAsync', 'Random.Shared.Next(20, 60));');
      },
    },
    {
      say: 'Запускаємо все й надсилаємо чотири замовлення.',
      async run(s) {
        await unspot(s);
        await newTerminal(s);
        await run(s, 'docker compose up -d --build', 20000);
        await run(s, 'sh orders.sh', 6000);
      },
      pause: 2000,
    },
  ],
};
