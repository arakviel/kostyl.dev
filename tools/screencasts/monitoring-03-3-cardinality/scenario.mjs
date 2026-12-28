import { open, quiet, file, lines, unspot, run, shop, newTerminal, terminal, COUNTERS } from '../monitoring-03-common.mjs';

export default {
  title: 'Теги та кардинальність',
  subtitle: 'Чому номер покупця не буває тегом',
  module: 'Моніторинг ASP.NET',
  forward: [8089],
  locale: 'en-US',
  timeout: 90000,
  async setup(s) {
    await open(s);
    await quiet(s);
    await file(s, 'OrderMetrics.cs');
  },
  steps: [
    { say: 'Теги роблять метрики корисними, але один невдалий тег може зіпсувати все.', title: true },
    {
      say: 'Зазвичай лічильник має тег зі способом оплати: три значення, три ряди даних.',
      async run(s) {
        await lines(s, 'public void Created', '_value.Record');
      },
      pause: 1500,
    },
    {
      say: 'А тут до них доданий номер покупця. Кожен покупець створює власний ряд.',
      async run(s) {
        await lines(s, 'if (tagUser)', 'order.UserId');
      },
      pause: 1500,
    },
    {
      say: 'Запустимо магазин з цим прапорцем і подамо двісті замовлень за секунду.',
      async run(s) {
        await unspot(s);
        await shop(s, '-- --TagUser=true');
        await run(s, 'dotnet run load.cs 200 40 >/dev/null 2>&1 &', 3000);
      },
    },
    {
      say: 'Цього разу запишемо лічильник замовлень у файл протягом десяти секунд.',
      async run(s) {
        await run(s, 'dotnet dotnet-counters collect --name Shop --counters "Shop.Orders[shop.orders.created]" --duration 00:00:10 -o orders.csv', 15000);
      },
    },
    {
      say: 'За кілька секунд інструмент дійшов до межі в тисячу рядів і попередив, що показує не все.',
      pause: 2000,
    },
    {
      say: 'Ось ці ряди: у кожного свій номер покупця. Порахуємо унікальні: їх майже тисяча, і це тільки те, що вмістилося.',
      async run(s) {
        await run(s, 'sed -n 2,6p orders.csv | cut -d, -f3', 2500);
        await terminal(s, 'cut -d, -f3 orders.csv | sort -u | wc -l', 2000);
      },
      pause: 1500,
    },
    {
      say: 'У тегах лишають тільки значення з малого набору. Номер покупця пишуть у лог або в трейс.',
      pause: 2000,
    },
  ],
};
