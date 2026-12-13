# Span, Memory, stackalloc та ArrayPool

Приклади до лекції `content/01.csharp/05.standard-library/05.high-performance-types.md`. Запуск усіх: `../run-all.sh 05-high-performance-types`.

| Файл | Що показує |
|---|---|
| `copies.cs` | скільки коштує копія |
| `span.cs`, `span-methods.cs` | `Span` та `ReadOnlySpan` |
| `csv.cs`, `format.cs` | розбір і форматування тексту |
| `stack-buffer.cs` | `stackalloc` |
| `memory.cs` | `Memory` |
| `pool.cs`, `pool-bug.cs`, `pool-cost.cs` | `ArrayPool` (`pool-cost.cs` запускати з `-c Release`) |
| `tokens.cs`, `bytes.cs`, `inside.cs` | поглиблено |
| `errors/` | помилки компілятора |
| `tasks/`, `practice/` | розв'язки завдань |
