# 13. Top-level statements і аргументи командного рядка

Приклади до лекції `content/01.csharp/01.fundamentals/13.top-level-and-command-line.md`.

Аргументи передаються після `--`: `dotnet run args.cs -- a b`. Програми з `errors/` запускайте через
`dotnet build файл.cs`; `errors/two-files/` — два файли для проєкту (`dotnet new console`, потім замінити файли).
`exit-codes.cs` і `stdin-filter.cs` повертають коди виходу: перевіряйте їх через `echo $?`.

| Файл | Що показує |
|---|---|
| `top-level-rules.cs` | порядок: using, оператори, функції, типи; локальна функція бачить локальну змінну |
| `async-main.cs` | `await` і `return` у top-level коді |
| `signatures/` | `void.cs`, `int.cs`, `task.cs`, `taskint.cs` — сигнатури `<Main>$` в IL (`dotnet build -c Release -o out`, `ilspycmd -il`) |
| `args.cs` | усі аргументи з індексами: лапки, порожній аргумент, `*`, `--` |
| `command-line.cs` | `Environment.GetCommandLineArgs()` проти `args` |
| `exit-codes.cs` | `return`, `Environment.Exit`, необроблений виняток, код 300 → 44 |
| `greet.cs` | розбір прапорців `--name`, `--count`, `-v`, `--help`, коди виходу |
| `environment.cs` | поглиблений розділ: змінні оточення |
| `stdin-filter.cs` | поглиблений розділ: stdin через pipe, `IsInputRedirected` |
| `errors/` | CS8803 (`statements-after-type.cs`), CS8801 (`type-sees-local.cs`), CS8802 (`two-files/`) |
| `tasks/` | розв'язки міні-завдань «Спробуйте» (`port.cs` — змінна PORT у поглибленому розділі) |
| `practice/` | розв'язки практичних завдань (`greet-shout.cs`, `greet-env.cs`, `calc.cs`, `wc.cs`) |
