# 05. Властивості

Приклади до лекції `content/01.csharp/02.oop/05.properties-fields.md`. Виводи отримано на .NET SDK 10.0.404 (macOS, arm64, Apple M4 Pro); IL `il-property.cs` перевірено також на SDK 11.0.100. Запуск усіх прикладів: `../run-all.sh 05-properties`.

| Файл | Що показує |
|---|---|
| `getter-setter-methods.cs` | доступ до private-поля через пару методів |
| `property-basic.cs` | властивість з `get`, `set`, `value` |
| `property-trace.cs` | коли виконуються accessor-и (`=`, читання, `+=`, `++`) |
| `property-validation.cs` | перевірка в `set`, присвоєння з конструктора |
| `auto-property.cs` | автовластивості й початкові значення |
| `private-set.cs` | `private set` |
| `get-only.cs` | властивість лише з `get` |
| `computed-property.cs` | обчислювані властивості |
| `arrow-vs-initializer.cs` | різниця між `= вираз` і `=> вираз` |
| `field-keyword.cs` | `field` у `set` (C# 14) |
| `field-initializer.cs` | початкове значення минає `set` |
| `field-lazy.cs` | відкладена ініціалізація через `field ??=` |
| `init-property.cs` | `init` і `required` |
| `static-property.cs` | static-властивість |
| `collection-property.cs` | властивості та вміст списку |
| `il-property.cs` | IL: `get_`/`set_`, backing field, `IsExternalInit` |
| `errors/` | CS0272, CS0273, CS0274, CS0200, CS9258 (попередження), CS8852, CS9035, CS0206 |
| `tasks/` | розв'язки міні-завдань «Спробуйте» (`init-predict.cs` навмисно не компілюється) |
| `practice/` | розв'язки практичних завдань |
