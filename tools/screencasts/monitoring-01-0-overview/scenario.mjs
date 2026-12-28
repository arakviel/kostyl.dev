import { FOLDER, file, lines, unspot, terminal, newTerminal, quiet, open } from '../monitoring-01-common.mjs';

export default {
  title: 'Огляд демо-проєкту',
  subtitle: 'Маленький магазин, який ми будемо спостерігати',
  module: 'Моніторинг ASP.NET',
  forward: [8089],
  locale: 'en-US',
  timeout: 60000,
  async setup(s) {
    await open(s);
    await quiet(s);
  },
  steps: [
    { say: 'Перш ніж щось спостерігати, розберемо проєкт, на якому все відбуватиметься.', title: true },
    {
      say: 'Це маленький магазин на .NET 10. Він приймає замовлення й рахує знижку постійним клієнтам.',
      speak: 'Це маленький магазин на дот нет десять. Він приймає замовлення й рахує знижку постійним клієнтам.',
      async run(s, page) {
        await s.spot(page.locator('.part.sidebar'), 0);
      },
    },
    {
      say: 'У папці Shop лежить сам застосунок, поруч compose.yaml, скрипт навантаження load.cs і дашборд Grafana.',
      speak: 'У папці шоп лежить сам застосунок, поруч компоуз ямл, скрипт навантаження лоуд сі ес і дашборд графани.',
      async run(s, page) {
        await unspot(s);
        await s.click(page.locator('.explorer-viewlet .monaco-list-row').filter({ hasText: /^Shop$/ }));
        await s.spot(page.locator('.part.sidebar'), 0);
      },
    },
    {
      say: 'Почнемо з compose.yaml. Він описує три контейнери, які запускаються разом.',
      speak: 'Почнемо з компоуз ямл. Він описує три контейнери, які запускаються разом.',
      async run(s) {
        await file(s, 'compose.yaml');
      },
    },
    {
      say: 'Перший, shop, збирається з Dockerfile і відкриває порт 5080. Дві змінні задають адресу бази та приймача телеметрії.',
      speak: 'Перший, шоп, збирається з докерфайла і відкриває порт п’ятдесят вісімдесят. Дві змінні задають адресу бази та приймача телеметрії.',
      async run(s) {
        await lines(s, 'build: ./Shop', 'OTEL_METRIC_EXPORT_INTERVAL');
      },
    },
    {
      say: 'Другий, db, це PostgreSQL. Застосунок чекає, доки база відповість на перевірку.',
      speak: 'Другий, ді бі, це постґре ес кю ель. Застосунок чекає, доки база відповість на перевірку.',
      async run(s) {
        await lines(s, 'image: postgres', 'retries: 30');
      },
    },
    {
      say: 'Третій, lgtm, це один образ від Grafana Labs. У ньому вже є Grafana, Prometheus, Loki та Tempo.',
      speak: 'Третій, ел джі ті ем, це один образ від графана лабс. У ньому вже є графана, прометеус, локі та темпо.',
      async run(s, page) {
        await unspot(s);
        await lines(s, 'image: grafana/otel-lgtm', 'shop-dashboard.json:/otel-lgtm');
      },
    },
    {
      say: 'Тепер Program.cs. Тут реєструються база, сервіс знижок і телеметрія.',
      speak: 'Тепер програм сі ес. Тут реєструються база, сервіс знижок і телеметрія.',
      async run(s) {
        await file(s, 'Program.cs');
        await lines(s, 'var connectionString', 'builder.AddShopTelemetry');
      },
    },
    {
      say: 'Перед стартом застосунок наповнює базу демо-даними.',
      async run(s) {
        await lines(s, 'Database.SeedAsync');
      },
    },
    {
      say: 'Маршрутів два. GET /products повертає список товарів.',
      speak: 'Маршрутів два. Ґет продактс повертає список товарів.',
      async run(s) {
        await lines(s, 'app.MapGet');
      },
    },
    {
      say: 'POST /checkout оформлює замовлення: бере номер клієнта й товару та шукає товар.',
      speak: 'Пост чекаут оформлює замовлення: бере номер клієнта й товару та шукає товар.',
      async run(s) {
        await lines(s, 'app.MapPost', 'return Results.NotFound');
      },
    },
    {
      say: 'На розрахунок знижки відведено одну секунду. Це дедлайн, заданий CancellationTokenSource.',
      speak: 'На розрахунок знижки відведено одну секунду. Це дедлайн, заданий кенселейшн токен сорс.',
      async run(s) {
        await unspot(s);
        await lines(s, 'using var deadline', 'deadline.CancelAfter');
      },
    },
    {
      say: 'Встигли: відповідь із сумою і запис у лог «Checkout processed».',
      speak: 'Встигли: відповідь із сумою і запис у лог чекаут просест.',
      async run(s) {
        await lines(s, 'var discount = await', 'return Results.Ok');
      },
    },
    {
      say: 'Не встигли: помилка в лозі з номером клієнта та відповідь 500.',
      speak: 'Не встигли: помилка в лозі з номером клієнта та відповідь п’ятсот.',
      async run(s) {
        await lines(s, 'catch (OperationCanceledException', 'return Results.Problem');
      },
    },
    {
      say: 'Знижку рахує LoyaltyService. Спочатку він отримує номери всіх замовлень клієнта.',
      speak: 'Знижку рахує лоялті сервіс. Спочатку він отримує номери всіх замовлень клієнта.',
      async run(s) {
        await file(s, 'LoyaltyService.cs');
        await lines(s, 'var orderIds = await');
      },
    },
    {
      say: 'Потім додає суми цих замовлень. Якщо клієнт витратив понад 50 тисяч, знижка 10 відсотків.',
      speak: 'Потім додає суми цих замовлень. Якщо клієнт витратив понад п’ятдесят тисяч, знижка десять відсотків.',
      async run(s) {
        await lines(s, 'var spent = 0m', 'return spent > 50_000m');
      },
    },
    {
      say: 'Database.cs створює дві таблиці: замовлення та позиції замовлень.',
      speak: 'Дейтабейс сі ес створює дві таблиці: замовлення та позиції замовлень.',
      async run(s) {
        await file(s, 'Database.cs');
        await lines(s, 'CREATE TABLE IF NOT EXISTS orders', 'CREATE INDEX');
      },
    },
    {
      say: 'Клієнтів двісті. Перші десять постійні: у них від 25 до 250 замовлень, в інших лише по три.',
      speak: 'Клієнтів двісті. Перші десять постійні: у них від двадцяти п’яти до двохсот п’ятдесяти замовлень, в інших лише по три.',
      async run(s) {
        await lines(s, 'INSERT INTO orders', 'WHERE NOT EXISTS (SELECT 1 FROM orders)');
      },
    },
    {
      say: 'Telemetry.cs відправляє логи, метрики й трейси за протоколом OTLP. Як це працює, розберемо в наступних лекціях.',
      speak: 'Телеметрі сі ес відправляє логи, метрики й трейси за протоколом о ті ел пі. Як це працює, розберемо в наступних лекціях.',
      async run(s) {
        await file(s, 'Telemetry.cs', 14);
        await lines(s, 'builder.Logging.AddOpenTelemetry', 'UseOtlpExporter');
      },
    },
    {
      say: 'Скрипт load.cs надсилає замовлення одне за одним. Кожне п’яте приходить від постійного клієнта.',
      speak: 'Скрипт лоуд сі ес надсилає замовлення одне за одним. Кожне п’яте приходить від постійного клієнта.',
      async run(s) {
        await file(s, 'load.cs');
        await lines(s, 'for (var i = 1', 'Console.WriteLine');
      },
    },
    {
      say: 'Запускаємо все однією командою: docker compose up з опцією -d, тобто у фоні.',
      speak: 'Запускаємо все однією командою: докер компоуз ап з опцією де, тобто у фоні.',
      async run(s) {
        await newTerminal(s);
        await terminal(s, 'docker compose up -d', 6000);
      },
      pause: 2000,
    },
    {
      say: 'Команда ps показує три контейнери та їхні порти.',
      speak: 'Команда пі ес показує три контейнери та їхні порти.',
      async run(s) {
        await terminal(s, "docker compose ps --format 'table {{.Service}}\\t{{.Status}}\\t{{.Ports}}'", 2500);
      },
      pause: 1500,
    },
    {
      say: 'Перевіримо застосунок: запитуємо список товарів.',
      async run(s) {
        await terminal(s, 'curl -s localhost:5080/products', 2000);
      },
      pause: 1500,
    },
    { say: 'Проєкт готовий. Далі подивимось, що видно про нього з консолі.' },
  ],
};
