# 01. Generics (узагальнення)

Приклади до лекції `content/01.csharp/03.advanced-core/01.generics.md`. Виводи отримано на .NET SDK 10.0.404 (macOS, arm64, Apple M4 Pro). Запуск: `../run-all.sh 01-generics`; помилки з `errors/` видно через `dotnet build <файл>.cs`.

| Файл | Що показує |
|---|---|
| `problem.cs`, `object-stack.cs`, `boxing-cost.cs`, `generic-stack.cs` | дублювання, `object`, ціна boxing, `Stack<T>` |
| `forms.cs`, `type-info.cs`, `static.cs` | усі форми, відкриті й закриті типи, статичні члени |
| `methods.cs`, `inference.cs`, `overloads.cs` | узагальнені методи, виведення типу, перевантаження |
| `default.cs`, `maybe-default.cs` | `default(T)` і `T?` |
| `equality.cs`, `class-equality.cs` | порівняння значень типу `T` |
| `max.cs`, `base-class.cs`, `constructor.cs`, `enums.cs`, `order.cs`, `type-parameter.cs` | обмеження |
| `struct-constraint.cs`, `allocations.cs` | обмеження проти параметра-інтерфейсу (`allocations.cs` — з `-c Release`) |
| `interfaces.cs`, `two-arguments.cs`, `inheritance.cs` | узагальнені інтерфейси й наслідування |
| `covariance.cs`, `contravariance.cs`, `array-covariance.cs` | варіантність |
| `jit.cs` | копії машинного коду: `dotnet build jit.cs -c Release -o out`, далі `DOTNET_JitDisasmSummary=1 dotnet out/jit.dll` |
| `ref-struct.cs` | `allows ref struct` |
| `virtual-generic.cs` | узагальнений віртуальний метод, `-c Release` на SDK 10 і 11 |
| `net11/` | узагальнений `union` (потрібен .NET 11 SDK) |
| `errors/` | помилки й попередження компілятора |
| `tasks/` | розв'язки міні-завдань |
| `practice/` | практичні завдання |
