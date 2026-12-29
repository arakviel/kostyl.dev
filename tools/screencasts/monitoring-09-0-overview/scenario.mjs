import { open, quiet, warm, file, lines, unspot, newTerminal, run, terminal } from '../monitoring-09-common.mjs';

export default {
  title: 'Огляд демо-проєкту',
  subtitle: 'Замовлення з чотирма різними наслідками',
  module: 'Моніторинг ASP.NET',
  forward: [8089],
  locale: 'en-US',
  timeout: 90000,
  async setup(s) {
    await open(s);
    await quiet(s);
    await warm(s);
    await newTerminal(s);
    await terminal(s, 'docker compose down >/dev/null 2>&1', 8000);
    await s.command('Terminal: Kill All Terminals');
  },
  steps: [
    { say: 'Розберемо проєкт: маленький магазин, який приймає замовлення й докладно про це пише в лог.', title: true },
    {
      say: 'Замовлення може мати чотири наслідки: прийняте, на перевірку, відмова картки або некоректна сума.',
      async run(s) {
        await file(s, 'Shop/Program.cs');
        await lines(s, 'if (order.Total <= 0)', 'Order {OrderId} created for customer');
      },
    },
    {
      say: 'Проміжний шар додає кожному запиту ідентифікатор кореляції, який потрапляє в усі його записи.',
      async run(s) {
        await file(s, 'Shop/CorrelationIdMiddleware.cs');
        await lines(s, 'var supplied', 'await next(context);');
      },
    },
    {
      say: 'Куди писати, вирішує конфігурація. Файл спільний для всіх середовищ, консоль своя для кожного.',
      async run(s) {
        await file(s, 'Shop/appsettings.json');
        await lines(s, '"WriteTo"', '"Application": "shop"');
      },
    },
    {
      say: 'Скрипт надсилає чотири замовлення, по одному на кожен наслідок.',
      async run(s) {
        await file(s, 'orders.sh');
        await lines(s, 'send demo-ok', 'send demo-invalid');
      },
    },
    {
      say: 'Запускаємо застосунок у контейнері та надсилаємо замовлення.',
      async run(s) {
        await unspot(s);
        await newTerminal(s);
        await run(s, 'docker compose up -d --build', 16000);
        await run(s, 'sh orders.sh', 4000);
      },
      pause: 2000,
    },
  ],
};
