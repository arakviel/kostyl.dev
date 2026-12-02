# Міні-завдання лекції 16

| Завдання | Де |
|---|---|
| Розпакувати пакет | команди в розв'язку лекції, окремого файла немає |
| Додати пакет командою | `dotnet new console -o logger-app`, `dotnet package add Serilog.Sinks.Console --version 6.0.0` |
| Знайти пакет у кеші | `dotnet nuget locals global-packages --list`, `ls ~/.nuget/packages/serilog` |
| Передбачити версію | `task4-range/` (діапазон `[12.0,13.0)`; для `12.*` змінити запис у `.csproj`) |
| Знайти і виправити вразливість | `../vuln-app/` |
| Маніфест інструментів | `dotnet new tool-manifest`, `dotnet tool install dotnet-ef --version 10.0.10` |
