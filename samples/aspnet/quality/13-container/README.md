# Стан проєкту після лекції «Якість контейнера»

Лекція: https://kostyl.dev/csharp/aspnet/quality/container-quality

Нове порівняно зі станом після лекції 12:

- `Dockerfile` — фронтенд і API в одному образі на chiseled-образі ASP.NET Core;
- `.dockerignore` і `.trivyignore`;
- `docker-compose.yml` — крім бази, запускає застосунок;
- API віддає зібраний фронтенд із `wwwroot`;
- `tools/container.cs` — Hadolint, перевірка конфігурації, build і пошук уразливостей;
- `draft/Dockerfile` — перший варіант із помилками, які знаходять інструменти.

Потрібен Docker.

```bash
./apply.sh ~/tm-container
cd ~/tm-container
dotnet run tools/container.cs
docker compose up
```

Застосунок відкриється на http://localhost:8080.
