# 14. Методи

Приклади до лекції `content/01.csharp/01.fundamentals/14.methods.md`.

Запуск усіх прикладів: `../run-all.sh 14-methods < /dev/null`. `stack-overflow.cs` навмисно завершується
аварійно (`Stack overflow`, код 134), `practice/stack-depth.cs` — теж (запускайте з аргументом: `-- 0`, `-- 1`, `-- 2`).
Програми з `errors/` запускайте через `dotnet build файл.cs`.

| Файл | Що показує |
|---|---|
| `methods-forms.cs` | локальна функція, метод-вираз, `void`, `static`-методи класу, функція всередині методу |
| `by-value.cs` | передача за значенням: `int`, масив (елементи і присвоєння), `string` |
| `callstack.cs` | стек викликів через `StackTrace`: `Chain.C` ← `B` ← `A` ← `<Main>$` |
| `overloads.cs` | який `Print` обирає компілятор для `byte`, `short`, `char`, `long`, `uint`, `float`, `decimal`, `null`, масиву |
| `arrow.cs` | методи-вирази: `bool`, `?:`, switch expression, `void` |
| `optional.cs` | поглиблений розділ: необов'язкові та іменовані параметри |
| `recursion.cs` | поглиблений розділ: `Factorial`, `SumDigits`, `Power`, трасування входу і виходу |
| `stack-overflow.cs` | поглиблений розділ: рекурсія без базового випадку, `Stack overflow`, код 134 |
| `static-local.cs` | поглиблений розділ: `static` локальна функція |
| `errors/` | CS0122, CS7036, CS1503, CS0161, CS0127, CS0029, CS0111, CS0128, CS0121, CS1737, CS1736, CS1739, CS8421 |
| `tasks/` | розв'язки міні-завдань «Спробуйте» |
| `practice/` | `average.cs`, `stack-depth.cs`, `refactor-before.cs` і `refactor-after.cs`, `fib.cs` |
