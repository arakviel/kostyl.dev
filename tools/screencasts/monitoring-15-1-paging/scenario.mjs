const GOALERT = 'http://localhost:8081';

export default {
  title: 'Від збою до чергового',
  subtitle: 'Алерт, ескалація, підтвердження',
  module: 'Моніторинг ASP.NET',
  forward: [8081],
  locale: 'en-US',
  timeout: 90000,
  // Перед записом: `sh setup.sh` на чистих томах, навантаження, `docker compose stop shop`,
  // далі зачекати 2–3 хвилини, доки відбудеться ескалація на другий крок.
  async setup(s, page) {
    await page.goto(GOALERT);
    await page.locator('input[name="username"]').fill('admin');
    await page.locator('input[name="password"]').fill('oncall-demo-pass');
    await page.getByRole('button', { name: /login|sign in/i }).click();
    await page.waitForTimeout(3000);
    await page.goto(`${GOALERT}/escalation-policies`);
    await page.getByText('Shop escalation').first().waitFor();
    await page.waitForTimeout(1500);
  },
  steps: [
    { say: 'Магазин зупинився вночі. Подивимось, хто про це дізнається і як.', title: true },
    {
      say: 'Політика ескалації: спочатку черговий за розкладом, за хвилину мовчання — тімлід.',
      async run(s, page) {
        await s.click(page.getByText('Shop escalation').first());
        await s.wait(3000);
      },
      pause: 2500,
    },
    {
      say: 'А ось алерт, який Grafana надіслала сама: мітки, опис і посилання на правило.',
      speak: 'А ось алерт, який графана надіслала сама: мітки, опис і посилання на правило.',
      async run(s, page) {
        await page.goto(`${GOALERT}/alerts?allServices=1`);
        await s.wait(2000);
        await s.click(page.getByText('Prometheus не може опитати').first());
        await s.wait(3000);
      },
      pause: 2500,
    },
    {
      say: 'У журналі подій видно, кому й коли надіслано сповіщення та коли спрацювала ескалація.',
      async run(s, page) {
        await page.getByText('Event Log').scrollIntoViewIfNeeded();
        await page.mouse.wheel(0, 600);
        await s.wait(3000);
      },
      pause: 3000,
    },
    {
      say: 'Підтверджуємо: тепер зрозуміло, хто займається, і нікого більше не будять.',
      async run(s, page) {
        await page.mouse.wheel(0, -2000);
        await s.wait(1000);
        await s.click(page.getByRole('button', { name: 'Acknowledge' }));
        await s.wait(3000);
      },
      pause: 2500,
    },
  ],
};
