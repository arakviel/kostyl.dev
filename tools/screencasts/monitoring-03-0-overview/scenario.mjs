import { open, quiet, file, lines, unspot, terminal, newTerminal, run, FREE_PORT } from '../monitoring-03-common.mjs';

export default {
  title: 'Огляд демо-проєкту',
  subtitle: 'Магазин з чергою замовлень',
  module: 'Моніторинг ASP.NET',
  forward: [8089],
  locale: 'en-US',
  timeout: 60000,
  async setup(s) {
    await open(s);
    await quiet(s);
    // розширення C# вантажиться за кадром, щоб його повідомлення не потрапили в запис
    await file(s, 'Program.cs');
    await s.wait(12000);
    await s.command('View: Close All Editors');
    await newTerminal(s);
    await terminal(s, FREE_PORT, 3000);
    await s.command('Terminal: Kill All Terminals');
  },
  steps: [
    { say: 'Розберемо проєкт, на якому будемо вимірювати: магазин з чергою замовлень.', title: true },
    {
      say: 'Тут один застосунок Shop, скрипт навантаження load.cs і маніфест локальних інструментів. Docker не потрібен.',
      speak: 'Тут один застосунок шоп, скрипт навантаження і маніфест локальних інструментів. Докер не потрібен.',
      async run(s, page) {
        await s.click(page.locator('.explorer-viewlet .monaco-list-row').filter({ hasText: /^Shop$/ }));
        await s.spot(page.locator('.part.sidebar'), 0);
      },
    },
    {
      say: 'Program.cs: замовлення приймається, рахується в метриках і кладеться в чергу. Відповідь 202 повертається одразу.',
      speak: 'У файлі програм замовлення приймається, рахується в метриках і кладеться в чергу. Відповідь повертається одразу.',
      async run(s) {
        await file(s, 'Program.cs');
        await lines(s, 'app.MapPost("/orders"', 'return Results.Accepted();');
      },
    },
    {
      say: 'OrderWorker: чотири фонові обробники беруть замовлення з черги. Кожне триває від 20 до 200 мілісекунд.',
      speak: 'Чотири фонові обробники беруть замовлення з черги. Кожне триває від двадцяти до двохсот мілісекунд.',
      async run(s) {
        await file(s, 'OrderWorker.cs');
        await lines(s, 'Parallel.ForEachAsync', 'metrics.Finished');
      },
    },
    {
      say: 'OrderMetrics: тут усі власні метрики. Один Meter з назвою Shop.Orders.',
      speak: 'Усі власні метрики зібрані в одному класі. Це один метр з назвою шоп ордерс.',
      async run(s) {
        await file(s, 'OrderMetrics.cs');
        await lines(s, 'public OrderMetrics(', 'var meter = factory.Create');
      },
    },
    {
      say: 'Далі інструменти: лічильник замовлень, кількість у роботі, гістограми тривалості й суми.',
      async run(s) {
        await lines(s, '// Counter: лише росте', '_value = meter.CreateHistogram');
      },
    },
    {
      say: 'І три, що читають значення: знижка, довжина черги та кількість оброблених.',
      async run(s) {
        await lines(s, '// Gauge: останнє', '"shop.orders.processed"');
      },
    },
    {
      say: 'Скрипт load.cs надсилає задану кількість замовлень за секунду.',
      speak: 'Скрипт навантаження надсилає задану кількість замовлень за секунду.',
      async run(s) {
        await file(s, 'load.cs');
        await lines(s, 'var rate', 'PostAsJsonAsync');
      },
    },
    {
      say: 'Запускаємо магазин. Відновлюємо інструмент dotnet-counters і дивимось на процеси .NET.',
      speak: 'Запускаємо магазин, відновлюємо інструмент дот нет каунтерс і дивимось на процеси.',
      async run(s) {
        await unspot(s);
        await newTerminal(s);
        await terminal(s, '(dotnet run --project Shop >/dev/null 2>&1 &)', 7000);
        await run(s, 'dotnet tool restore', 4000);
        await terminal(s, 'dotnet dotnet-counters ps', 3000);
      },
      pause: 1500,
    },
    {
      say: 'Надішлемо п’ять замовлень за секунду. Магазин готовий, можна вимірювати.',
      async run(s) {
        await run(s, 'dotnet run load.cs 5 5', 7000);
      },
      pause: 1500,
    },
  ],
};
