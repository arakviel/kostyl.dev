// Закрита модель: фіксована кількість віртуальних користувачів. Кожен чекає на відповідь,
// тож повільний сервер сам зменшує навантаження на себе.
import http from 'k6/http';

const BASE_URL = __ENV.BASE_URL || 'http://shop:8080';

export const options = {
  stages: [
    { target: 50, duration: '20s' },
    { target: 50, duration: '40s' },
  ],
};

export default function () {
  http.post(
    `${BASE_URL}/orders`,
    JSON.stringify({ productId: 1, quantity: 1 }),
    { headers: { 'Content-Type': 'application/json' }, tags: { name: 'order' } },
  );
}
