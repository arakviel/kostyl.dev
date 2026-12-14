// Лекція 15: ref, out, ref-локальні змінні й ref-повернення.
using System.Runtime.CompilerServices;

namespace MemViz;

public static partial class Catalog
{
    public static SceneSet[] RefOut() =>
    [
        new("ref", "ref: інше ім'я тієї самої змінної", Swap, AddTo, DoubleItem, Grow),
        new("out-param", "out: метод записує у змінну викликача", TryDivide),
        new("ref-local", "ref-локальна змінна і ref-повернення", RefLocal, RefReturn),
    ];

    private static Scene Swap()
    {
        var m = new Mem("swap", "Swap", """
            int a = 1, b = 2;
            Swap(ref a, ref b);
            Console.WriteLine($"після Swap: a = {a}, b = {b}");

            static void Swap(ref int x, ref int y)
            {
                int temp = x;
                x = y;
                y = temp;
            }
            """);
        using Frame main = m.Call("Main");

        int a = 1, b = 2;
        Cell ca = main.Val("a", () => a);
        Cell cb = main.Val("b", () => b);
        m.Step("int a = 1, b = 2;", "Дві змінні в кадрі Main.");

        Run(ref a, ref b);

        void Run(ref int x, ref int y)
        {
            using (Frame f = m.Call("Swap"))
            {
                f.Alias("x", ca, Unsafe.AreSame(ref x, ref a));
                f.Alias("y", cb, Unsafe.AreSame(ref y, ref b));
                m.Step("static void Swap", "ref не копіює значення: x — інше ім'я змінної a, y — інше ім'я b.");

                int temp = x;
                f.Val("temp", () => temp);
                m.Step("int temp = x;", "Читання x — це читання a. Значення 1 копіюється в temp.");

                x = y;
                m.Step("x = y;", "Присвоєння параметру x змінює a в кадрі Main.");

                y = temp;
                m.Step("y = temp;", "Присвоєння параметру y змінює b.");
            }

            m.Step("Swap(ref a, ref b);", "Кадр знято, а значення a і b вже обміняні.");
        }

        m.Print($"після Swap: a = {a}, b = {b}");
        m.Step("після Swap", "Викликач бачить зміну.");
        return m.Check("після Swap: a = 2, b = 1");
    }

    private static Scene AddTo()
    {
        var m = new Mem("add-to", "AddTo", """
            int counter = 10;
            AddTo(ref counter, 5);
            Console.WriteLine($"counter = {counter}");

            static void AddTo(ref int target, int amount) => target += amount;
            """);
        using Frame main = m.Call("Main");

        int counter = 10;
        Cell cc = main.Val("counter", () => counter);
        m.Step("int counter", "Змінна в кадрі Main.");

        Run(ref counter, 5);

        void Run(ref int target, int amount)
        {
            using (Frame f = m.Call("AddTo"))
            {
                f.Alias("target", cc, Unsafe.AreSame(ref target, ref counter));
                f.Val("amount", () => amount);
                m.Step("static void AddTo", "target — інше ім'я counter, amount — звичайна копія числа 5.");

                target += amount;
                m.Step("target += amount", "Додавання записується прямо в counter.");
            }

            m.Step("AddTo(ref counter, 5);", "Кадр знято, counter дорівнює 15.");
        }

        m.Print($"counter = {counter}");
        m.Step("Console.WriteLine", "Результат друкує викликач.");
        return m.Check("counter = 15");
    }

    private static Scene DoubleItem()
    {
        var m = new Mem("element", "елемент масиву", """
            int[] data = [10, 20, 30];
            Double(ref data[1]);
            Console.WriteLine($"data = {string.Join(", ", data)}");

            static void Double(ref int value) => value *= 2;
            """);
        using Frame main = m.Call("Main");

        int[] data = [10, 20, 30];
        main.Obj("data", () => data);
        m.Step("int[] data", "Масив у купі.");

        Run(ref data[1]);

        void Run(ref int value)
        {
            using (Frame f = m.Call("Double"))
            {
                f.AliasItem("value", data, 1, Unsafe.AreSame(ref value, ref data[1]));
                m.Step("static void Double", "value — інше ім'я елемента data[1], тобто місця всередині масиву в купі.");

                value *= 2;
                m.Step("value *= 2", "Подвоюється сам елемент масиву.");
            }

            m.Step("Double(ref data[1]);", "Кадр знято.");
        }

        m.Print($"data = {string.Join(", ", data)}");
        m.Step("Console.WriteLine", "Елемент змінено без повернення значення.");
        return m.Check("data = 10, 40, 30");
    }

