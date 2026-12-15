// Сцени повторюють приклади лекції «Ітератори та IEnumerable».
// Виклики t.Step усередині ітераторів — тільки для запису; показаний код їх не містить.
namespace YieldViz;

public static class Catalog
{
    private const string TraceCode = """
        IEnumerable<int> numbers = Generate();

        Console.WriteLine("послідовність отримано");

        foreach (int number in numbers)
        {
            Console.WriteLine($"  отримано {number}");
        }

        static IEnumerable<int> Generate()
        {
            Console.WriteLine("до першого");
            yield return 1;
            Console.WriteLine("між першим і другим");
            yield return 2;
            Console.WriteLine("після другого");
        }
        """;

    private const string CountdownCode = """
        foreach (int number in Countdown(3))
        {
            Console.Write($"{number} ");
        }

        Console.WriteLine();

        static IEnumerable<int> Countdown(int start)
        {
            for (int i = start; i > 0; i--)
            {
                yield return i;
            }
        }
        """;

    private const string BreakCode = """
        string[] input = ["12", "7", "стоп", "99"];

        foreach (int value in ReadUntilStop(input))
        {
            Console.WriteLine(value);
        }

        static IEnumerable<int> ReadUntilStop(string[] lines)
        {
            foreach (string line in lines)
            {
                if (line == "стоп")
                {
                    yield break;
                }

                yield return int.Parse(line);
            }
        }
        """;

    private const string FinallyCode = """
        foreach (int number in Read())
        {
            Console.WriteLine(number);

            if (number == 2)
            {
                break;
            }
        }

        Console.WriteLine("після циклу");

        static IEnumerable<int> Read()
        {
            Console.WriteLine("відкрили джерело");

            try
            {
                yield return 1;
                yield return 2;
                yield return 3;
            }
            finally
            {
                Console.WriteLine("закрили джерело");
            }
        }
        """;

    private const string DeferredCode = """
        List<int> source = [1, 2, 3];

        IEnumerable<int> doubled = Double(source);
        Console.WriteLine("метод викликано, перебору ще не було");

        source.Add(4);

        Console.WriteLine($"перший:  {string.Join(" ", doubled)}");

        source.Add(5);

        Console.WriteLine($"другий:  {string.Join(" ", doubled)}");

        static IEnumerable<int> Double(List<int> items)
        {
            Console.WriteLine("  тіло методу почало виконуватись");

            foreach (int item in items)
            {
                yield return item * 2;
            }
        }
        """;

    // ---- trace.cs --------------------------------------------------------------

    public static Scene Trace()
    {
        var t = new Tracer("trace", "Шматками", TraceCode);
        IEnumerable<int> numbers = Generate(t);
        t.Watch(numbers, "об'єкт ітератора");
        t.Step("caller", "Generate();", "Виклик повернув об'єкт, але в тілі методу не виконано жодного рядка. Стан -2: перебір ще не починався.");

        t.Print("послідовність отримано");
        t.Step("caller", "послідовність отримано", "Тому цей рядок друкується раніше за «до першого».");

        using IEnumerator<int> e = numbers.GetEnumerator();
        t.Watch(e, "об'єкт ітератора");
        t.Step("caller", "foreach (int number in numbers)", "foreach викликав GetEnumerator. Перший енумератор — той самий об'єкт, тепер у стані 0.", "GetEnumerator()");

        int number = 0;

        while (true)
        {
            t.Step("caller", "foreach (int number in numbers)", "foreach просить наступний елемент.", "MoveNext()");

            if (!t.MoveNext(e))
            {
                break;
            }

            number = e.Current;
            t.Variable("number", () => number);
            t.Step("caller", "foreach (int number in numbers)", $"MoveNext повернув true: Current = {number}. Метод стоїть на паузі на своєму yield return.", "true", fly: true);

            t.Print($"  отримано {number}");
            t.Step("caller", "отримано {number}", "Тіло циклу виконується, поки ітератор чекає.");
        }

        t.Step("caller", "foreach (int number in numbers)", "MoveNext повернув false: метод дійшов кінця, цикл завершується.", "false");

        return t.Check("послідовність отримано", "до першого", "  отримано 1", "між першим і другим", "  отримано 2", "після другого");
    }

    private static IEnumerable<int> Generate(Tracer t)
    {
        t.Step("iterator", "static IEnumerable<int> Generate()", "Перший MoveNext запускає метод із самого початку.");
        t.Print("до першого");
        t.Step("iterator", "до першого", "Виконується звичайний код до першого yield return.");

        t.PausedAt("yield return 1");
        t.Step("iterator", "yield return 1", "yield return віддає 1 і зупиняє метод тут.");
        yield return 1;

        t.Step("iterator", "yield return 1", "Наступний MoveNext продовжує з того самого місця, а не спочатку.");
        t.Print("між першим і другим");
        t.Step("iterator", "між першим і другим", "Виконується шматок між двома yield return.");

        t.PausedAt("yield return 2");
        t.Step("iterator", "yield return 2", "Друга зупинка: віддано 2.");
        yield return 2;

        t.Step("iterator", "yield return 2", "Третій MoveNext: лишився хвіст методу.");
        t.Print("після другого");
        t.Step("iterator", "після другого", "Далі кінець методу, тож MoveNext поверне false.");
    }

