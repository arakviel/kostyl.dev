// Відкрита модель: запити надходять із заданою частотою, хоч би як повільно відповідав сервер.
import http from 'k6/http';
import { check } from 'k6';

const BASE_URL = __ENV.BASE_URL || 'http://shop:8080';

export const options = {
  scenarios: {
    shoppers: {
      executor: 'ramping-arrival-rate',
      startRate: 20,
      timeUnit: '1s', // target нижче — це ітерацій за секунду
      preAllocatedVUs: 50,
      maxVUs: 1000,
      stages: [
        { target: 100, duration: '30s' }, // звичайний день
        { target: 400, duration: '1m' }, // наплив
        { target: 400, duration: '30s' }, // плато
      ],
    },
  },
  // Критерії успіху. Порушений поріг — ненульовий код виходу.
  thresholds: {
    http_req_failed: ['rate<0.01'],
    'http_req_duration{name:order}': ['p(95)<300'],
  },
};

export default function () {
  const products = http.get(`${BASE_URL}/products`, { tags: { name: 'products' } });
  check(products, { 'каталог 200': (r) => r.status === 200 });

  const order = http.post(
    `${BASE_URL}/orders`,
    JSON.stringify({ productId: 1 + Math.floor(Math.random() * 100), quantity: 1 }),
    { headers: { 'Content-Type': 'application/json' }, tags: { name: 'order' } },
  );
  check(order, { 'замовлення 202': (r) => r.status === 202 });
}
