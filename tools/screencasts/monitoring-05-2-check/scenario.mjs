import { PROM, query, zoomed } from '../monitoring-05-common.mjs';

export default {
  title: 'Метрики магазину в Prometheus',
  subtitle: 'Ціль, власні та вбудовані метрики, історія',
  module: 'Моніторинг ASP.NET',
  forward: [9090],
  locale: 'en-US',
  timeout: 40000,
  async setup(s, page) {
    await zoomed(page, `${PROM}/targets`, 1.3);
  },
  steps: [
    { say: 'Перевіримо, що Prometheus справді отримує метрики магазину.', speak: 'Перевіримо, що прометеус справді отримує метрики магазину.', title: true },
    {
      say: 'Ціль shop у стані UP: збір по порту 9464 вдається.',
      speak: 'Ціль магазину доступна: збір по порту метрик вдається.',
      pause: 1500,
    },
    {
      say: 'Власна метрика: прийняті замовлення, окремий ряд на кожен спосіб оплати.',
      async run(s, page) {
        await zoomed(page, query('shop_orders_created_total'), 1.2);
      },
      pause: 2000,
    },
    {
      say: 'Вбудована метрика запитів уже має маршрут і код відповіді.',
      async run(s, page) {
        await zoomed(page, query('http_server_request_duration_seconds_count'), 1.15);
      },
      pause: 2000,
    },
    {
      say: 'І головне: історія. Ось довжина черги за останні п’ять хвилин. Під перевантаженням вона росла, потім розсмокталася.',
      async run(s, page) {
        await zoomed(page, query('shop_queue_length', 'graph', '&g0.range_input=5m'), 1, 3000);
      },
      pause: 3000,
    },
  ],
};
