# 09. Перевантаження операторів

Приклади до лекції `content/01.csharp/02.oop/09.operator-overloading.md`. Виводи отримано на .NET SDK 10.0.404 (macOS, arm64, Apple M4 Pro); IL `il-operators.cs` перевірено також на SDK 11.0.100. Запуск усіх прикладів: `../run-all.sh 09-operators`.

| Файл | Що показує |
|---|---|
| `methods-vs-operators.cs` | додавання методом замість оператора |
| `binary-operator.cs`, `operand-types.cs` | бінарні оператори й порядок операндів |
| `unary.cs` | унарні `-` та `+` |
| `increment.cs`, `increment-mutating.cs` | `++`/`--` і помилка зі зміною операнда |
| `compound-static.cs`, `compound-instance.cs` | `+=` через `+` та власний `+=` (C# 14) |
| `equality.cs`, `contains.cs`, `comparison.cs` | `==`/`!=`, `Equals`, порівняння |
| `true-false.cs` | `true`, `false`, `&&`, `\|\|` |
| `conversions.cs`, `conversion-pitfall.cs` | `implicit`, `explicit` і прихований вибір оператора |
| `checked-operators.cs` | `operator checked` |
| `il-operators.cs` | IL: `op_Addition` та інші |
| `errors/` | CS0558, CS0563, CS0019, CS1020, CS0106, CS9308, CS9310, CS0200, CS0191, CS0023, CS0216, CS0266, CS0555–CS0557 |
| `tasks/` | розв'язки міні-завдань «Спробуйте» |
| `practice/` | розв'язки практичних завдань |

Програми з власним `==` (`equality.cs`, `contains.cs`, `practice/fraction.cs`, `practice/money-currency.cs`) збираються з попередженнями CS0660 і CS0661: `Equals` і `GetHashCode` перевизначають пізніше в курсі.
