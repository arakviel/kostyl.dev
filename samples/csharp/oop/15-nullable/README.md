# 15. Nullable

Приклади до лекції `content/01.csharp/02.oop/15.nullable.md`. Виводи отримано на .NET SDK 10.0.404 (macOS, arm64, Apple M4 Pro). Запуск усіх прикладів: `../run-all.sh 15-nullable`; попередження з `errors/` видно через `dotnet build <файл>.cs`.

| Файл | Що показує |
|---|---|
| `problem.cs`, `nullable.cs` | sentinel value і `int?` |
| `forms.cs`, `read.cs` | усі способи оголосити й прочитати `int?` |
| `operators.cs`, `sum.cs`, `bool-logic.cs` | lifted operators і три стани `bool?` |
| `structs.cs`, `modify.cs`, `boxing.cs` | структури, переліки, boxing |
| `types.cs` | `int?` і `string?` |
| `classes.cs`, `fixes.cs`, `find.cs` | необов'язкові дані в класах |
| `flow.cs`, `holes.cs`, `guard.cs`, `chain.cs` | аналіз null-стану, його межі, перевірка аргументів, `?.` |
| `layout.cs`, `attributes.cs` | розмір і атрибути аналізу |
| `errors/` | помилки й попередження компілятора, `InvalidOperationException`, `NullReferenceException` |
| `tasks/` | розв'язки міні-завдань «Спробуйте» |
| `practice/` | практичні завдання; `library-broken.cs` — умова третього |
