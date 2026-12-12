# План: переписування модулів `02.oop`, `03.advanced-core`, `05.standard-library`, `06.system-internals-concurrency`

Статус: **чернетка на погодження**. Дата: 2026-12-02. Продовжує [csharp-fundamentals-plan.md](csharp-fundamentals-plan.md).

## Рішення (з обговорення)

| Питання | Рішення |
|---|---|
| Обсяг | Детальний план для 02, 03, 05, 06. Решта папок (04, 07–13) — не чіпаємо зараз. |
| Платформа | Основа — .NET 10 LTS / C# 14. Новини .NET 11 / C# 15 — у кожній лекції блок «Нове в .NET 11» усередині `:::::deep-dive`, лише якщо є що сказати. Перевірка на SDK 11.0.100 (є локально), основний код — на SDK 10.0.404. |
| C# 14 | `field`, extension members, null-conditional assignment, partial constructors/events, user-defined compound assignment, first-class Span — у **ядрі** тих лекцій, де вони природно живуть (не deep-dive). |
| Старі файли | `git rm` після заміни. Пишемо з нуля, старе — лише для звірки тем. |
| Джерела тем | `Програма-курсу-Платформа-Microsoft.md` — це мінімум, а не межа. |
| Прийоми | Структура як у fundamentals: плавний вступ → усі форми → відмінності від C++ окремим блоком → «Спробуйте» → самоперевірка → шпаргалка → практичні → `:::::deep-dive`. |
| Приклади | Окремі невеликі домени на лекцію (не наскрізний). |
| Візуалізація | Більше PlantUML (діаграми класів, наслідування, послідовності, vtable), менше matplotlib (пам'ять, layout об'єктів). |
| Мультимедіа | Анімації (matplotlib) і VIDEO-слоти — там, де є що показати в русі; тести Wayground — окремим етапом. |
| Домашні | Каденцію визначимо по ситуації. |
| Перелінковка | Правило 2.10 скіла: кожна згадка іншої лекції — гіперпосилання. |

## Зміни у fundamentals

- **16. NuGet і пакети** — `16.nuget-packages.md` (стара `02.oop/01.package-management.md`, нове: `#:package`, central package management, lock-файли, `dotnet package`, audit).
- **17. Винятки: основи** — `17.exceptions-basics.md`. Ієрархія `System.Exception`, `try/catch/finally`, `throw`, вкладені `try`, повторне генерування, перехоплення всіх. `checked/unchecked` вже в лекції 06 (посилання).
- **18. Колекції: List, Dictionary, HashSet** — `18.collections-basics.md`. Мінімум для класів: `List<T>`, `Dictionary<K,V>`, `HashSet<T>`, обхід, пошук, порядок, складність. Generics використовуються лише як «користувач» (теорія — у 03).

Після цього слаги `/csharp/advanced-core/exception-handling` і `/csharp/standard-library/collections` мають залишитись робочими (або всі посилання переписуються).

## 02. ООП (16 лекцій)

Класи спершу, `struct`/`enum`/`record` — після унаслідування й поліморфізму.

| № | Лекція | Зміст | Нове в C# 14 / .NET 11 |
|---|---|---|---|
| 01 | Класи й об'єкти | Оголошення, поля, `new`, `null`, посилальна семантика (посилання на [лекцію 05](/csharp/fundamentals/value-and-reference-types)), класи як тип; UML | |
| 02 | Методи класу й модифікатори доступу | Екземплярні/статичні, `this`, перевантаження, expression-bodied, `public/private/protected/internal/file`, інкапсуляція | |
| 03 | Конструктори й ініціалізація | Параметризовані, перевантажені, `this(...)`, primary constructors, `required`, object initializers, `static` ctor, порядок ініціалізації | partial constructors |
| 04 | Статичні члени, `const`, `readonly` | `static`-клас, `const` vs `readonly`, `static readonly`, `using static` | |
| 05 | Властивості | `get/set/init`, auto-properties, `field`, expression-bodied, валідація | `field` keyword |
| 06 | Індексатори | Одно- і багатовимірні, перевантаження, `Index`/`Range` в індексаторах | |
| 07 | Деконструктори, partial-типи | `Deconstruct`, `partial class/method`, generated code | partial events/ctors |
| 08 | Простори імен | Декларації, file-scoped, `using` (alias, static, global), вкладені, `file`-типи, організація проєкту | |
| 09 | Перевантаження операторів | Унарні/бінарні/відношення/`true`/`false`/перетворення, `implicit/explicit` | compound assignment |
| 10 | Унаслідування | `: Base`, `base`, конструктори, приховування (`new`), `protected`, `sealed`, перетворення вгору/вниз | |
| 11 | Віртуальні методи і поліморфізм | `virtual/override`, vtable, `Object` (`ToString/Equals/GetHashCode`) | |
| 12 | Абстрактні класи | `abstract`, шаблонний метод, `is/as`, вибір «клас чи абстракція» | |
| 13 | Інтерфейси (база) | Оголошення, реалізація, посилання, унаслідування, name hiding, explicit, стандартні (`IComparable`, `IEquatable`, `IEnumerable` оглядово) | |
| 14 | Структури й перелічення | `struct`, `readonly struct`, `record struct`, `enum`, `[Flags]`, методи для enum | |
| 15 | Nullable | `Nullable<T>`, операції, `??`, `?.`, nullable reference types | null-conditional assignment |
| 16 | Записи (`record`) | `record class`, `with`, рівність, деконструкція, унаслідування записів | |