    // ---- countdown-yield.cs -----------------------------------------------------

    public static Scene Countdown()
    {
        var t = new Tracer("countdown", "Локальні змінні", CountdownCode);
        IEnumerable<int> numbers = Countdown(t, 3);
        using IEnumerator<int> e = numbers.GetEnumerator();
        t.Watch(e, "об'єкт ітератора");
        t.Step("caller", "foreach (int number in Countdown(3))", "Об'єкт створено: параметр start уже в полі. Локальної i ще немає (0).", "GetEnumerator()");

        int number = 0;
        string line = "";

        while (true)
        {
            t.Step("caller", "foreach (int number in Countdown(3))", "Наступний крок перебору.", "MoveNext()");

            if (!t.MoveNext(e))
            {
                break;
            }

            number = e.Current;
            t.Variable("number", () => number);
            t.Step("caller", "foreach (int number in Countdown(3))", $"Отримано {number}. Значення i = {number} зберігається в полі об'єкта, доки метод на паузі.", "true", fly: true);

            line += $"{number} ";
            t.Step("caller", "Console.Write(", "Число виведено.");
        }

        t.Print(line.TrimEnd());
        t.Step("caller", "Console.WriteLine();", "i стала 0, умова циклу не виконується: MoveNext повернув false.", "false");

        return t.Check("3 2 1");
    }

    private static IEnumerable<int> Countdown(Tracer t, int start)
    {
        for (int i = start; i > 0; i--)
        {
            t.PausedAt("yield return i");
            t.Step("iterator", "yield return i", $"i = {i}: віддаємо й чекаємо.");
            yield return i;
            t.Step("iterator", "for (int i = start", "Продовжили після yield return: виконується i-- і перевірка умови.");
        }
    }

    // ---- yield-break.cs ---------------------------------------------------------

    public static Scene Break()
    {
        var t = new Tracer("break", "yield break", BreakCode);
        string[] input = ["12", "7", "стоп", "99"];
        IEnumerable<int> values = ReadUntilStop(t, input);
        using IEnumerator<int> e = values.GetEnumerator();
        t.Variable("input", () => input);
        t.Watch(e, "об'єкт ітератора");
        t.Step("caller", "foreach (int value in ReadUntilStop(input))", "Метод ще не виконувався.", "GetEnumerator()");

        int value = 0;

        while (true)
        {
            t.Step("caller", "foreach (int value in ReadUntilStop(input))", "Потрібен наступний елемент.", "MoveNext()");

            if (!t.MoveNext(e))
            {
                break;
            }

            value = e.Current;
            t.Variable("value", () => value);
            t.Step("caller", "foreach (int value in ReadUntilStop(input))", $"Отримано {value}.", "true", fly: true);
            t.Print($"{value}");
            t.Step("caller", "Console.WriteLine(value)", "Виведено.");
        }

        t.Step("caller", "foreach (int value in ReadUntilStop(input))", "MoveNext повернув false: цикл закінчено. Рядок \"99\" навіть не читали.", "false");

        return t.Check("12", "7");
    }

    private static IEnumerable<int> ReadUntilStop(Tracer t, string[] lines)
    {
        foreach (string line in lines)
        {
            t.Step("iterator", "if (line == \"стоп\")", $"Перевіряємо рядок \"{line}\".");

            if (line == "стоп")
            {
                t.Step("iterator", "yield break", "yield break: послідовність закінчується тут, решту масиву не переглядають.");
                yield break;
            }

            t.PausedAt("yield return int.Parse(line)");
            t.Step("iterator", "yield return int.Parse(line)", $"Віддаємо число з \"{line}\" і зупиняємося.");
            yield return int.Parse(line);
        }
    }

    // ---- finally.cs -------------------------------------------------------------

