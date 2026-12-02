# 18. Колекції: List, Dictionary, HashSet

Приклади до лекції `content/01.csharp/01.fundamentals/18.collections-basics.md`. Виводи отримано на .NET SDK 10.0.404 (macOS, arm64, Apple M4 Pro). Заміри `lookup-cost.cs` запускайте в Release: `dotnet run -c Release lookup-cost.cs`.

| Файл | Що показує |
|---|---|
| `list-basics.cs` | `Add`, `AddRange`, `Insert`, `Remove`, `RemoveAt`, `Sort`, `Reverse`, `GetRange`, `Clear` |
| `list-capacity.cs` | зростання `Capacity`: 0, 4, 8, 16, 32, 64; `TrimExcess` |
| `list-modify-foreach.cs` | `InvalidOperationException` при зміні списку в `foreach`; `RemoveAll` і `for` назад |
| `dictionary-basics.cs` | індексатор, `Add`, `TryAdd`, `TryGetValue`, `GetValueOrDefault`, `Remove`, обхід |
| `dictionary-errors.cs` | `KeyNotFoundException`, `ArgumentException`, `ArgumentNullException`, зміна під час `foreach` |
| `word-count.cs` | словник як лічильник слів |
| `hashset-basics.cs` | `Add` повертає `bool`, унікальність |
| `set-operations.cs` | `UnionWith`, `IntersectWith`, `ExceptWith`, `SymmetricExceptWith`, `IsSubsetOf` |
| `comparers.cs` | `StringComparer.OrdinalIgnoreCase`, кортеж як ключ, масив як ключ |
| `creating.cs` | чотири способи створити колекцію: `Add`, ініціалізатор, скорочений `new`, вираз колекції |
| `collection-expressions.cs` | вирази колекцій і spread |
| `hash-order.cs` | порядок у `Dictionary` і `HashSet` після `Remove` |
| `lookup-cost.cs` | замір пошуку: `List` проти `HashSet` і `Dictionary` |
| `errors/` | CS1503 (тип елемента), CS0029 (тип значення), виняток індексатора `List` |
| `tasks/` | розв'язки міні-завдань «Спробуйте» |
| `practice/` | розв'язки практичних завдань |
