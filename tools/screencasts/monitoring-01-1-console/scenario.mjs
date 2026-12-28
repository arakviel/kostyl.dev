import { FOLDER, terminal, newTerminal, quiet, open } from '../monitoring-01-common.mjs';

export default {
  title: 'Чому консолі замало',
  subtitle: 'Логи є, а відповіді немає',
  module: 'Моніторинг ASP.NET',
  forward: [8089],
  locale: 'en-US',
  timeout: 60000,
  async setup(s) {
    await open(s);
    await quiet(s);
    await newTerminal(s);
    await terminal(s, 'clear', 500);
  },
  steps: [
    { say: 'Магазин працює, але клієнти скаржаться: іноді замовлення оформлюється довго або не оформлюється зовсім.', title: true },
    {
      say: 'Надішлемо п’ятдесят замовлень. Скрипт виводить номер клієнта, код відповіді та час.',
      async run(s) {
        await terminal(s, 'dotnet run load.cs 50', 12000);
      },
      pause: 1500,
    },
    {
      say: 'Тут час видно, бо його міряє наш скрипт. У справжньому сервісі запити надсилають клієнти, і такого списку немає.',
    },
    {
      say: 'Подивимось, що пише сам сервіс.',
      async run(s) {
        await terminal(s, 'clear', 500);
        await terminal(s, 'docker compose logs shop --tail 12', 2000);
      },
    },
    { say: 'Однакові рядки «Checkout processed». Незрозуміло, хто робив запит і скільки той тривав.', speak: 'Однакові рядки чекаут просест. Незрозуміло, хто робив запит і скільки той тривав.', pause: 1500 },
    {
      say: 'Пошукаємо помилки.',
      async run(s) {
        await terminal(s, 'clear', 500);
        await terminal(s, 'docker compose logs shop | grep -A3 "fail:" | tail -8', 2000);
      },
      pause: 1000,
    },
    { say: 'Видно номер клієнта, чиє замовлення не вдалося, і те, що операцію скасовано.', speak: 'Видно номер клієнта, чиє замовлення не вдалося, і те, що операцію скасовано.' },
    {
      say: 'Але невідомо, на що пішла ця секунда, скільком клієнтам повільно і коли це почалося.',
    },
    { say: 'Щоб відповісти, потрібні метрики, структуровані логи та трейси.', speak: 'Щоб відповісти, потрібні метрики, структуровані логи та трейси.' },
  ],
};
