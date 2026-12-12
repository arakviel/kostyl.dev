# Generic-інтерфейси і static abstract

Приклади до лекції `content/01.csharp/03.advanced-core/02.generic-interfaces.md`. Запуск усіх: `../run-all.sh 02-generic-interfaces`.

| Файл | Що показує |
|---|---|
| `non-generic.cs`, `boxing.cs` | `IComparable` проти `IComparable<T>`, ціна пакування (`boxing.cs` — з `-c Release`) |
| `comparer.cs`, `equality-comparer.cs` | порядок і рівність окремим об'єктом |
| `copy.cs` | інтерфейс з `TSelf` |
| `static-abstract.cs`, `forms.cs` | статичні члени інтерфейсів |
| `operators.cs` | оператори в контракті |
| `generic-math.cs`, `members.cs`, `conversions.cs`, `average.cs`, `overflow.cs` | generic math |
| `parsable.cs`, `own-parsable.cs` | `IParsable<T>` |
| `perf.cs` | швидкість, лише з `-c Release` |
| `net11/` | нове в .NET 11 (потрібен .NET 11 SDK) |
| `errors/` | помилки компілятора |
| `tasks/`, `practice/` | розв'язки завдань |