    public static Scene Finally()
    {
        var t = new Tracer("finally", "finally і break", FinallyCode);
        IEnumerable<int> numbers = Read(t);
        IEnumerator<int> e = numbers.GetEnumerator();
        t.Watch(e, "об'єкт ітератора");
        t.Step("caller", "foreach (int number in Read())", "foreach отримав енумератор. За лаштунками цикл загорнутий у try/finally з викликом Dispose.", "GetEnumerator()");

        int number = 0;

        while (true)
        {
            t.Step("caller", "foreach (int number in Read())", "Потрібен наступний елемент.", "MoveNext()");

            if (!t.MoveNext(e))
            {
                throw new InvalidOperationException("finally: цикл має перерватися break");
            }

            number = e.Current;
            t.Variable("number", () => number);
            t.Step("caller", "foreach (int number in Read())", $"Отримано {number}.", "true", fly: true);
            t.Print($"{number}");
            t.Step("caller", "Console.WriteLine(number)", "Виведено.");

            if (number == 2)
            {
                t.Step("caller", "break;", "break: решта елементів не потрібна. Метод досі стоїть усередині try.");
                break;
            }
        }

        t.Step("caller", "foreach (int number in Read())", "Виходячи з циклу, foreach викликає Dispose.", "Dispose()");
        e.Dispose();
        t.Done();
        t.Step("caller", "Console.WriteLine(\"після циклу\")", "Метод завершено, третій yield return так і не виконався.");
        t.Print("після циклу");
        t.Step("caller", "Console.WriteLine(\"після циклу\")", "Джерело закрите раніше, ніж програма пішла далі.");

        return t.Check("відкрили джерело", "1", "2", "закрили джерело", "після циклу");
    }

    private static IEnumerable<int> Read(Tracer t)
    {
        t.Print("відкрили джерело");
        t.Step("iterator", "відкрили джерело", "Перший MoveNext виконує метод із початку.");

        try
        {
            t.PausedAt("yield return 1");
            t.Step("iterator", "yield return 1", "Зупинка всередині try.");
            yield return 1;
            t.PausedAt("yield return 2");
            t.Step("iterator", "yield return 2", "Друга зупинка, теж усередині try.");
            yield return 2;
            yield return 3;
        }
        finally
        {
            t.Print("закрили джерело");
            t.Step("iterator", "закрили джерело", "Dispose не продовжує метод, а виконує його finally.");
        }
    }

    // ---- deferred.cs ------------------------------------------------------------

    public static Scene Deferred()
    {
        var t = new Tracer("deferred", "Відкладене виконання", DeferredCode);
        List<int> source = [1, 2, 3];
        t.Variable("source", () => source);
        t.Step("caller", "List<int> source", "Джерело з трьох чисел.");

        IEnumerable<int> doubled = Double(t, source);
        t.Watch(doubled, "об'єкт ітератора");
        t.Step("caller", "Double(source);", "Метод «викликано», але тіло не виконувалося: маємо лише опис того, як отримати числа. Поле items посилається на сам список.");

        t.Print("метод викликано, перебору ще не було");
        t.Step("caller", "перебору ще не було", "Перебору справді ще не було.");

        source.Add(4);
        t.Step("caller", "source.Add(4)", "Список змінився вже після виклику Double.");

        Enumerate(t, doubled, first: true, "перший", "перший:");

        source.Add(5);
        t.Step("caller", "source.Add(5)", "Ще одна зміна джерела.");

        Enumerate(t, doubled, first: false, "другий", "другий:");

        return t.Check("метод викликано, перебору ще не було",
            "  тіло методу почало виконуватись", "перший:  2 4 6 8",
            "  тіло методу почало виконуватись", "другий:  2 4 6 8 10");
    }

    private static void Enumerate(Tracer t, IEnumerable<int> items, bool first, string label, string at)
    {
        IEnumerator<int> e = items.GetEnumerator();

        if (!ReferenceEquals(e, items))
        {
            throw new InvalidOperationException("deferred: очікувався той самий об'єкт ітератора");
        }

        t.Watch(e, "об'єкт ітератора");
        t.Step("caller", at, first
            ? "string.Join перебирає послідовність: тільки тепер метод почне виконуватись."
            : "Другий перебір отримав той самий об'єкт, уже в стані 0. Метод виконається спочатку, тепер з п'ятьма елементами.", "GetEnumerator()");

        var results = new List<int>();

        while (t.MoveNext(e))
        {
            results.Add(e.Current);
            t.Variable(label, () => results);
            t.Step("caller", at, $"Отримано {e.Current}.", "true", fly: true);
        }

        t.Print($"{label}:  {string.Join(" ", results)}");
        t.Step("caller", at, "MoveNext повернув false: перебір закінчено.", "false");
        e.Dispose();
        t.Done();
        t.Step("caller", at, "Dispose повернув об'єкт у стан -2: для наступного перебору його можна віддати знову.", "Dispose()");
        t.Forget(label);
    }

    private static IEnumerable<int> Double(Tracer t, List<int> items)
    {
        t.Print("  тіло методу почало виконуватись");
        t.Step("iterator", "тіло методу почало виконуватись", "Тіло стартує лише з першим MoveNext.");

        foreach (int item in items)
        {
            t.PausedAt("yield return item * 2");
            t.Step("iterator", "yield return item * 2", item == 1
                ? "Беремо 1 зі списку й віддаємо 2. Стан -3 означає: метод виконується всередині foreach, який теж має свій try/finally."
                : $"Беремо {item} зі списку й віддаємо {item * 2}.");
            yield return item * 2;
        }
    }
}
