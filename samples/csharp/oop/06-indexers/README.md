# 06. Індексатори

Приклади до лекції `content/01.csharp/02.oop/06.indexers.md`. Виводи отримано на .NET SDK 10.0.404 (macOS, arm64, Apple M4 Pro); IL `il-indexer.cs` перевірено також на SDK 11.0.100. Запуск усіх прикладів: `../run-all.sh 06-indexers`.

| Файл | Що показує |
|---|---|
| `methods-access.cs` | доступ до елементів через пару методів |
| `indexer-basic.cs` | `this[int]` з `get` і `set` |
| `indexer-trace.cs` | коли виконуються accessor-и |
| `indexer-validation.cs` | перевірка номера й значення |
| `readonly-indexer.cs` | індексатор лише з `get` |
| `string-key.cs` | індекс-рядок поверх `Dictionary` |
| `indexer-initializer.cs` | ініціалізатор з індексами |
| `overload.cs` | два індексатори в класі |
| `two-parameters.cs` | кілька параметрів |
| `private-set.cs` | `private set` |
| `index-from-end.cs` | `^` через `Count` |
| `range-slice.cs` | `..` через `Slice` |
| `index-range-explicit.cs` | параметри `Index` і `Range` |
| `il-indexer.cs` | IL: `get_Item`, `set_Item`, `^` |
| `errors/` | CS0200, CS0111, CS0272, CS0106, CS0206, CS1503, CS0102 |
| `tasks/` | розв'язки міні-завдань «Спробуйте» |
| `practice/` | розв'язки практичних завдань |
