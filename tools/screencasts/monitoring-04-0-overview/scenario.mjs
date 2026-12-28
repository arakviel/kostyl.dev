import { open, quiet, file, lines, unspot, terminal, newTerminal, run, PS } from '../monitoring-04-common.mjs';

export default {
  title: 'Огляд демо-проєкту',
  subtitle: 'Prometheus і дві цілі',
  module: 'Моніторинг ASP.NET',
  forward: [8089],
  locale: 'en-US',
  timeout: 60000,
  async setup(s) {
    await open(s);
    await quiet(s);
    await s.command('View: Close All Editors');
    await newTerminal(s);
    await terminal(s, 'docker compose down >/dev/null 2>&1; cp .vscode/prometheus.orig.yml prometheus/prometheus.yml', 8000);
    await s.command('Terminal: Kill All Terminals');
  },
  steps: [
    { say: 'Розберемо проєкт: сервер Prometheus і дві цілі, з яких він збирає метрики.', speak: 'Розберемо проєкт: сервер прометеус і дві цілі, з яких він збирає метрики.', title: true },
    {
      say: 'Тут немає коду на C#: лише файли налаштувань, скрипт і compose.yaml.',
      speak: 'Тут немає коду на сі шарп: лише файли налаштувань, скрипт і файл компоуз.',
      async run(s) {
        await s.spot(s.page.locator('.part.sidebar'), 0);
      },
    },
    {
      say: 'Перший сервіс: Prometheus. Він читає налаштування з папки prometheus і зберігає дані в томі.',
      speak: 'Перший сервіс прометеус. Він читає налаштування з папки і зберігає дані в томі.',
      async run(s) {
        await file(s, 'compose.yaml');
        await lines(s, 'prometheus:', '127.0.0.1:9090');
      },
    },
    {
      say: 'Другий, node exporter: віддає метрики Linux. Третій, Pushgateway, приймає дані від коротких задач.',
      speak: 'Другий сервіс віддає метрики лінукс. Третій приймає дані від коротких задач.',
      async run(s) {
        await lines(s, '# Exporter', '127.0.0.1:9091');
      },
    },
    {
      say: 'prometheus.yml: збирати кожні п’ять секунд. Дві задачі: сам Prometheus і node.',
      speak: 'У налаштуваннях вказано збирати метрики кожні п’ять секунд. Задач дві: сам сервер і експортер.',
      async run(s) {
        await file(s, 'prometheus.yml');
        await lines(s, 'global:', 'targets: ["node:9100"]');
      },
    },
    {
      say: 'backup.sh імітує резервне копіювання й надсилає результат у Pushgateway.',
      speak: 'Скрипт імітує резервне копіювання й надсилає результат у проміжний шлюз.',
      async run(s) {
        await file(s, 'backup.sh');
        await lines(s, 'curl -s', 'METRICS');
      },
    },
    {
      say: 'Запускаємо все однією командою й перевіряємо, що три сервіси працюють.',
      async run(s) {
        await unspot(s);
        await newTerminal(s);
        await terminal(s, 'clear', 500);
        await terminal(s, 'docker compose up -d', 9000);
        await run(s, PS, 3000);
      },
      pause: 2000,
    },
  ],
};
