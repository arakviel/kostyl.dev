# Стан проєкту після лекції «Безпека коду й пакетів»

Лекція: https://kostyl.dev/csharp/aspnet/quality/security

Тут лише файли, які змінюються порівняно зі станом після лекції 04:

- `Directory.Packages.props` — додано SonarAnalyzer.CSharp;
- `Directory.Build.props` — увімкнено всі вбудовані правила безпеки;
- `TaskSearch.cs` — прибрано SQL-ін'єкцію;
- `Program.cs` — асинхронні виклики запуску.

Повна копія проєкту:

```bash
./apply.sh ~/tm-security
```
