# 08. Namespaces і using

Приклади до лекції `content/01.csharp/02.oop/08.namespaces.md`. Виводи отримано на .NET SDK 10.0.404 (macOS, arm64, Apple M4 Pro); IL `il-namespaces.cs` перевірено також на SDK 11.0.100. Запуск прикладів з одного файлу: `../run-all.sh 08-namespaces`; проєкти `shop-app/`, `file-types-app/` та `errors/file-type-app/` запускають командою `dotnet run` у їхній папці.

| Файл | Що показує |
|---|---|
| `full-names.cs` | повні імена типів без `using` |
| `two-products.cs` | однакові імена в різних namespace |
| `nested.cs` | вкладені namespace |
| `using-directive.cs`, `using-static.cs`, `using-alias.cs` | три види `using` |
| `ambiguous-fixed.cs`, `global-qualifier.cs` | конфлікти імен, `global::` |
| `shop-app/` | проєкт з папками та `global using` |
| `file-types-app/` | `file`-типи в двох файлах |
| `il-namespaces.cs` | IL: повні імена, перетворене ім'я `file`-класу |
| `errors/` | CS8956, CS8954, CS0246, CS0104, CS0103 (`file-type-app/`) |
| `tasks/` | розв'язки міні-завдань «Спробуйте» |
| `practice/` | розв'язки практичних завдань |
