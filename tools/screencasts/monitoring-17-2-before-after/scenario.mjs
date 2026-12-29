import { login, profile, CPU, GRAFANA } from '../monitoring-17-common.mjs';

export default {
  title: 'Порівнюємо до і після',
  subtitle: 'Diff flame graph',
  module: 'Моніторинг ASP.NET',
  forward: [3000],
  locale: 'en-US',
  timeout: 90000,
  // Перед записом: демо попрацювало з помилками, далі `FIXED=true docker compose up -d shop`
  // і ще чотири хвилини. FIX_TIME нижче — час увімкнення виправлення (date +%s).
  async setup(s, page) {
    const fix = Number(process.env.FIX_TIME) || Math.floor(Date.now() / 1000) - 240;
    const now = Math.floor(Date.now() / 1000);
    await login(page);
    await page.goto(`${GRAFANA}/a/grafana-pyroscope-app/explore?` + new URLSearchParams({
      explorationType: 'diff-flame-graph',
      'var-dataSource': 'pyroscope',
      'var-serviceName': 'shop',
      'var-profileMetricId': CPU,
      from: String((fix - 230) * 1000),
      to: String(now * 1000),
      diffFrom: String((fix - 200) * 1000),
      diffTo: String((fix - 5) * 1000),
      'diffFrom-2': String((now - 200) * 1000),
      'diffTo-2': String(now * 1000),
    }));
    await page.getByText('Diff flame graph for shop').waitFor();
    await page.waitForTimeout(5000);
  },
  steps: [
    { say: 'Виправили звіт і обмежили кеш. Порівняємо профілі.', title: true },
    {
      say: 'Угорі видно абсолютні значення: процесора стало приблизно в чотири рази менше.',
      async run(s) {
        await s.move({ x: 225, y: 405 });
        await s.wait(1200);
        await s.move({ x: 1230, y: 425 });
        await s.wait(1300);
      },
      pause: 2500,
    },
    {
      say: 'Нижче порівняння часток: зелений повільний звіт майже зник.',
      async run(s, page) {
        await page.mouse.wheel(0, 500);
        await s.wait(1000);
        await s.move({ x: 1140, y: 344 });
        await s.wait(2000);
      },
      pause: 3000,
    },
    {
      say: 'Червоне не означає, що цей код подорожчав: його частка зросла лише тому, що решта зменшилася.',
      async run(s) {
        await s.move({ x: 882, y: 405 });
        await s.wait(2500);
      },
      pause: 3000,
    },
  ],
};
