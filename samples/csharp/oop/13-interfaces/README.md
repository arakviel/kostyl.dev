# 13. Інтерфейси

Приклади до лекції `content/01.csharp/02.oop/13.interfaces.md`. Виводи отримано на .NET SDK 10.0.404 (macOS, arm64, Apple M4 Pro); IL `il-interfaces.cs` перевірено також на SDK 11.0.100. Запуск усіх прикладів: `../run-all.sh 13-interfaces`.

| Файл | Що показує |
|---|---|
| `problem.cs`, `interface.cs` | навіщо потрібен інтерфейс |
| `members.cs` | властивості й методи в інтерфейсі |
| `interface-type.cs`, `capability.cs` | інтерфейс як тип, `is` |
| `several.cs`, `interface-inheritance.cs` | кілька інтерфейсів, розширення |
| `explicit.cs` | явна реалізація |
| `class-inheritance.cs`, `abstract-implements.cs` | інтерфейси й наслідування класів |
| `replaceable.cs` | залежність від інтерфейсу |
| `sort-error.cs`, `comparable.cs`, `comparer.cs` | `IComparable<T>`, `IComparer<T>` |
| `equatable.cs`, `enumerable.cs` | `IEquatable<T>`, `IEnumerable<T>` |
| `il-interfaces.cs` | IL: `implements`, `final virtual`, `.override` |
| `errors/` | CS0525, CS0535, CS0737, CS1722, CS0738, CS0144, CS1061, CS0106 |
| `tasks/` | розв'язки міні-завдань «Спробуйте» |
| `practice/` | розв'язки практичних завдань |
