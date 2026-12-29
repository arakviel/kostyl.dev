import { REQUESTS, table, graph } from '../monitoring-06-common.mjs';

const DURATION = 'http_server_request_duration_seconds';
const quantile = (q) => `histogram_quantile(${q}, sum by (le, instance) (rate(${DURATION}_bucket{http_route="/products"}[1m])))`;

export default {
  title: 'Помилки та перцентилі',
  subtitle: 'Середнє ховає повільні запити',
  module: 'Моніторинг ASP.NET',
  forward: [9090],
  locale: 'en-US',
  timeout: 40000,
  async setup(s, page) {
    await table(page, `sum by (instance) (rate(${REQUESTS}{http_route!=""}[1m]))`);
  },
  steps: [
    { say: 'Обидві копії отримують порівну запитів. Чи однаково добре вони працюють?', title: true },
    {
      say: 'Так, навантаження однакове: приблизно тридцять запитів за секунду на кожну.',
      pause: 1500,
    },
    {
      say: 'Частка помилок: ділимо швидкість помилок на швидкість усіх запитів. У результаті лише друга копія.',
      async run(s, page) {
        await table(page, `sum by (instance) (rate(${REQUESTS}{http_response_status_code=~"5.."}[1m])) / sum by (instance) (rate(${REQUESTS}{http_route!=""}[1m]))`, 1.1);
      },
      pause: 2500,
    },
    {
      say: 'Тепер час читання товарів. Медіана в обох копій майже однакова: близько двадцяти п’яти мілісекунд.',
      async run(s, page) {
        await table(page, quantile(0.5), 1.1);
      },
      pause: 2000,
    },
    {
      say: 'А перцентиль дев’яносто п’ять відрізняється в десять разів і більше.',
      async run(s, page) {
        await table(page, quantile(0.95), 1.1);
      },
      pause: 2000,
    },
    {
      say: 'На графіку це видно одразу. Кожен двадцятий клієнт другої копії чекає понад пів секунди.',
      async run(s, page) {
        await graph(page, quantile(0.95), 0.75);
      },
      pause: 3000,
    },
  ],
};
