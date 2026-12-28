import { open, quiet, file, lines, unspot, terminal, newTerminal, run, query, zoomed, PROM } from '../monitoring-04-common.mjs';

let ui;
const show = async (url, zoom = 1.25) => {
  await zoomed(ui, url, zoom, 2000);
  await ui.bringToFront();
};

export default {
  title: 'Цілі: додати, зламати, надіслати',
  subtitle: 'Перезавантаження конфігу, up і Pushgateway',
  module: 'Моніторинг ASP.NET',
  forward: [8089, 9090],
  locale: 'en-US',
  timeout: 60000,
  async setup(s, page) {
    await open(s);
    await quiet(s);
    await s.command('View: Close All Editors');
    await newTerminal(s);
    await terminal(s, 'cp .vscode/prometheus.orig.yml prometheus/prometheus.yml; docker compose up -d >/dev/null 2>&1; sleep 4; curl -X POST localhost:9090/-/reload', 12000);
    await terminal(s, 'clear', 500);
    await s.command('Terminal: Kill All Terminals');
    ui = await page.context().newPage();
    await page.bringToFront();
    await file(s, 'prometheus.yml');
  },
  steps: [
    { say: 'Додамо нову ціль без перезапуску, а потім подивимось, що буде, коли ціль зникне.', title: true },
    {
      say: 'Зараз цілей дві. Pushgateway працює, але Prometheus про нього не знає.',
      speak: 'Зараз цілей дві. Шлюз працює, але прометеус про нього не знає.',
      async run(s) {
        await lines(s, 'scrape_configs:', 'targets: ["node:9100"]');
      },
    },
    {
      say: 'Допишемо в конфіг готовий фрагмент із задачею pushgateway.',
      speak: 'Допишемо в кінець конфігу готовий фрагмент із новою задачею.',
      async run(s) {
        await unspot(s);
        await newTerminal(s);
        await run(s, 'cat pushgateway-job.yml >> prometheus/prometheus.yml', 2000);
        await lines(s, 'job_name: pushgateway', 'targets: ["pushgateway:9091"]');
      },
      pause: 1500,
    },
    {
      say: 'І попросимо сервер перечитати налаштування.',
      async run(s) {
        await unspot(s);
        await s.command('Terminal: Focus Terminal');
        await run(s, 'curl -X POST localhost:9090/-/reload', 7000);
        await show(`${PROM}/targets`);
      },
      pause: 2000,
    },
    {
      say: 'Тепер цілей три, і всі в стані UP.',
      speak: 'Тепер цілей три, і всі доступні.',
      pause: 1500,
    },
    {
      say: 'Запустимо резервне копіювання. Воно триває секунду й саме надсилає свій результат.',
      async run(s, page) {
        await page.bringToFront();
        await run(s, './backup.sh', 8000);
      },
    },
    {
      say: 'У Prometheus видно, скільки секунд минуло від останньої вдалої копії.',
      speak: 'У прометеусі видно, скільки секунд минуло від останньої вдалої копії.',
      async run(s) {
        await show(query('time() - backup_last_success_timestamp_seconds'));
      },
      pause: 2000,
    },
    {
      say: 'А тепер зупинимо exporter.',
      speak: 'А тепер зупинимо експортер.',
      async run(s, page) {
        await page.bringToFront();
        await run(s, 'docker compose stop node', 8000);
      },
    },
    {
      say: 'Ціль node у стані DOWN, поруч написана причина. Метрика up для неї стала нулем.',
      speak: 'Ціль стала недоступною, поруч написана причина. Метрика ап для неї стала нулем.',
      async run(s) {
        await show(`${PROM}/targets`);
      },
      pause: 3000,
    },
    {
      say: 'Повертаємо exporter, і наступний збір знову вдалий.',
      speak: 'Повертаємо експортер, і наступний збір знову вдалий.',
      async run(s, page) {
        await page.bringToFront();
        await run(s, 'docker compose start node', 8000);
        await show(`${PROM}/targets`);
      },
      pause: 2000,
    },
  ],
};
