import { open, quiet, run, shop, quit, terminal, COUNTERS } from '../monitoring-03-common.mjs';

export default {
  title: 'Вбудовані метрики',
  subtitle: '.NET вимірює багато без жодного рядка коду',
  module: 'Моніторинг ASP.NET',
  forward: [8089],
  locale: 'en-US',
  timeout: 90000,
  async setup(s) {
    await open(s);
    await quiet(s);
    await shop(s);
  },
  steps: [
    { say: 'Перш ніж писати власні метрики, подивимось, що .NET уже вимірює сам.', speak: 'Перш ніж писати власні метрики, подивимось, що дот нет уже вимірює сам.', title: true },
    {
      say: 'Магазин запущений. Подамо двадцять замовлень за секунду у фоні.',
      async run(s) {
        await run(s, 'dotnet run load.cs 20 120 >/dev/null 2>&1 &', 3000);
      },
    },
    {
      say: 'Під’єднуємо dotnet-counters до процесу Shop і вибираємо метрики ASP.NET Core.',
      speak: 'Під’єднуємо дот нет каунтерс до процесу і вибираємо метрики веб застосунку.',
      async run(s) {
        await run(s, `${COUNTERS} Microsoft.AspNetCore.Hosting,Microsoft.AspNetCore.Routing`, 9000);
      },
    },
    {
      say: 'Тривалість запитів за маршрутом і кодом відповіді, кількість активних запитів. Усе це без нашого коду.',
      pause: 2000,
    },
    {
      say: 'Але тривалість майже нульова: API лише кладе замовлення в чергу. Про обробку ці метрики не знають.',
      speak: 'Але тривалість майже нульова: сервіс лише кладе замовлення в чергу. Про обробку ці метрики не знають.',
      pause: 2000,
    },
    {
      say: 'Тепер середовище виконання: System.Runtime.',
      speak: 'Тепер метрики середовища виконання.',
      async run(s) {
        await quit(s);
        await run(s, `${COUNTERS} System.Runtime`, 9000);
      },
    },
    {
      say: 'Тут пам’ять, збирання сміття, процесорний час і пул потоків. Ці числа пояснюють, чому застосунок гальмує.',
      pause: 2500,
    },
    {
      say: 'Клавіша q закриває інструмент. Застосунок при цьому працює далі.',
      speak: 'Клавіша к’ю закриває інструмент. Застосунок при цьому працює далі.',
      async run(s) {
        await quit(s);
        await terminal(s, 'clear', 500);
      },
      pause: 1000,
    },
  ],
};
