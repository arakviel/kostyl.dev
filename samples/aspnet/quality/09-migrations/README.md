# Стан проєкту після лекції «Безпечні міграції»

Лекція: https://kostyl.dev/csharp/aspnet/quality/safe-migrations

Нове порівняно зі станом після лекції 08:

- задача отримала дедлайн `DueDate`;
- дві міграції: стовпець і окремо індекс, створений `CONCURRENTLY`;
- `tools/migrations.cs` — перевірка, що модель і міграції збігаються, та Squawk для SQL нових міграцій;
- `.squawk.toml` — налаштування лінтера.

Потрібен [Squawk](https://squawkhq.com/docs/) 2.76.0 у `PATH`.

```bash
./apply.sh ~/tm-migrations
cd ~/tm-migrations && dotnet tool restore && dotnet build
dotnet run tools/migrations.cs -- RequireTaskText
```
