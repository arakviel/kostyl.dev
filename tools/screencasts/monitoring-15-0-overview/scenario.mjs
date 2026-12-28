import { open, quiet, file, lines, unspot, newTerminal, run, terminal } from '../monitoring-15-common.mjs';

export default {
  title: 'Огляд демо-проєкту',
  subtitle: 'GoAlert, Grafana і «телефони» команди',
  module: 'Моніторинг ASP.NET',
  forward: [8089],
  locale: 'en-US',
  timeout: 90000,
  async setup(s) {
    await open(s);
    await quiet(s);
    await file(s, 'compose.yaml');
    await s.wait(8000);
    await s.command('Notifications: Clear All Notifications');
    await s.command('View: Close All Editors');
    await newTerminal(s);
    await terminal(s, 'docker compose down -v >/dev/null 2>&1; rm -f .env', 15000);
    await s.command('Terminal: Kill All Terminals');
  },
  steps: [
    { say: 'Розберемо проєкт: правила Grafana тепер доходять не в чат, а до конкретної людини.', speak: 'Розберемо проєкт: правила графани тепер доходять не в чат, а до конкретної людини.', title: true },
    {
      say: 'До магазину й Grafana додаються GoAlert зі своєю базою та отримувач, який замінює телефони.',
      speak: 'До магазину й графани додаються гоалерт зі своєю базою та отримувач, який замінює телефони.',
      async run(s) {
        await file(s, 'compose.yaml');
        await lines(s, 'hooks:', 'condition: service_healthy');
      },
    },
    {
      say: 'Скрипт налаштування запускає стек і створює першого адміністратора.',
      async run(s) {
        await file(s, 'setup.sh');
        await lines(s, 'docker compose up -d --build', 'dotnet run seed.cs');
      },
    },
    {
      say: 'Далі через API створюються люди, розклад, ескалація та сервіс із ключем для Grafana.',
      speak: 'Далі через програмний інтерфейс створюються люди, розклад, ескалація та сервіс із ключем для графани.',
      async run(s) {
        await file(s, 'seed.cs');
        await lines(s, 'var policy =', '"grafana",');
      },
    },
    {
      say: 'Запускаємо.',
      async run(s) {
        await unspot(s);
        await newTerminal(s);
        await run(s, 'sh setup.sh', 70000);
      },
      pause: 2500,
    },
  ],
};
