import { PROM, query, zoomed } from '../monitoring-04-common.mjs';

const find = async (page, text) => {
  await page.evaluate((needle) => {
    getSelection().removeAllRanges();
    scrollTo(0, 0);
    window.find(needle);
    const box = getSelection().getRangeAt(0).getBoundingClientRect();
    scrollBy({ top: box.top - 90, behavior: 'instant' });
  }, text);
};

export default {
  title: '/metrics і перші запити',
  subtitle: 'Що саме збирає Prometheus',
  module: 'Моніторинг ASP.NET',
  forward: [9090],
  locale: 'en-US',
  timeout: 40000,
  async setup(s, page) {
    await zoomed(page, `${PROM}/metrics`, 1.35, 1500);
  },
  steps: [
    { say: 'Подивимось, що саме віддає ціль і як ці дані виглядають у Prometheus.', speak: 'Подивимось, що саме віддає ціль і як ці дані виглядають у прометеусі.', title: true },
    {
      say: 'Це сторінка /metrics самого Prometheus. Звичайний текст: опис, тип і ряди, по одному в рядку.',
      speak: 'Це сторінка метрик самого прометеуса. Звичайний текст: опис, тип і ряди, по одному в рядку.',
      async run(s, page) {
        await find(page, '# HELP prometheus_http_requests_total');
      },
      pause: 2000,
    },
    {
      say: 'Гістограма складається з кошиків. Мітка le це верхня межа кошика.',
      speak: 'Гістограма складається з кошиків. Мітка показує верхню межу кожного з них.',
      async run(s, page) {
        await find(page, '# HELP prometheus_http_request_duration_seconds');
      },
      pause: 2000,
    },
    {
      say: 'Тепер вебінтерфейс. Запит up повертає по одному ряду на кожну ціль. Одиниця означає, що збір вдався.',
      speak: 'Тепер веб інтерфейс. Запит ап повертає по одному ряду на кожну ціль. Одиниця означає, що збір вдався.',
      async run(s, page) {
        await zoomed(page, query('up'));
      },
      pause: 1500,
    },
    {
      say: 'Ряди однієї метрики відрізняються мітками: код відповіді та обробник.',
      async run(s, page) {
        await zoomed(page, query('prometheus_http_requests_total > 0'), 1.2);
      },
      pause: 2000,
    },
    {
      say: 'Вкладка Graph малює значення в часі. Ось пам’ять, доступна на машині з exporter.',
      speak: 'Друга вкладка малює значення в часі. Ось доступна пам’ять машини.',
      async run(s, page) {
        await zoomed(page, query('node_memory_MemAvailable_bytes', 'graph', '&g0.range_input=5m'), 1, 3000);
      },
      pause: 2000,
    },
  ],
};
