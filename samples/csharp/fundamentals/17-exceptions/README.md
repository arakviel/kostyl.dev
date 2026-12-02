# 17. Винятки: основи

Приклади до лекції `content/01.csharp/01.fundamentals/17.exceptions-basics.md`. Виводи отримано на .NET SDK 10.0.404 (macOS, arm64, Apple M4 Pro). Тексти повідомлень (`ex.Message`) англійською, бо на машині встановлено англійську мову ОС.

Запуск усіх прикладів: `../run-all.sh 17-exceptions < /dev/null`. `unhandled.cs`, `finally-unhandled.cs` і `practice/stack-reading.cs` навмисно завершуються необробленим винятком (код виходу 134 на macOS). Заміри `cost.cs` запускайте в Release: `dotnet run -c Release cost.cs`.

| Файл | Що показує |
|---|---|
| `hierarchy.cs` | ланцюжок базових типів 13 стандартних винятків |
| `try-catch-forms.cs` | один `catch`, кілька `catch`, `catch` без змінної |
| `throw-forms.cs` | `throw new`, throw-вираз `?? throw`, обгортання з `InnerException`, `throw;` |
| `rethrow-stack.cs` | стек після `throw;` і після `throw ex;` (попередження CA2200) |
| `finally-forms.cs` | `finally` після нормального виходу, `return`, винятку |
| `finally-unhandled.cs` | `finally` при винятку, який ніхто не ловить |
| `unwind.cs` | розмотування стека: порядок `finally` і `catch` |
| `common-exceptions.cs` | 12 типових причин винятків з типом і повідомленням |
| `guard-clauses.cs` | `ArgumentException.ThrowIfNullOrEmpty`, `ArgumentOutOfRangeException.ThrowIf...` |
| `unhandled.cs` | необроблений виняток: текст у stderr і код виходу |
| `stack-trace.cs` | `ex.ToString()` для вкладеного винятку |
| `cost.cs` | замір поглибленого розділу: `Parse` + `catch` проти `TryParse` |
| `errors/` | CS0160 (порядок `catch`), CS0156 (`throw;` поза `catch`), CS0157 (`return` у `finally`), CS0029 (`throw` рядка), CS0168 (невикористана змінна винятку) |
| `tasks/` | розв'язки міні-завдань «Спробуйте» |
| `practice/` | розв'язки практичних завдань |