Питання: чи об'єднувати 03 і 04, 06 і 07, 14 і 15 (щоб було 13–14).

## 03. Advanced core (≈9 лекцій)

| № | Лекція | Зміст |
|---|---|---|
| 01 | Делегати | `Delegate`, `MulticastDelegate`, `Func/Action/Predicate`, multicast |
| 02 | Події | `event`, `EventHandler<T>`, accessors, патерн publisher/subscriber |
| 03 | Анонімні методи й лямбди | Замикання, `static` lambdas, default params, closure pitfalls |
| 04 | Методи-розширення | `this`-extension, **extension members** (C# 14), LINQ-основа |
| 05 | Generics | Класи, методи, обмеження, variance |
| 06 | Generic-інтерфейси й делегати, static abstract | Узагальнений `IComparable<T>`, generic math (C# 11+), `INumber<T>` |
| 07 | Інтерфейси: поглиблено | default methods, static abstract, explicit implementation, діамант |
| 08 | Винятки: поглиблено | Фільтри, власні винятки, best practices, `ExceptionDispatchInfo` |
| 09 | Pattern matching | Type/property/positional/list/tuple patterns, `switch` складені |

Прибрати: `06.additional-features.md` (перевантаження → ООП 09, partial → ООП 07, extension → 03.04, interceptors → 06.06).

## 05. Standard library (≈5 лекцій)

| № | Лекція | Зміст |
|---|---|---|
| 01 | Колекції: поглиблено | `Stack`, `Queue`, `LinkedList`, `PriorityQueue`, `SortedDictionary`, інтерфейси, `IComparer`, `IEqualityComparer`, імутабельні |
| 02 | Ітератори й `IEnumerable<T>` | `yield`, відкладене виконання, власні колекції |
| 03 | LINQ: основи | Query/method syntax, фільтрація, проєкція, сортування |
| 04 | LINQ: групування, join, агрегація | `GroupBy`, `Join`, множинні операції, відкладене vs негайне |
| 05 | Високопродуктивні типи | `Span<T>`, `Memory<T>`, `stackalloc`, `ArrayPool` |

Питання: де регулярні вирази (немає в жодному модулі; у програмі — модуль 11).

## 06. System internals (6 лекцій)

| № | Лекція | Зміст |
|---|---|---|
| 01 | Збирання сміття | Покоління, LOH, режими GC, `System.GC`, memory layout (deep-dive) |
| 02 | Некеровані ресурси | `IDisposable`, `using`, finalizer, `SafeHandle`, `WeakReference`, `IAsyncDisposable` |
| 03 | Reflection | `Type`, метадані, `Activator`, продуктивність |
| 04 | Attributes і dynamic | Власні атрибути, DLR |
| 05 | Expression trees | Побудова, компіляція |
| 06 | Source generators та interceptors | Інкрементальні генератори |

`06.06–07` (багатопоточність) видаляються як дубль `07.system-programming-windows`.

## Рішення за відкритими питаннями (2026-12-02)

1. ООП лишається 16 лекцій.
2. У 03 generics першими: 01 Generics, 02 Generic-інтерфейси й static abstract, далі делегати, події, лямбди, extension, інтерфейси поглиблено, винятки поглиблено, pattern matching, ітератори переїжджають у 05.
3. Регулярні вирази — у `05.standard-library` (окрема лекція, 6 лекцій у модулі).
4. `static`/`const`/`readonly` — окрема лекція (ООП 04).
5. Старт: fundamentals 16–18, потім ООП 01.
6. Мініпроєкти не плануємо, домашні — по ситуації.

## Обов'язково в кожній лекції

- Міні-завдання «Спробуйте» (акордеон, очікуваний вивід, розв'язок), як у fundamentals.
- Приклади в `samples/csharp/<розділ>/NN-slug/` з реальних запусків, `README.md`, `errors/`, `tasks/`, `practice/`.
- У лекції рядок «Приклади» з посиланням на папку на GitHub (і на `errors/`).
