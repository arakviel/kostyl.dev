# 16. Записи (record)

Приклади до лекції `content/01.csharp/02.oop/16.records.md`. Виводи отримано на .NET SDK 10.0.404 (macOS, arm64, Apple M4 Pro). Запуск усіх прикладів: `../run-all.sh 16-records`; помилки з `errors/` видно через `dotnet build <файл>.cs`.

| Файл | Що показує |
|---|---|
| `problem.cs`, `manual.cs`, `record.cs` | клас, клас із власною рівністю, той самий тип як `record` |
| `forms.cs`, `members.cs` | усі форми оголошення |
| `equality.cs`, `collections.cs`, `mutable-key.cs` | рівність за значенням і її межі |
| `with.cs`, `with-others.cs` | вираз `with` |
| `shallow-copy.cs`, `deep-copy.cs`, `stale.cs`, `validation.cs` | пастки `with` |
| `tostring.cs`, `deconstruct.cs` | `PrintMembers`, `ToString`, деконструкція |
| `inheritance.cs`, `variants.cs` | наслідування записів |
| `struct.cs` | `record struct` і `readonly record struct` |
| `clone.cs` | `with` в IL |
| `net11/` | `closed record` і `union` (потрібен .NET 11 SDK) |
| `errors/` | помилки й попередження компілятора |
| `tasks/` | розв'язки міні-завдань «Спробуйте» (`book.cs` — трасування) |
| `practice/` | практичні завдання |

Приклади з `net11/` запускають SDK 11 з цієї папки: `cd net11 && dotnet run closed-record.cs`.
