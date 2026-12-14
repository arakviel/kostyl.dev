// Лекція 05: значущі та посилальні типи.
using System.Text;

namespace MemViz;

public static partial class Catalog
{
    public static SceneSet[] Types() =>
    [
        new("copy", "Копія значення і копія посилання", CopyNumber, CopyArray, CopyBuilder),
        new("stack-heap", "Що лежить у кадрі, а що в купі", StackHeap),
        new("boxing", "Boxing і unboxing", Boxing, TwoBoxes),
        new("string", "Рядок: нове значення — новий об'єкт", Strings),
    ];

    /// <summary>Скільки байтів виділяє в купі операція.</summary>
    private static long Allocated(Func<object> create)
    {
        long start = GC.GetAllocatedBytesForCurrentThread();
        object value = create();
        long bytes = GC.GetAllocatedBytesForCurrentThread() - start;
        GC.KeepAlive(value);
        return bytes;
    }

    private static Scene CopyNumber()
    {
        var m = new Mem("number", "int", """
            int a = 5;
            int b = a;          // копія значення
            b = 10;
            Console.WriteLine($"a = {a}, b = {b}");
            """);
        using Frame main = m.Call("Main");

        m.Step("", "Кадр методу Main порожній: жодної змінної ще немає.");

        int a = 5;
        Cell ca = main.Val("a", () => a);
        m.Step("int a = 5;", "int — значущий тип: число 5 лежить у самій комірці a.");

        int b = a;
        m.Copy(ca, main.Val("b", () => b));
        m.Step("int b = a;", "Присвоєння копіює значення. b — окрема комірка з власним 5.");

        b = 10;
        m.Step("b = 10;", "Змінюється лише b. У a лишилося 5: зв'язку між комірками немає.");

        m.Print($"a = {a}, b = {b}");
        m.Step("Console.WriteLine", "Купа не використовувалась: обидва числа жили в кадрі.");
        return m.Check("a = 5, b = 10");
    }

    private static Scene CopyArray()
    {
        var m = new Mem("array", "int[]", """
            int[] x = [1, 2, 3];
            int[] y = x;        // копія посилання
            y[0] = 99;
            Console.WriteLine($"x[0] = {x[0]}, y[0] = {y[0]}");
            y = [7, 8, 9];      // y веде до нового масиву
            Console.WriteLine($"x[0] = {x[0]}, y[0] = {y[0]}");
            """);
        using Frame main = m.Call("Main");

        m.Step("", "Кадр Main порожній, у купі нічого немає.");

        int[] x = [1, 2, 3];
        Cell cx = main.Obj("x", () => x);
        m.Step("int[] x", "Масив створюється в купі, а в комірці x лежить лише посилання на нього.");

        int[] y = x;
        m.Copy(cx, main.Obj("y", () => y));
        m.Step("int[] y = x;", "Копіюється посилання, а не масив. Обидві змінні ведуть до одного об'єкта.");

        y[0] = 99;
        m.Step("y[0] = 99;", "Запис через y змінює об'єкт у купі.");

        m.Print($"x[0] = {x[0]}, y[0] = {y[0]}");
        m.Step("Console.WriteLine", "Зміну видно і через x: масив один.");

        y = [7, 8, 9];
        m.Step("y = [7, 8, 9];", "Тепер змінюється змінна y: у неї записано посилання на новий масив. x веде до старого.");

        m.Print($"x[0] = {x[0]}, y[0] = {y[0]}");
        m.Step("Console.WriteLine", "Дві змінні — два різні об'єкти.", 2);
        return m.Check("x[0] = 99, y[0] = 99", "x[0] = 99, y[0] = 7");
    }

    private static Scene CopyBuilder()
    {
        var m = new Mem("builder", "StringBuilder", """
            StringBuilder first = new("Привіт");
            StringBuilder second = first;
            second.Append(", світе");
            Console.WriteLine($"first = {first}, second = {second}");
            """);
        using Frame main = m.Call("Main");

        m.Step("", "Кадр Main порожній, у купі нічого немає.");

        StringBuilder first = new("Привіт");
        Cell cfirst = main.Obj("first", () => first);
        m.Step("first = new", "new створює об'єкт у купі. first тримає посилання на нього.");

        StringBuilder second = first;
        m.Copy(cfirst, main.Obj("second", () => second));
        m.Step("second = first;", "second отримує копію посилання. Другого об'єкта не створено.");

        second.Append(", світе");
        m.Step("Append", "Append змінює сам об'єкт, тож посилання лишаються тими самими.");

        m.Print($"first = {first}, second = {second}");
        m.Step("Console.WriteLine", "Обидва імені показують один і той самий змінений об'єкт.");
        return m.Check("first = Привіт, світе, second = Привіт, світе");
    }

