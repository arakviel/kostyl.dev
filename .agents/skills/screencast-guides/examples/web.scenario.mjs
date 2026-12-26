// Вебінтерфейс: тут крихітна демо-сторінка з репозиторію. Для застосунку на Mac додайте
// `forward: [порт]` і відкривайте http://localhost:<порт>.
export default {
  title: 'Форма у вебзастосунку',
  subtitle: 'Приклад: курсор, клік, набір тексту та підсвічування',
  module: 'Web',
  async setup(s, page) {
    await page.goto('http://localhost:8765/.agents/skills/screencast-guides/examples/demo.html');
  },
  steps: [
    { say: 'Покажемо, як заповнити форму в застосунку.', title: true },
    {
      say: 'Введіть назву нотатки в поле.',
      async run(s, page) {
        await s.type(page.getByLabel('Назва нотатки'), 'План на тиждень');
      },
    },
    {
      say: 'Натисніть «Зберегти», і нотатка з’явиться в списку.',
      async run(s, page) {
        await s.click(page.getByRole('button', { name: 'Зберегти' }));
        await s.spot(page.getByRole('list'));
        await s.at(1);
        await s.spot(null);
      },
    },
  ],
};
