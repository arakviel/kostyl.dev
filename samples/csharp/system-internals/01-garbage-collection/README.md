# Збирання сміття

Приклади до лекції `content/01.csharp/06.system-internals-concurrency/01.memory-management.md`. Запуск усіх: `../run-all.sh 01-garbage-collection`.

| Файл | Що показує |
|---|---|
| `reachability.cs`, `lifetime.cs` | досяжність і корені (`lifetime.cs` порівняти з `-c Release`) |
| `generations.cs`, `young.cs` | покоління |
| `loh.cs` | купа великих об'єктів |
| `gc-api.cs`, `modes.cs`, `limit.cs` | клас `GC`, режими, ліміт купи |
| `leak.cs`, `leak-fixed.cs`, `service.cs` | витоки пам'яті (`service.cs` чекає на Enter) |
| `card-table.cs`, `layout.cs` | поглиблено (`card-table.cs` запускати з `-c Release`) |
| `tasks/`, `practice/` | розв'язки завдань |
