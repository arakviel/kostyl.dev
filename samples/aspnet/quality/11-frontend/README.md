# Стан проєкту після лекції «Якість фронтенду»

Лекція: https://kostyl.dev/csharp/aspnet/quality/frontend-quality

Нове порівняно зі станом після лекції 10:

- React-інтерфейс у `web/`;
- `web/.oxfmtrc.json` — форматування oxfmt, згенеровані типи виключені;
- `web/.oxlintrc.json` — правила oxlint, зокрема ті, що читають типи;
- `npm run check` — форматування, лінтер, knip і перевірка типів;
- `draft/` — перший варіант інтерфейсу з помилками, які знаходять інструменти.

Потрібен Node.js 24 або новіший.

```bash
./apply.sh ~/tm-frontend
cd ~/tm-frontend/web
npm install
npm run check
```

Щоб побачити помилки, скопіюйте вміст `draft/` поверх проєкту та запустіть перевірку ще раз.

Запуск інтерфейсу: API слухає `http://localhost:5197` (`dotnet run --project src/TaskManager.Api`), інтерфейс — `npm run dev`.
