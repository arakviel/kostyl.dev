# Стан проєкту після лекції «Інспекція рішення»

Лекція: https://kostyl.dev/csharp/aspnet/quality/code-inspection

Нове порівняно зі станом після лекції 06:

- `dotnet-tools.json` — локальний інструмент `jb` (InspectCode);
- `tools/inspect.cs` — запуск інспекції з кодом виходу для CI;
- виправлені зауваження InspectCode: `init` у сутностях, `[UsedImplicitly]`, простір імен code fix;
- видалений клас `ApiKeys`, яким ніхто не користувався.

Повна копія проєкту:

```bash
./apply.sh ~/tm-inspection
cd ~/tm-inspection && dotnet tool restore && dotnet run tools/inspect.cs
```
