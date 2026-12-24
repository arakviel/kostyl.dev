# Стан проєкту після лекції «Власний Roslyn-аналізатор»

Лекція: https://kostyl.dev/csharp/aspnet/quality/custom-analyzer

Нове порівняно зі станом після лекції 05:

- `analyzers/` — правила TM0001 (endpoint без імені) з виправленням і TM0002 (повторене ім'я);
- `tests/TaskManager.Analyzers.Tests/` — чотири тести правил;
- `src/TaskManager.Api/` — аналізатор підключено, усі endpoint-и отримали `WithName`;
- `global.json` — `dotnet test` через Microsoft.Testing.Platform.

Повна копія проєкту:

```bash
./apply.sh ~/tm-analyzer
cd ~/tm-analyzer && dotnet test
```
