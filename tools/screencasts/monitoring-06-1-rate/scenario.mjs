import { PROM, REQUESTS, table, graph, zoomed, query } from '../monitoring-06-common.mjs';

export default {
  title: 'Селектори та rate',
  subtitle: 'Від сирого лічильника до запитів за секунду',
  module: 'Моніторинг ASP.NET',
  forward: [9090],
  locale: 'en-US',
  timeout: 40000,
  async setup(s, page) {
    await table(page, REQUESTS);
  },
  steps: [
    { say: 'Почнемо з сирого лічильника запитів і дійдемо до запитів за секунду.', title: true },
    {
      say: 'Ім’я метрики повертає всі її ряди: для кожної копії, маршруту й коду відповіді.',
      pause: 1500,
    },
    {
      say: 'Фігурні дужки звужують вибірку. Регулярний вираз із п’ятіркою та двома крапками залишає лише помилки сервера.',
      async run(s, page) {
        await table(page, `${REQUESTS}{http_response_status_code=~"5.."}`);
      },
      pause: 2000,
    },
    {
      say: 'Графік сирого лічильника лише росте. З нього важко щось зрозуміти.',
      async run(s, page) {
        await graph(page, `${REQUESTS}{http_route!=""}`);
      },
      pause: 2000,
    },
    {
      say: 'Функція rate перетворює його на швидкість: скільки запитів за секунду.',
      speak: 'Функція рейт перетворює його на швидкість: скільки запитів за секунду.',
      async run(s, page) {
        await graph(page, `rate(${REQUESTS}{http_route!=""}[1m])`);
      },
      pause: 2500,
    },
    {
      say: 'sum з by складає ряди, залишаючи тільки маршрут. Товари читають удвічі частіше, ніж роблять замовлення.',
      speak: 'Агрегація складає ряди, залишаючи тільки маршрут. Товари читають удвічі частіше, ніж роблять замовлення.',
      async run(s, page) {
        await graph(page, `sum by (http_route) (rate(${REQUESTS}{http_route!=""}[1m]))`);
      },
      pause: 2500,
    },
  ],
};
