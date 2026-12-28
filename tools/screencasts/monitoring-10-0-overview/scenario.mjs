import { open, quiet, warm, file, lines, unspot, newTerminal, run, PS, terminal } from '../monitoring-10-common.mjs';

export default {
  title: 'Огляд демо-проєкту',
  subtitle: 'Магазин, Alloy, Loki та Grafana',
  module: 'Моніторинг ASP.NET',
  forward: [8089],
  locale: 'en-US',
  timeout: 90000,
  async setup(s) {
    await open(s);
    await quiet(s);
    await warm(s);
    await newTerminal(s);
    await terminal(s, 'docker compose down >/dev/null 2>&1', 10000);
    await s.command('Terminal: Kill All Terminals');
  },
  steps: [
    { say: 'Розберемо проєкт: магазин пише логи, Alloy їх забирає, Loki зберігає, а Grafana показує.', speak: 'Розберемо проєкт: магазин пише логи, агент їх забирає, сховище зберігає, а графана показує.', title: true },
    {
      say: 'Чотири сервіси. Alloy отримує сокет Docker, щоб читати вивід контейнера.',
      speak: 'Чотири сервіси. Агент отримує доступ до докера, щоб читати вивід контейнера.',
      async run(s) {
        await file(s, 'compose.yaml');
        await lines(s, 'alloy:', '127.0.0.1:12345:12345');
      },
    },
    {
      say: 'Конфігурація агента це ланцюжок компонентів: знайти контейнер, прочитати, розібрати, відправити.',
      async run(s) {
        await file(s, 'alloy/config.alloy');
        await lines(s, 'discovery.docker "project"', 'forward_to = [loki.process.shop.receiver]');
      },
    },
    {
      say: 'Тут із JSON дістаються рівень та ідентифікатори. Міткою стає лише рівень.',
      speak: 'Тут із запису дістаються рівень та ідентифікатори. Міткою стає лише рівень.',
      async run(s) {
        await lines(s, 'loki.process "shop"', 'format = "RFC3339Nano"');
      },
    },
    {
      say: 'Loki зберігає все на диску й видаляє записи, старші за три доби.',
      speak: 'Сховище тримає все на диску й видаляє записи, старші за три доби.',
      async run(s) {
        await file(s, 'loki/config.yaml');
        await lines(s, 'limits_config:', 'delete_request_store: filesystem');
      },
    },
    {
      say: 'Запускаємо все, перевіряємо сервіси й надсилаємо чотири замовлення.',
      async run(s) {
        await unspot(s);
        await newTerminal(s);
        await run(s, 'docker compose up -d --build', 18000);
        await run(s, PS, 3000);
        await run(s, 'sh orders.sh', 3000);
      },
      pause: 2000,
    },
  ],
};
