import { open, quiet, newTerminal, run, terminal, LOGS } from '../monitoring-09-common.mjs';

export default {
  title: 'Шаблони, поля та рівні',
  subtitle: 'Чому лог це подія, а не рядок',
  module: 'Моніторинг ASP.NET',
  forward: [8089],
  locale: 'en-US',
  timeout: 90000,
  async setup(s) {
    await open(s);
    await quiet(s);
    await newTerminal(s);
    await terminal(s, 'docker compose up -d --force-recreate >/dev/null 2>&1; sleep 3; sh orders.sh >/dev/null', 12000);
    await s.command('Terminal: Kill All Terminals');
    await s.command('View: Close All Editors');
    await newTerminal(s);
    await s.command('View: Toggle Maximized Panel');
  },
  steps: [
    { say: 'Подивимось, що дають структуровані логи на практиці.', title: true },
    {
      say: 'У контейнері кожна подія це один рядок JSON. Знайдемо всі записи відхиленого замовлення за його ідентифікатором.',
      speak: 'У контейнері кожна подія це один рядок у форматі джейсон. Знайдемо всі записи відхиленого замовлення за його ідентифікатором.',
      async run(s) {
        await run(s, `${LOGS} | grep demo-declined | cut -c1-160`, 3000);
      },
      pause: 2500,
    },
    {
      say: 'Тепер той самий факт двома способами. Текст однаковий, але поле OrderId є лише в записі, зробленому шаблоном.',
      speak: 'Тепер той самий факт двома способами. Текст однаковий, але поле з номером замовлення є лише в записі, зробленому шаблоном.',
      async run(s) {
        await run(s, 'curl -s localhost:5111/compare/7', 1500);
        await run(s, `${LOGS} | grep viewed | grep -oE '"@m":"[^}]*"@i":"[^"]+"|"OrderId":[0-9]+'`, 3000);
      },
      pause: 2500,
    },
    {
      say: 'Увімкнемо середовище розробки: вивід стає читабельним і з’являються записи рівня Debug.',
      speak: 'Увімкнемо середовище розробки: вивід стає читабельним і з’являються налагоджувальні записи.',
      async run(s) {
        await run(s, 'ENVIRONMENT=Development docker compose up -d', 6000);
        await run(s, 'sh orders.sh', 3000);
        await run(s, `${LOGS} | grep demo-big | cut -c1-150`, 3000);
      },
      pause: 2500,
    },
    {
      say: 'Номер картки замасковано, а пошти немає зовсім: правило задане один раз у конфігурації логера.',
      pause: 2000,
    },
  ],
};
