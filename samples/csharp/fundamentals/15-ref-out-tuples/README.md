# 15. ref, out, in, кортежі, params

Приклади до лекції `content/01.csharp/01.fundamentals/15.ref-out-tuples-params.md`.

Запуск усіх прикладів: `../run-all.sh 15-ref-out-tuples < /dev/null`. Замір `params-span.cs` і
`practice/params-measure.cs` запускайте в Release: `dotnet run -c Release файл.cs`.
Програми з `errors/` запускайте через `dotnet build файл.cs`.

| Файл | Що показує |
|---|---|
| `ref-forms.cs` | `ref` для чисел, елемента масиву і самого масиву |
| `out-forms.cs` | `TryParse`, `out var`, `out _`, власний Try-метод, кілька `out` |
| `tuples-forms.cs` | усі форми кортежів: іменовані, виведені, вкладені, деконструкція, `foreach` |
| `tuple-return.cs` | кортеж як результат, обмін `(x, y) = (y, x)`, числа Фібоначчі |
| `tuple-runtime.cs` | `ValueTuple`, поля `Item1` і `Item2`, копія кортежу |
| `params-forms.cs` | `params` з різною кількістю аргументів, готовий масив, `object[]` |
| `params-overload.cs` | перевага звичайного перевантаження над `params` |
| `in-ref.cs` | поглиблений розділ: параметр `in` |
| `ref-local.cs` | поглиблений розділ: ref-локальна змінна і ref-повернення |
| `params-span.cs` | поглиблений розділ: виділення пам'яті `params int[]` і `params ReadOnlySpan<int>` |
| `errors/` | CS1620, CS0165, CS1510, CS0177, CS0269, CS8132, CS0231, CS8331 |
| `tasks/` | розв'язки міні-завдань «Спробуйте» |
| `practice/` | `analyze.cs`, `mystery.cs`, `percent.cs`, `params-measure.cs` |
