import { GRAFANA, login, tallEditor, explore } from '../monitoring-13-common.mjs';

export default {
  title: 'Розбір інциденту',
  subtitle: 'Від графіка до причини',
  module: 'Моніторинг ASP.NET',
  forward: [3000],
  locale: 'en-US',
  timeout: 90000,
  // Перед записом: кілька хвилин навантаження, потім BANK_SLOW_ABOVE=3000 і ще 3 хвилини.
  async setup(s, page) {
    await tallEditor(page);
    await page.addInitScript(() => localStorage.setItem('grafana.navigation.docked', 'false'));
    await login(page);
    await page.goto(`${GRAFANA}/d/shop?from=now-10m&to=now`);
    await page.getByTestId('data-testid Exemplar marker').first().waitFor();
    await page.waitForTimeout(4000);
  },
  steps: [
    { say: 'Щось зламалося в магазині. Знайдемо причину, маючи тільки Grafana.', speak: 'Щось зламалося в магазині. Знайдемо причину, маючи тільки графану.', title: true },
    {
      say: 'На дашборді зросла частка помилок і тривалість замовлень. Кількість запитів не змінилася.',
      async run(s) {
        await s.wait(1000);
      },
      pause: 3000,
    },
    {
      say: 'У логах пара повідомлень: банк не відповів, і магазин не зміг провести платіж.',
      async run(s, page) {
        const title = page.getByText('Попередження та помилки').first();
        await title.scrollIntoViewIfNeeded();
        await page.mouse.wheel(0, 600);
        await s.wait(2000);
      },
      pause: 2500,
    },
    {
      say: 'Відкриваємо трасу найповільнішого запиту просто з графіка.',
      async run(s, page) {
        await page.mouse.wheel(0, -2000);
        await s.wait(1500);
        const boxes = [];
        for (const marker of await page.getByTestId('data-testid Exemplar marker').all()) boxes.push(await marker.boundingBox());
        // найвищий «ряд» із кількох ромбів (поодинокий викид пропускаємо), з нього недавній, але не останній
        const levels = {};
        for (const b of boxes) (levels[Math.round(b.y / 6)] ??= []).push(b);
        const row = Object.values(levels).filter((r) => r.length >= 5).sort((a, b) => a[0].y - b[0].y)[0] ?? boxes;
        const box = row.sort((a, b) => a.x - b.x).at(-4);
        await s.move({ x: box.x + box.width / 2, y: box.y + box.height / 2 });
        await s.wait(1500);
        await s.click(page.getByText('Query with Tempo'));
        await s.wait(4000);
      },
      pause: 2500,
    },
    {
      say: 'Увесь час забирає виклик банку. Чи всі платежі такі? Виведемо суми невдалих.',
      async run(s, page) {
        await page.goto(explore('tempo', 'tempo', {
          queryType: 'traceql', limit: 20, tableType: 'spans',
          query: '{ name = "call bank" && status = error } | select(span.payment.amount)',
        }));
        await s.wait(5000);
      },
      pause: 3000,
    },
    {
      say: 'Усі понад три тисячі. Перевіряємо на всіх логах: мінімальна сума серед невдалих.',
      async run(s, page) {
        await page.goto(explore('loki', 'loki', {
          queryType: 'range', editorMode: 'code',
          expr: 'min by (service_name) (min_over_time({service_name="payment"} |= "Bank timeout" | json amount="Amount" | unwrap amount [1m]))',
        }));
        await s.wait(5000);
      },
      pause: 3000,
    },
    {
      say: 'Нижче трьох тисяч вона не опускається. Причина знайдена: банк не відповідає на великі платежі.',
      async run(s) {
        await s.wait(1000);
      },
      pause: 3000,
    },
  ],
};
