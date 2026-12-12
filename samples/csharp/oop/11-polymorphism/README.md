# 11. Віртуальні методи й поліморфізм

Приклади до лекції `content/01.csharp/02.oop/11.polymorphism.md`. Виводи отримано на .NET SDK 10.0.404 (macOS, arm64, Apple M4 Pro); IL `il-virtual.cs` перевірено також на SDK 11.0.100. Запуск усіх прикладів: `../run-all.sh 11-polymorphism`.

| Файл | Що показує |
|---|---|
| `problem.cs` | приховані методи вибираються за типом змінної |
| `virtual-override.cs`, `inside-base.cs`, `levels.cs` | `virtual`, `override`, вибір за типом об'єкта |
| `override-vs-new.cs` | різниця між `override` і `new` |
| `base-method.cs` | `base.Method()` |
| `properties.cs`, `covariant.cs` | віртуальні властивості, точніший тип повернення |
| `constructor-call.cs` | віртуальний виклик у конструкторі |
| `type-checks.cs`, `polymorphism.cs` | поліморфізм замість перевірок типу |
| `to-string.cs`, `equals.cs` | `ToString` і `Equals` |
| `equals-inheritance.cs`, `equals-type-check.cs` | симетричність `Equals` у наслідуванні |
| `hashcode.cs`, `mutable-key.cs` | `GetHashCode` і ключі колекцій |
| `operators-and-equals.cs` | `Equals` разом з `==` і `!=` |
| `il-virtual.cs` | IL: `newslot`, `callvirt`, `call` |
| `errors/` | CS0506, CS0115, CS0507, CS0621, CS0239, CS0114, CS0659 |
| `tasks/` | розв'язки міні-завдань «Спробуйте» |
| `practice/` | розв'язки практичних завдань |
