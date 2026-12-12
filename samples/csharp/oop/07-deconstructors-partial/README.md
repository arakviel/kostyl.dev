# 07. Деконструктори та partial-типи

Приклади до лекції `content/01.csharp/02.oop/07.deconstructors-partial.md`. Виводи отримано на .NET SDK 10.0.404 (macOS, arm64, Apple M4 Pro); IL `il-partial.cs` перевірено також на SDK 11.0.100. Запуск усіх прикладів: `../run-all.sh 07-deconstructors-partial`; приклад з кількома файлами — `dotnet run` у папці `report-app/`.

| Файл | Що показує |
|---|---|
| `manual-unpack.cs` | переписування значень по одному |
| `deconstruct-basic.cs` | метод `Deconstruct` |
| `deconstruct-forms.cs` | усі форми деконструкції |
| `deconstruct-overload.cs` | перевантаження за кількістю параметрів |
| `deconstruct-foreach.cs` | деконструкція у `foreach`, пари словника |
| `tuple-constructor.cs` | присвоєння кортежу в конструкторі |
| `partial-class.cs` | partial-клас в одному файлі |
| `report-app/` | partial-клас у двох файлах (проєкт) |
| `partial-method-empty.cs`, `partial-method.cs` | partial-метод без реалізації та з нею |
| `partial-members.cs` | partial-конструктор, властивість і метод |
| `il-partial.cs` | IL після об'єднання частин |
| `generated-regex.cs` | source generator `[GeneratedRegex]` |
| `errors/` | CS0121, CS1501/CS8129, CS0260, CS0102/CS0111, CS0759, CS8795, CS9275/CS9248 |
| `tasks/` | розв'язки міні-завдань «Спробуйте» |
| `practice/` | розв'язки практичних завдань |
