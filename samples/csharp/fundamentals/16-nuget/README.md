# 16. NuGet: пакети і залежності

Приклади до лекції `content/01.csharp/01.fundamentals/16.nuget-packages.md`. Усі виводи отримано на .NET SDK 10.0.404 (macOS, arm64), пакети — з nuget.org станом на 2026-12-02. Потрібен доступ до мережі.

Запуск file-based прикладів: `../run-all.sh 16-nuget`. Проєкти запускають окремо командою `dotnet run` у їхній папці.

| Файл або папка | Що показує |
|---|---|
| `humanizer-file.cs` | file-based програма з двома директивами `#:package` (Humanizer.Core і Humanizer.Core.uk) |
| `uk-app/` | проєкт з одним `PackageReference`; `dotnet package list --include-transitive`, `dotnet nuget why` |
| `vuln-app/` | пакет Newtonsoft.Json 12.0.3: попередження NU1903, `dotnet package list --vulnerable`, `dotnet package update --vulnerable` |
| `errors/downgrade-app/` | конфлікт версій NU1605 (Serilog 3.1.1 проти вимоги пакета Serilog.Sinks.Console >= 4.0.0) |
| `central/` | Central Package Management (`Directory.Packages.props`), `packages.lock.json`, помилка NU1004 у locked mode; `script-central.cs` — file-based програма без версії в директиві |
| `local-feed/` | власний пакет `Academy.Strings`: `dotnet pack`, локальний feed `feed/`, споживач `consumer/` з `nuget.config` |
| `tasks/` | розв'язки міні-завдань «Спробуйте» |
| `practice/` | розв'язки практичних завдань (`uk-report.cs`, `audit-app/`) |

Папки `bin/` і `obj/` не зберігаються. Пакет `local-feed/feed/Academy.Strings.1.0.0.nupkg` відтворюється командою `dotnet pack -c Release -o ../feed` у `local-feed/Academy.Strings/`. Якщо змінити код бібліотеки без зміни версії, споживач візьме стару копію з кеша `~/.nuget/packages`.

## Команди з лекції

```bash
dotnet new console -o app && cd app
dotnet package add Humanizer.Core.uk --version 3.0.10
dotnet package list --include-transitive
dotnet nuget why . Humanizer.Core
dotnet package list --outdated
dotnet package list --vulnerable
dotnet package update --vulnerable
dotnet nuget list source
dotnet nuget locals global-packages --list
dotnet new tool-manifest
dotnet tool install dotnet-ef --version 10.0.10
dotnet tool restore
```
