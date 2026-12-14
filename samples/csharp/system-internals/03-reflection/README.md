# Рефлексія

Приклади до лекції `content/01.csharp/06.system-internals-concurrency/03.reflection-fundamentals.md`. Запуск усіх: `../run-all.sh 03-reflection`.

| Файл | Що показує |
|---|---|
| `types.cs`, `kinds.cs`, `hierarchy.cs` | клас `Type` |
| `members.cs`, `flags.cs` | члени типу та `BindingFlags` |
| `values.cs`, `invoke.cs`, `activator.cs`, `generics.cs` | читання, виклик, створення |
| `dump.cs`, `plugins.cs` | практичні застосування |
| `speed.cs` | ціна рефлексії (запускати з `-c Release`) |
| `accessor.cs` | поглиблено: `UnsafeAccessor` |
| `errors/` | попередження trimming |
| `tasks/`, `practice/` | розв'язки завдань |

Рядок `#:property PublishAot=false` вимикає попередження trimming: file-based програми за замовчуванням готуються до Native AOT.
