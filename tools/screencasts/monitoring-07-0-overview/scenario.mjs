import { open, quiet, warm, file, lines, unspot, newTerminal, run, PS, terminal } from '../monitoring-07-common.mjs';

export default {
  title: 'Огляд демо-проєкту',
  subtitle: 'Магазин, Prometheus і Grafana',
  module: 'Моніторинг ASP.NET',
  forward: [8089],
  locale: 'en-US',
  timeout: 90000,
  async setup(s) {
    await open(s);
    await quiet(s);
    await warm(s);
    await newTerminal(s);
    await terminal(s, 'docker compose down >/dev/null 2>&1', 8000);
    await s.command('Terminal: Kill All Terminals');
  },
  steps: [
    { say: 'Розберемо проєкт: магазин, Prometheus, який збирає його метрики, і Grafana, яка їх показує.', speak: 'Розберемо проєкт: магазин, прометеус, який збирає його метрики, і графана, яка їх показує.', title: true },
    {
      say: 'У compose.yaml три сервіси. Магазин із невеликою часткою помилок і повільних відповідей.',
      speak: 'У файлі компоуз три сервіси. Перший це магазин із невеликою часткою помилок і повільних відповідей.',
      async run(s) {
        await file(s, 'compose.yaml');
        await lines(s, 'api:', '127.0.0.1:5108:8080');
      },
    },
    {
      say: 'Grafana на порту 3000. Вона отримує папку з налаштуваннями та том для своїх даних.',
      speak: 'Графана отримує папку з налаштуваннями та окремий том для своїх даних.',
      async run(s) {
        await lines(s, 'grafana:', '- grafana-data:/var/lib/grafana');
      },
    },
    {
      say: 'Джерело даних описане файлом: тип Prometheus і адреса сервісу в мережі Compose.',
      speak: 'Джерело даних описане файлом: його тип і адреса сервісу в мережі.',
      async run(s) {
        await file(s, 'grafana/provisioning/datasources/prometheus.yml');
        await lines(s, 'datasources:', 'timeInterval: 5s');
      },
    },
    {
      say: 'Запускаємо все й перевіряємо, що три сервіси працюють.',
      async run(s) {
        await unspot(s);
        await newTerminal(s);
        await run(s, 'docker compose up -d --build', 16000);
        await run(s, PS, 3000);
      },
      pause: 2000,
    },
  ],
};