    private static Scene Grow()
    {
        var m = new Mem("grow", "Grow", """
            int[] data = [10, 40, 30];
            Grow(ref data);
            Console.WriteLine($"після Grow: Length = {data.Length}, {string.Join(", ", data)}");

            static void Grow(ref int[] items)
            {
                Array.Resize(ref items, items.Length + 2);
                items[^1] = 99;
            }
            """);
        using Frame main = m.Call("Main");

        int[] data = [10, 40, 30];
        Cell cdata = main.Obj("data", () => data);
        m.Step("int[] data", "data веде до масиву з трьох елементів.");

        Run(ref data);

        void Run(ref int[] items)
        {
            using (Frame f = m.Call("Grow"))
            {
                f.Alias("items", cdata, Unsafe.AreSame(ref items, ref data));
                m.Step("static void Grow", "items — інше ім'я самої змінної data, а не копія посилання.");

                Array.Resize(ref items, items.Length + 2);
                m.Step("Array.Resize", "Масив не росте: створюється новий, елементи копіюються, і посилання записується в data.");

                items[^1] = 99;
                m.Step("items[^1] = 99;", "Запис у новий масив.");
            }

            m.Step("Grow(ref data);", "Кадр знято. data веде до нового масиву, старий став сміттям.");
        }

        m.Print($"після Grow: Length = {data.Length}, {string.Join(", ", data)}");
        m.Step("після Grow", "Викликач бачить новий масив.");
        return m.Check("після Grow: Length = 5, 10, 40, 30, 0, 99");
    }

    private static Scene TryDivide()
    {
        var m = new Mem("try-divide", "TryDivide", """
            if (TryDivide(17, 5, out int quotient))
                Console.WriteLine($"4: 17 / 5 = {quotient}");
            if (!TryDivide(1, 0, out quotient))
                Console.WriteLine($"4: ділення на нуль, quotient = {quotient}");

            static bool TryDivide(int a, int b, out int result)
            {
                if (b == 0)
                {
                    result = 0;
                    return false;
                }
                result = a / b;
                return true;
            }
            """);
        using Frame main = m.Call("Main");

        int quotient = 0;
        bool assigned = false;
        Cell cq = main.Empty("quotient");
        m.Step("out int quotient", "Змінна quotient оголошена прямо у виклику. Значення ще не присвоєно.");

        bool ok = Run(17, 5, out quotient);

        if (ok)
        {
            m.Print($"4: 17 / 5 = {quotient}");
            m.Step("17 / 5 =", "Метод повернув true, у quotient — результат.");
        }

        bool second = Run(1, 0, out quotient);

        if (!second)
        {
            m.Print($"4: ділення на нуль, quotient = {quotient}");
            m.Step("ділення на нуль", "Метод повернув false, а в quotient — 0: out зобов'язує присвоїти значення на кожному шляху.");
        }

        return m.Check("4: 17 / 5 = 3", "4: ділення на нуль, quotient = 0");

        bool Run(int a, int b, out int result)
        {
            string call = assigned ? "TryDivide(1, 0," : "TryDivide(17, 5,";
            bool value;

            using (Frame f = m.Call("TryDivide"))
            {
                f.Val("a", () => a);
                f.Val("b", () => b);
                // out: до присвоєння всередині методу читати result не можна, тому показуємо лише зв'язок
                Unsafe.SkipInit(out result);
                f.Alias("result", cq, Unsafe.AreSame(ref result, ref quotient));
                m.Step("static bool TryDivide", "a і b — копії, result — інше ім'я quotient.");

                if (b == 0)
                {
                    result = 0;
                    m.Step("result = 0;", "Дільник нуль. Перед виходом метод усе одно мусить щось записати.");
                    value = false;
                    f.Returns(value);
                    m.Step("return false;", "Повертається false.");
                }
                else
                {
                    result = a / b;
                    assigned = true;
                    cq = main.Val("quotient", () => quotient);
                    m.Step("result = a / b;", "Присвоєння параметру result — це присвоєння змінній quotient викликача.");
                    value = true;
                    f.Returns(value);
                    m.Step("return true;", "Повертається true.");
                }
            }

            m.Step(call, "Кадр знято, значення в quotient лишилося.");
            return value;
        }
    }

