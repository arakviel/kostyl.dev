# 10. Наслідування

Приклади до лекції `content/01.csharp/02.oop/10.inheritance.md`. Виводи отримано на .NET SDK 10.0.404 (macOS, arm64, Apple M4 Pro); IL `il-inheritance.cs` перевірено також на SDK 11.0.100. Запуск усіх прикладів: `../run-all.sh 10-inheritance`; приклад C# 15 потребує SDK 11 і запускається в папці `net11/`.

| Файл | Що показує |
|---|---|
| `duplication.cs`, `inheritance.cs` | навіщо потрібен базовий клас |
| `hierarchy.cs` | ланцюжок до `System.Object` |
| `base-constructor.cs`, `primary-base.cs` | виклик `base(...)` |
| `construction-order.cs` | порядок створення об'єкта |
| `upcast.cs`, `downcast.cs` | перетворення вгору й униз, `is`, `as` |
| `protected.cs` | `protected set` |
| `hiding.cs`, `hiding-inside-base.cs` | `new` і вибір методу за типом змінної |
| `overload-inheritance.cs` | перевантаження в базовому й похідному класі |
| `composition.cs` | наслідування проти композиції |
| `il-inheritance.cs` | IL: `castclass`, `isinst`, `call` |
| `net11/closed.cs` | `closed`-клас (C# 15) |
| `errors/` | CS0122, CS1721, CS7036, CS1729, CS0266, CS0030, CS0553, CS0554, CS0272, CS1540, CS0108, CS0109, CS0509 |
| `tasks/` | розв'язки міні-завдань «Спробуйте» |
| `practice/` | розв'язки практичних завдань |
