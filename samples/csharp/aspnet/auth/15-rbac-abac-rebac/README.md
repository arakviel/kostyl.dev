# RBAC, ABAC та ReBAC в ASP.NET Core

Демонстраційний ASP.NET Core Minimal API проєкт (.NET 10 + SQLite) та інтеграційні тести для лекції `content/01.csharp/11.aspnet/03.auth/15.rbac-abac-rebac.md`.

## Запуск сервера

```bash
cd RbacAbacRebacDemo
dotnet run --urls http://localhost:5150
```

База `rbac-abac-rebac-demo.db` створюється автоматично при старті та заповнюється тестовими користувачами (`alice@corp.local`, `bob@corp.local`, `carol@corp.local`, `dave@corp.local`), документами й кортежами відносин.

Для ручної перевірки відкрийте `RbacAbacRebacDemo/RbacAbacRebacDemo.http` у Rider, Visual Studio або VS Code.

## Запуск тестів

```bash
dotnet test RbacAbacRebacDemo.Tests/RbacAbacRebacDemo.Tests.csproj
```
