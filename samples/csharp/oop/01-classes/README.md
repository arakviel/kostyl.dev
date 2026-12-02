# 01. Класи й об'єкти

Приклади до лекції `content/01.csharp/02.oop/01.classes-objects.md`. Виводи отримано на .NET SDK 10.0.404 (macOS, arm64, Apple M4 Pro). Заміри `memory-size.cs` запускайте в Release: `dotnet run -c Release memory-size.cs`. Запуск усіх прикладів: `../run-all.sh 01-classes`.

| Файл | Що показує |
|---|---|
| `first-class.cs` | клас `Book`, `new`, доступ до полів |
| `field-defaults.cs` | значення за замовчуванням для полів різних типів |
| `reference-semantics.cs` | присвоєння копіює посилання; `==`, `Equals`, `ReferenceEquals` |
| `pass-to-method.cs` | передавання об'єкта в метод: `Increment`, `Replace`, `Swap` |
| `null-reference.cs` | `null`, `NullReferenceException`, `?.`, `??`, масив об'єктів |
| `objects-in-collections.cs` | об'єкти в `List` і `Dictionary` як посилання |
| `object-type.cs` | `GetType`, `ToString` за замовчуванням, `is`, `object` |
| `lifetime.cs` | `WeakReference`, `GC.Collect`, недосяжний об'єкт |
| `memory-size.cs` | розмір об'єкта в купі (24, 32, 40 байт) |
| `errors/` | CS0165, CS8618, CS8600, CS1061, CS0029 |
| `tasks/` | розв'язки міні-завдань «Спробуйте» |
| `practice/` | розв'язки практичних завдань |
