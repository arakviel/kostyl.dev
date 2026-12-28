import { open, quiet, warm, file, lines, unspot, newTerminal, run, PS, terminal } from '../monitoring-08-common.mjs';

export default {
  title: 'Огляд демо-проєкту',
  subtitle: 'Дві копії магазину й дашборди у файлах',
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
    { say: 'Розберемо проєкт: дві копії магазину, Prometheus і Grafana, дашборди якої лежать у файлах.', speak: 'Розберемо проєкт: дві копії магазину, прометеус і графана, дашборди якої лежать у файлах.', title: true },
    {
      say: 'Обидві копії збираються з одного образу. Друга навмисно помиляється частіше й відповідає повільніше.',
      async run(s) {
        await file(s, 'compose.yaml');
        await lines(s, 'api1:', '127.0.0.1:5110:8080');
      },
    },
    {
      say: 'Prometheus опитує обидві копії в одній задачі. Розрізняє їх мітка instance.',
      speak: 'Прометеус опитує обидві копії в одній задачі. Розрізняє їх мітка інстанс.',
      async run(s) {
        await file(s, 'prometheus/prometheus.yml');
        await lines(s, 'scrape_configs:', 'api2:9464');
      },
    },
    {
      say: 'Провайдер каже Grafana: читай дашборди з цієї папки й не давай перезаписувати їх з інтерфейсу.',
      speak: 'Провайдер каже графані: читай дашборди з цієї папки й не давай перезаписувати їх з інтерфейсу.',
      async run(s) {
        await file(s, 'grafana/provisioning/dashboards/shop.yml');
        await lines(s, 'providers:', 'path: /var/lib/grafana/dashboards');
      },
    },
    {
      say: 'А це сам дашборд: звичайний JSON, який можна переглянути в pull request.',
      speak: 'А це сам дашборд: звичайний текстовий файл, зміни в якому можна переглянути перед злиттям.',
      async run(s) {
        await unspot(s);
        await file(s, 'grafana/dashboards/shop-instances.json');
      },
      pause: 2000,
    },
    {
      say: 'Запускаємо все й перевіряємо, що чотири сервіси працюють.',
      async run(s) {
        await newTerminal(s);
        await run(s, 'docker compose up -d --build', 18000);
        await run(s, PS, 3000);
      },
      pause: 2000,
    },
  ],
};
