import { open, quiet, run, inside } from '../monitoring-02-common.mjs';

// Сторінка HAProxy лишається справжньою, ховаємо лише стовпці черг і трафіку, щоб стан копій читався.
const TRIM = `<script>addEventListener('DOMContentLoaded', () => {
  const title = document.querySelector('a[name=api]').closest('table');
  const table = title.nextElementSibling;
  for (const node of [...document.body.children]) if (node !== title && node !== table) node.style.display = 'none';
  [...table.rows].forEach((row, index) => {
    const cells = [...row.cells];
    const hidden = index === 0 ? cells.slice(1, -1) : index === 1 ? cells.slice(0, -9) : cells.slice(1, -9);
    hidden.forEach((cell) => { cell.style.display = 'none'; });
  });
  document.body.style.zoom = '1.35';
});</script></head>`;

export default {
  title: 'Балансувальник і readiness',
  subtitle: 'Хвора копія перестає отримувати запити',
  module: 'Моніторинг ASP.NET',
  forward: [8089, 8404],
  locale: 'en-US',
  timeout: 60000,
  async setup(s) {
    await s.page.context().route('http://localhost:8404/**', async (route) => {
      const response = await route.fetch();
      await route.fulfill({ response, body: (await response.text()).replace('</head>', TRIM) });
    });
    await open(s);
    await quiet(s);
    await s.command('Simple Browser: Show');
    await s.wait(1000);
    await s.page.keyboard.type('http://localhost:8404/');
    await s.page.keyboard.press('Enter');
    await s.wait(3000);
    await s.command('View: Toggle Primary Side Bar Visibility');
    await s.command('Terminal: Create New Terminal');
    await s.wait(2000);
  },
  steps: [
    { say: 'Тепер подивимось, що з цими відповідями робить балансувальник.', title: true },
    {
      say: 'Угорі сторінка стану HAProxy. Кожні дві секунди він викликає /health/ready, і зараз обидві копії UP.',
      speak: 'Угорі сторінка стану ейч ей проксі. Кожні дві секунди він перевіряє готовність, і зараз обидві копії в стані ап.',
      pause: 1500,
    },
    {
      say: 'Виведемо другу копію вручну: створимо в ній файл /tmp/drain.',
      speak: 'Виведемо другу копію вручну: створимо в ній файл дрейн.',
      async run(s) {
        await run(s, 'docker compose exec api2 touch /tmp/drain', 6000);
      },
    },
    {
      say: 'api-2 стала DOWN: перевірка повернула 503. Контейнер при цьому не зупинявся.',
      speak: 'Друга копія стала даун: перевірка повернула п’ятсот три. Контейнер при цьому не зупинявся.',
      pause: 2000,
    },
    {
      say: 'Усі запити тепер ідуть в api-1.',
      speak: 'Усі запити тепер ідуть у першу копію.',
      async run(s) {
        await run(s, 'for i in 1 2 3; do curl localhost:5090/products; echo; done', 2500);
      },
      pause: 1500,
    },
    {
      say: 'Приберемо файл. Після двох успішних перевірок копія повертається.',
      async run(s) {
        await run(s, 'docker compose exec api2 rm /tmp/drain', 6000);
      },
      pause: 1500,
    },
    {
      say: 'Тепер зупинимо базу даних. Readiness не проходять обидві копії.',
      speak: 'Тепер зупинимо базу даних. Перевірку готовності не проходять обидві копії.',
      async run(s) {
        await run(s, 'docker compose stop db', 7000);
      },
      pause: 1500,
    },
    {
      say: 'Балансувальнику нікуди направити запит, і він сам відповідає 503.',
      speak: 'Балансувальнику нікуди направити запит, і він сам відповідає п’ятсот три.',
      async run(s) {
        await run(s, 'curl -i localhost:5090/products', 2500);
      },
      pause: 1500,
    },
    {
      say: 'Повертаємо базу, і копії знову в роботі без жодного перезапуску.',
      async run(s) {
        await run(s, 'docker compose start db', 8000);
      },
      pause: 2000,
    },
  ],
};