    private static Scene RefLocal()
    {
        var m = new Mem("ref-local", "ref-локальна", """
            int[] data = [10, 20, 30];
            ref int slot = ref data[1];
            slot = 99;
            Console.WriteLine($"після slot = 99: {string.Join(", ", data)}");
            """);
        using Frame main = m.Call("Main");

        int[] data = [10, 20, 30];
        main.Obj("data", () => data);
        m.Step("int[] data", "Масив у купі.");

        ref int slot = ref data[1];
        main.AliasItem("slot", data, 1, Unsafe.AreSame(ref slot, ref data[1]));
        m.Step("ref int slot", "slot не містить числа: це ще одне ім'я елемента data[1].");

        slot = 99;
        m.Step("slot = 99;", "Запис через slot змінює елемент масиву.");

        m.Print($"після slot = 99: {string.Join(", ", data)}");
        m.Step("Console.WriteLine", "Зміну видно в самому масиві.");
        return m.Check("після slot = 99: 10, 99, 30");
    }

    private static Scene RefReturn()
    {
        var m = new Mem("ref-return", "ref-повернення", """
            ref int found = ref Find(data, 30);   // data = [10, 99, 30]
            found = 0;
            int copy = Find(data, 99);
            copy = -1;
            Console.WriteLine($"після copy = -1: {string.Join(", ", data)}");

            static ref int Find(int[] items, int value)
            {
                for (int i = 0; i < items.Length; i++)
                    if (items[i] == value)
                        return ref items[i];
                throw new ArgumentException("значення немає в масиві");
            }
            """);
        using Frame main = m.Call("Main");

        int[] data = [10, 99, 30];
        Cell cdata = main.Obj("data", () => data);
        m.Step("", "Масив після попереднього прикладу: 10, 99, 30.");

        ref int found = ref Find(data, 30);
        main.AliasItem("found", data, 2, Unsafe.AreSame(ref found, ref data[2]));
        m.Step("ref int found", "Метод повернув посилання на місце, тож found — інше ім'я data[2].");

        found = 0;
        m.Step("found = 0;", "Обнулено сам елемент масиву.");

        int copy = Find(data, 99);
        main.Val("copy", () => copy);
        m.Step("int copy", "Без ref повернене посилання розіменовується: у copy потрапляє копія числа 99.");

        copy = -1;
        m.Step("copy = -1;", "Змінюється лише копія. Масив не зачеплено.");

        m.Print($"після copy = -1: {string.Join(", ", data)}");
        m.Step("Console.WriteLine", "Запис через посилання дійшов до масиву, запис у копію — ні.");
        return m.Check("після copy = -1: 10, 99, 0");

        ref int Find(int[] items, int value)
        {
            using Frame f = m.Call("Find");
            m.Copy(cdata, f.Obj("items", () => items));
            f.Val("value", () => value);
            m.Step("static ref int Find", $"Find шукає {value}. items — копія посилання на той самий масив.");

            for (int i = 0; i < items.Length; i++)
            {
                if (items[i] == value)
                {
                    f.AliasItem("повертає", items, i, Unsafe.AreSame(ref items[i], ref data[i]), isReturn: true);
                    m.Step("return ref items[i];", $"Знайдено на місці {i}. Повертається не число {value}, а посилання на елемент.");
                    return ref items[i];
                }
            }

            throw new ArgumentException("значення немає в масиві");
        }
    }
}
