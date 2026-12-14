# Source generators та interceptors

Приклади до лекції `content/01.csharp/06.system-internals-concurrency/06.source-generators.md`. Тут потрібні проєкти, а не окремі файли: генератор — це бібліотека, яку підключають до компілятора.

| Папка | Що показує | Запуск |
|---|---|---|
| `auto-to-string/` | генератор `ToString` з діагностикою | `dotnet run --project auto-to-string/App` |
| `speed/` | рефлексія проти згенерованого коду | `dotnet run -c Release --project speed/App` |
| `errors/not-partial/` | помилка GEN001 | `dotnet build errors/not-partial` |
| `errors/on-struct/`, `tasks/computed/` | міні-завдання | `dotnet build errors/on-struct`, `dotnet run --project tasks/computed` |
| `interceptor/` | поглиблено: перехоплення викликів | `dotnet run --project interceptor/App` |
| `practice/codes.cs` | рівень 1 | `dotnet run practice/codes.cs` |
| `practice/hidden/`, `practice/enum-text/`, `practice/countable/` | рівні 2–4, генератори в `practice/Generator/` | `dotnet run --project practice/hidden` |

Згенерований код проєкту `auto-to-string/App` після збирання лежить у `obj/Debug/net10.0/generated/`.
