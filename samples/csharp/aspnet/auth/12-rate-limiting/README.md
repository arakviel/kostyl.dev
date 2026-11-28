# Rate Limiting та Throttling в ASP.NET Core

Демонстраційний ASP.NET Core Minimal API проєкт (.NET 10 + SQLite) та інтеграційні тести для лекції `content/01.csharp/11.aspnet/03.auth/12.rate-limiting.md`.

## Запуск сервера

```bash
cd RateLimitingDemo
dotnet run --urls http://localhost:5120
```

База `rate-limiting-demo.db` створюється автоматично при першому запуску та наповнюється тестовими користувачами і API-ключами.

Для ручної перевірки відкрийте `RateLimitingDemo/RateLimitingDemo.http` у Rider, Visual Studio або VS Code (REST Client).

## Запуск тестів

```bash
dotnet test RateLimitingDemo.Tests/RateLimitingDemo.Tests.csproj
```
