// Термінал із голосом: справжній запис з public/casts, кожна репліка веде одну команду.
export default {
  title: 'git pull --rebase',
  subtitle: 'Як отримати чужі зміни й зберегти лінійну історію',
  module: 'Git',
  async setup(s) {
    await s.terminal('/public/casts/tools/git/conflicts-and-recovery/divergent-histories/02-pull-rebase.cast', 'dev-notes');
  },
  steps: [
    { say: 'Розберемо, як отримати чужі зміни без зайвого коміту злиття.', title: true },
    {
      say: 'Спершу змінюємо один рядок у своєму файлі.',
      async run(s) {
        await s.run();
      },
    },
    {
      say: 'Фіксуємо зміну окремим комітом.',
      async run(s) {
        await s.run();
      },
    },
  ],
};
