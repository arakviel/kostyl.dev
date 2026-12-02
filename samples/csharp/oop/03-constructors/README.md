# 03. Конструктори й ініціалізація

Приклади до лекції `content/01.csharp/02.oop/03.constructors.md`. Виводи отримано на .NET SDK 10.0.404 (macOS, arm64, Apple M4 Pro); IL `il-constructor.cs` перевірено також на SDK 11.0.100. Запуск усіх прикладів: `../run-all.sh 03-constructors`.

| Файл | Що показує |
|---|---|
| `default-constructor.cs` | конструктор за замовчуванням, об'єкт без перевірених даних |
| `first-constructor.cs` | власний конструктор з параметрами |
| `validation.cs` | перевірка даних у конструкторі, виняток під час `new` |
| `overloads-duplicated.cs` | перевантажені конструктори з дублюванням |
| `chaining.cs` | `this(...)`: єдиний головний конструктор |
| `optional-parameters.cs` | необов'язкові й іменовані параметри в конструкторі |
| `init-order.cs` | порядок початкових значень полів і тіл конструкторів |
| `private-constructor.cs` | закритий конструктор і фабричні методи `Parse`, `Free` |
| `copy-constructor.cs` | конструктор копіювання, глибока й поверхнева копія |
| `primary-constructor.cs` | первинні конструктори (C# 12) |
| `object-initializer.cs` | ініціалізатор об'єкта після конструктора |
| `required.cs` | `required`-поля (C# 11) |
| `il-constructor.cs` | IL конструктора: початкові значення полів, виклик `Object::.ctor` |
| `errors/` | CS7036, CS0542, CS0236, CS0122, CS8862, CS9035 |
| `tasks/` | розв'язки міні-завдань «Спробуйте» |
| `practice/` | розв'язки практичних завдань |
