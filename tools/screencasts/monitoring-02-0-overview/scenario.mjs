import { open, quiet, file, lines, unspot, terminal, newTerminal, run, PS } from '../monitoring-02-common.mjs';

export default {
  title: 'Огляд демо-проєкту',
  subtitle: 'Два API за балансувальником',
  module: 'Моніторинг ASP.NET',
  forward: [8089],
  locale: 'en-US',
  timeout: 60000,
  async setup(s) {
    await open(s);
    await quiet(s);
    // розширення C# вантажиться за кадром, щоб його повідомлення не потрапили в запис
    await file(s, 'Program.cs');
    await s.wait(12000);
    await s.command('Notifications: Clear All Notifications');
    await s.command('View: Close All Editors');
  },
  steps: [
    { say: 'Розберемо проєкт: два однакові API, балансувальник, база даних і кеш.', speak: 'Розберемо проєкт: два однакові а пі ай, балансувальник, база даних і кеш.', title: true },
    {
      say: 'У папці Api лежить застосунок, у haproxy налаштування балансувальника, а compose.yaml запускає все разом.',
      speak: 'У папці а пі ай лежить застосунок, у папці проксі налаштування балансувальника, а файл компоуз запускає все разом.',
      async run(s, page) {
        await s.click(page.locator('.explorer-viewlet .monaco-list-row').filter({ hasText: /^Api$/ }));
        await s.spot(page.locator('.part.sidebar'), 0);
      },
    },
    {
      say: 'Копії api1 та api2 збираються з одного образу. Відрізняються лише іменем, щоб було видно, хто відповів.',
      speak: 'Копії перша та друга збираються з одного образу. Відрізняються лише іменем, щоб було видно, хто відповів.',
      async run(s) {
        await file(s, 'compose.yaml');
        await lines(s, 'api1:', 'INSTANCE: api-2');
      },
    },
    {
      say: 'Балансувальник це HAProxy. Зовні доступні два порти: 5090 для запитів і 8404 для сторінки стану.',
      speak: 'Балансувальник це ейч ей проксі. Зовні доступні два порти: перший для запитів і другий для сторінки стану.',
      async run(s) {
        await lines(s, 'image: haproxy', '- api2');
      },
    },
    {
      say: 'База PostgreSQL і кеш Redis мають власні перевірки, і API чекає на них перед стартом.',
      speak: 'База постґре ес кю ель і кеш редіс мають власні перевірки, і а пі ай чекає на них перед стартом.',
      async run(s) {
        await lines(s, 'image: postgres', 'retries: 30');
      },
    },
    {
      say: 'У налаштуваннях HAProxy головне одне: кожні дві секунди він питає кожну копію, чи вона готова.',
      speak: 'У налаштуваннях ейч ей проксі головне одне: кожні дві секунди він питає кожну копію, чи вона готова.',
      async run(s) {
        await file(s, 'haproxy.cfg');
        await lines(s, 'backend api', 'server api-2');
      },
    },
    {
      say: 'У Program.cs реєструються три перевірки: база, кеш і власна, для ручного виведення копії.',
      speak: 'У файлі програм реєструються три перевірки: база, кеш і власна, для ручного виведення копії.',
      async run(s) {
        await file(s, 'Program.cs');
        await lines(s, 'AddHealthChecks()', 'AddCheck<DrainHealthCheck>');
      },
    },
    {
      say: 'Далі три endpoints: live, ready і детальний звіт health.',
      speak: 'Далі три адреси: лайв, реді і детальний звіт хелс.',
      async run(s) {
        await lines(s, '// Liveness', 'ResponseWriter');
      },
    },
    {
      say: 'Власна перевірка проста: якщо є файл /tmp/drain, копія повідомляє, що не готова.',
      speak: 'Власна перевірка проста: якщо є файл дрейн, копія повідомляє, що не готова.',
      async run(s) {
        await file(s, 'DrainHealthCheck.cs');
        await lines(s, 'var result', 'Task.FromResult');
      },
    },
    {
      say: 'Products.cs бере список товарів з кешу, а якщо кеш недоступний, читає з бази.',
      speak: 'Файл продуктів бере список товарів з кешу, а якщо кеш недоступний, читає з бази.',
      async run(s) {
        await file(s, 'Products.cs');
        await lines(s, 'public async Task<(string[]', 'return (await ReadAsync(), "database");');
      },
    },
    {
      say: 'Запускаємо все однією командою і дивимось на стан контейнерів.',
      async run(s) {
        await newTerminal(s);
        await terminal(s, 'docker compose up -d', 4000);
        await run(s, PS, 2500);
      },
      pause: 1500,
    },
    {
      say: 'Запитаємо список товарів двічі. Відповідають різні копії: балансувальник ділить запити по черзі.',
      async run(s) {
        await run(s, 'curl localhost:5090/products; echo; curl localhost:5090/products', 2000);
      },
      pause: 1500,
    },
  ],
};
