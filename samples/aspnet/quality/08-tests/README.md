# Стан проєкту після лекції «Тести як quality gate»

Лекція: https://kostyl.dev/csharp/aspnet/quality/tests-gate

Нове порівняно зі станом після лекції 07:

- `tests/TaskManager.ArchitectureTests` — правила залежностей (ArchUnitNET);
- `tests/TaskManager.Api.Tests` — тести endpoint-ів із PostgreSQL у Testcontainers;
- `coverage.config`, `tools/test.cs` — усі тести, покриття та поріг 80 %;
- `tests/TaskManager.Api.Tests/stryker-config.json` — мутаційне тестування (Stryker.NET);
- виправлено знайдене тестами: перевірка довжини заголовка, `Domain` без залежності від EF Core;
- `draft/` — перші версії тестів із лекції (до того, як їх посилив Stryker.NET); `apply.sh` їх не копіює.

Повна копія проєкту (для тестів потрібен запущений Docker):

```bash
./apply.sh ~/tm-tests
cd ~/tm-tests && dotnet tool restore && dotnet run tools/test.cs
```

Без Docker тестам можна дати готову базу:

```bash
export TEST_DATABASE="Host=localhost;Port=54329;Database=taskmanager;Username=taskmanager;Password=taskmanager"
```