    private static Scene StackHeap()
    {
        var m = new Mem("layout", "кадр і купа", """
            int a = 5;
            object boxed = a;
            int[] three = new int[3];
            string name = "Привіт";
            string text = name + "!";
            int[] alias = three;
            """);
        using Frame main = m.Call("Main");

        m.Step("", "Стек: кадр методу з локальними змінними. Купа: об'єкти, на які ці змінні посилаються.");

        int a = 5;
        Cell ca = main.Val("a", () => a);
        m.Step("int a = 5;", "Значення локальної змінної значущого типу лежить у кадрі. У купі нічого не з'явилося.");

        object boxed = a;
        main.Obj("boxed", () => boxed);
        m.Size(boxed, Allocated(static () => 5));
        m.Copy(ca, main.Obj("boxed", () => boxed));
        m.Step("object boxed = a;", "object — посилальний тип, тому число копіюється в новий об'єкт у купі (boxing): 24 байти.");

        int[] three = new int[3];
        Cell cthree = main.Obj("three", () => three);
        m.Size(three, Allocated(static () => new int[3]));
        m.Step("new int[3]", "Масив — об'єкт у купі: 40 байтів разом зі службовою частиною. Його int лежать усередині нього, а не на стеку.");

        string name = "Привіт";
        main.Obj("name", () => name);
        m.Step("string name", "Рядковий літерал теж лежить у купі. Він завантажений разом із програмою, тому тут нового виділення немає.");

        string text = name + "!";
        main.Obj("text", () => text);
        m.Size(text, Allocated(() => name + "!"));
        m.Step("name + \"!\"", "Склеювання створює новий рядок у купі: 40 байтів.");

        int[] alias = three;
        m.Copy(cthree, main.Obj("alias", () => alias));
        m.Step("int[] alias", "Копія посилання не виділяє в купі нічого: з'явилася тільки комірка в кадрі.");
        return m.Check();
    }

    private static Scene Boxing()
    {
        var m = new Mem("boxing", "boxing", """
            int a = 5;
            object boxed = a;      // boxing: копія a в купі
            a = 10;
            Console.WriteLine($"a = {a}, boxed = {boxed}");
            int back = (int)boxed; // unboxing: копія значення з об'єкта
            Console.WriteLine(back);
            """);
        using Frame main = m.Call("Main");

        m.Step("", "Кадр Main порожній, у купі нічого немає.");

        int a = 5;
        Cell ca = main.Val("a", () => a);
        m.Step("int a = 5;", "Число лежить у комірці a.");

        object boxed = a;
        Cell cboxed = main.Obj("boxed", () => boxed);
        m.Size(boxed, Allocated(static () => 5));
        m.Copy(ca, cboxed);
        m.Step("object boxed = a;", "Boxing: у купі створюється об'єкт, і в нього копіюється значення a.");

        a = 10;
        m.Step("a = 10;", "Змінюється тільки комірка a. Копія в об'єкті лишається 5.");

        m.Print($"a = {a}, boxed = {boxed}");
        m.Step("Console.WriteLine", "Два незалежні значення: 10 у кадрі та 5 у купі.");

        int back = (int)boxed;
        m.Copy(cboxed, main.Val("back", () => back));
        m.Step("int back", "Unboxing копіює значення з об'єкта назад у комірку.");

        m.Print($"{back}");
        m.Step("Console.WriteLine(back)", "Сам об'єкт лишається в купі, доки на нього посилається boxed.");
        return m.Check("a = 10, boxed = 5", "5");
    }

    private static Scene TwoBoxes()
    {
        var m = new Mem("two-boxes", "два об'єкти", """
            object o1 = 5;
            object o2 = 5;
            Console.WriteLine($"o1 == o2: {o1 == o2}");
            Console.WriteLine($"o1.Equals(o2): {o1.Equals(o2)}");
            """);
        using Frame main = m.Call("Main");

        m.Step("", "Однакові числа записуються у дві змінні типу object.");

        object o1 = 5;
        main.Obj("o1", () => o1);
        m.Size(o1, Allocated(static () => 5));
        m.Step("object o1", "Перший boxing створює об'єкт.");

        object o2 = 5;
        main.Obj("o2", () => o2);
        m.Size(o2, Allocated(static () => 5));
        m.Step("object o2", "Другий boxing створює ще один об'єкт, хоча число те саме.");

        m.Print($"o1 == o2: {o1 == o2}");
        m.Step("o1 == o2:", "Для object оператор == порівнює посилання. Стрілки ведуть до різних об'єктів — False.");

        m.Print($"o1.Equals(o2): {o1.Equals(o2)}");
        m.Step("o1.Equals(o2)", "Equals у Int32 порівнює значення всередині об'єктів — True.");
        return m.Check("o1 == o2: False", "o1.Equals(o2): True");
    }

    private static Scene Strings()
    {
        var m = new Mem("string", "string", """
            string s1 = "Привіт";
            string s2 = s1;
            s2 += "!";
            Console.WriteLine($"s1 = {s1}, s2 = {s2}");
            """);
        using Frame main = m.Call("Main");

        m.Step("", "Кадр Main порожній.");

        string s1 = "Привіт";
        Cell c1 = main.Obj("s1", () => s1);
        m.Step("string s1", "string — посилальний тип: у комірці посилання, символи лежать у купі.");

        string s2 = s1;
        m.Copy(c1, main.Obj("s2", () => s2));
        m.Step("string s2 = s1;", "s2 отримує копію посилання на той самий рядок.");

        s2 += "!";
        m.Step("s2 += \"!\";", "Рядок змінити не можна: += створює новий об'єкт і записує посилання на нього в s2.");

        m.Print($"s1 = {s1}, s2 = {s2}");
        m.Step("Console.WriteLine", "s1 і далі веде до старого рядка. Тому рядок поводиться як значення.");
        return m.Check("s1 = Привіт, s2 = Привіт!");
    }
}
