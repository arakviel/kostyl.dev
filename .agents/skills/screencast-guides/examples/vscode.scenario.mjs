// VS Code Web. Перед записом на Mac: `sh tools/vscode-shots/serve.sh` (порт 8089) і демо-папка у /tmp
// (копія, бо редактор змінює файли; у ній .vscode/settings.json з tools/vscode-shots/settings.json).
const FOLDER = '/tmp/kostyl-cast-demo';

export default {
  title: 'Перехід до рядка у VS Code',
  subtitle: 'Відкрити файл і стрибнути в потрібне місце з клавіатури',
  module: 'VS Code',
  forward: [8089],
  locale: 'en-US', // з українською локаллю VS Code Web показує ламаний переклад
  async setup(s) {
    await s.code(FOLDER);
  },
  steps: [
    { say: 'Покажемо, як швидко відкрити файл і перейти до потрібного рядка.', title: true },
    {
      say: 'Натисніть «Control P» і почніть вводити назву файлу.',
      speak: 'Натисніть контрол пе і почніть вводити назву файлу.',
      async run(s) {
        await s.press('Control+P');
        await s.page.keyboard.type('Program', { delay: 90 });
        await s.wait(900);
        await s.page.keyboard.press('Enter');
      },
    },
    {
      say: 'Комбінація «Control G» переносить до рядка за його номером.',
      speak: 'Комбінація контрол ґе переносить до рядка за його номером.',
      async run(s) {
        await s.press('Control+G');
        await s.page.keyboard.type('3', { delay: 120 });
        await s.page.keyboard.press('Enter');
      },
    },
  ],
};
