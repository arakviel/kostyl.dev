import { GRAFANA, login, explore } from '../monitoring-01-common.mjs';

export default {
  title: 'Розслідуємо повільний checkout',
  subtitle: 'Метрики, потім логи, потім трейс',
  module: 'Моніторинг ASP.NET',
  forward: [3000],
  locale: 'en-US',
  timeout: 40000,
  async setup(s, page) {
    await login(page);
    await page.goto(`${GRAFANA}/d/shop?from=now-15m&to=now`);
    await page.locator('[data-viz-panel-key="panel-3"]').waitFor();
    await page.waitForTimeout(4000);
  },
  steps: [
    { say: 'Клієнти скаржаться на повільне оформлення замовлення. Знайдемо причину.', speak: 'Клієнти скаржаться на повільне оформлення замовлення. Знайдемо причину.', title: true },
    {
      say: 'Крок перший, метрики. Затримка p95 на /checkout близька до секунди.',
      speak: 'Крок перший, метрики. Затримка пе дев’яносто п’ять на чекаут близька до секунди.',
      async run(s, page) {
        await s.spot(page.locator('[data-viz-panel-key="panel-2"]'), 0);
      },
    },
    {
      say: 'Частка помилок невелика, але не нульова. Отже, частина клієнтів не може оформити замовлення.',
      async run(s, page) {
        await s.spot(page.locator('[data-viz-panel-key="panel-3"]'), 0);
      },
    },
    {
      say: 'Крок другий, логи. Залишаємо лише записи зі словом failed.',
      speak: 'Крок другий, логи. Залишаємо лише записи зі словом фейлд.',
      async run(s, page) {
        await s.spot(null);
        await page.goto(explore('loki', { expr: '{service_name="shop"} |= "failed"', queryType: 'range', editorMode: 'code' }));
        await s.wait(3500);
      },
    },
    {
      say: 'Відкриємо запис. Крім тексту він має поля: номер клієнта, тип винятку та trace_id.',
      speak: 'Відкриємо запис. Крім тексту він має поля: номер клієнта, тип винятку та ідентифікатор трейсу.',
      async run(s, page) {
        await s.click(page.getByText('Checkout failed for customer').first());
        await s.wait(1500);
      },
      pause: 1500,
    },
    {
      say: 'trace_id пов’язує запис із трейсом того самого запиту. Переходимо за посиланням.',
      speak: 'Ідентифікатор пов’язує запис із трейсом того самого запиту. Переходимо за посиланням.',
      async run(s, page) {
        const link = page.getByRole('link', { name: /^Trace: / }).first();
        await link.scrollIntoViewIfNeeded();
        await s.click(link);
        await s.wait(3500);
      },
    },
    {
      say: 'Крок третій, трейс. Запит тривав секунду й містить понад двісті звернень до бази.',
      speak: 'Крок третій, трейс. Запит тривав секунду й містить понад двісті звернень до бази.',
      async run(s, page) {
        // ліву панель закриваємо через меню «ще»
        await s.click(page.getByRole('button', { name: 'Show more items' }).first());
        await s.click(page.getByRole('button', { name: 'Close split pane' }).filter({ visible: true }).first());
        await s.wait(2500);
      },
      pause: 1500,
    },
    {
      say: 'Вони йдуть одне за одним, драбинкою: наступне починається лише після попереднього.',
      async run(s, page) {
        await page.getByRole('switch', { name: /^postgresql/ }).nth(6).scrollIntoViewIfNeeded();
        await s.page.mouse.move(720, 500);
        await s.page.mouse.wheel(0, 200);
        await s.wait(1500);
      },
      pause: 1500,
    },
    {
      say: 'Відкриємо один span і подивимось на його SQL-запит.',
      speak: 'Відкриємо один спен і подивимось на його ес кю ель запит.',
      async run(s, page) {
        await s.click(page.getByRole('switch', { name: /^postgresql/ }).nth(3));
        await s.wait(1000);
        const query = page.getByText('db.query.text');
        await query.scrollIntoViewIfNeeded();
        await s.spot(query.locator('xpath=ancestor::tr[1]'), 2);
      },
      pause: 2000,
    },
    {
      say: 'Той самий запит суми позицій виконується окремо для кожного замовлення. Це проблема N+1.',
      speak: 'Той самий запит суми позицій виконується окремо для кожного замовлення. Це проблема ен плюс один.',
      async run(s) {
        await s.wait(2500);
        await s.spot(null);
      },
      pause: 1500,
    },
    {
      say: 'Метрики показали, де і коли, логи — для кого, а трейс — чому. Виправлення: один запит замість сотень та індекс за order_id.',
      speak: 'Метрики показали, де і коли, логи, для кого, а трейс, чому. Виправлення: один запит замість сотень та індекс за ордер ай ді.',
      pause: 1500,
    },
  ],
};
