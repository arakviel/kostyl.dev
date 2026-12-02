# 02. Методи класу й модифікатори доступу

Приклади до лекції `content/01.csharp/02.oop/02.methods-access.md`. Виводи отримано на .NET SDK 10.0.404 (macOS, arm64, Apple M4 Pro); `account.cs`, `leak.cs`, `method-on-null.cs` і IL з `il-call.cs` перевірено також на SDK 11.0.100. Запуск усіх file-based прикладів: `../run-all.sh 02-methods`.

| Файл | Що показує |
|---|---|
| `first-method.cs` | метод екземпляра: `Area`, `Perimeter`, `Scale`, `Describe` |
| `this-keyword.cs` | `this` для поля з тим самим іменем, `return this`, `this` як аргумент |
| `method-on-null.cs` | виклик методу через `null`: виняток до входу в метод |
| `static-methods.cs` | статичні методи, фабричний метод `Square` |
| `overloading.cs` | перевантаження `Scale` |
| `expression-bodied.cs` | методи-вирази |
| `account-open.cs` | public-поле без захисту: баланс стає від'ємним |
| `account.cs` | інкапсуляція: private-поля, методи з перевірками, private-метод `Log` |
| `class-level-private.cs` | `private` діє на рівні класу, а не об'єкта |
| `leak.cs` | витік внутрішнього списку через метод |
| `il-call.cs` | IL: `call` для статичних і `callvirt` для методів екземпляра |
| `internal-demo/` | `core` (бібліотека), `app` (застосунок), `app-error` (спроба звернутися до `internal`); запуск `dotnet run` у папці `app`, збирання `dotnet build` у `app-error` |
| `errors/` | CS0120 (двічі), CS0122 (двічі) |
| `tasks/` | розв'язки міні-завдань «Спробуйте» |
| `practice/` | розв'язки практичних завдань |

Папки `bin/` і `obj/` не зберігаються.
