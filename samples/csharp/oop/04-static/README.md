# 04. Статичні члени, const і readonly

Приклади до лекції `content/01.csharp/02.oop/04.static-members.md`. Виводи отримано на .NET SDK 10.0.404 (macOS, arm64, Apple M4 Pro); IL `il-static.cs` перевірено також на SDK 11.0.100. Запуск усіх прикладів: `../run-all.sh 04-static`.

| Файл | Що показує |
|---|---|
| `static-fields.cs` | static-поле як спільний лічильник і поля екземпляра |
| `static-access.cs` | звернення до static-члена через ім'я типу |
| `static-class.cs` | статичний клас `Temperature` |
| `static-constructor.cs` | статичний конструктор, один раз на тип |
| `type-init-order.cs` | порядок: нулі, початкові значення, статичний конструктор |
| `static-ctor-exception.cs` | `TypeInitializationException` |
| `const-fields.cs` | `const`-поля й локальна константа |
| `readonly-fields.cs` | `readonly`-поля, запис у конструкторі |
| `readonly-reference.cs` | `readonly` не захищає вміст об'єкта |
| `static-readonly.cs` | `static readonly` для значень, які не можуть бути `const` |
| `il-static.cs` | IL: `literal`, `initonly`, `.cctor`, `beforefieldinit` |
| `errors/` | CS0176, CS0120, CS0723, CS0712, CS0708, CS0515, CS0133, CS0504, CS0191 |
| `tasks/` | розв'язки міні-завдань «Спробуйте» |
| `practice/` | розв'язки практичних завдань |
