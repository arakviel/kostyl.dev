// Лекція 14: передавання параметрів, стек викликів, рекурсія.
namespace MemViz;

public static partial class Catalog
{
    public static SceneSet[] Methods() =>
    [
        new("by-value", "Параметр отримує копію", Increment, FillWithZeros, Replace, Shout),
        new("call-stack", "Кадри з'являються і зникають", CallChain),
        new("recursion", "Рекурсія по кадрах", Factorial, TraceDepth),
    ];

    private static Scene Increment()
    {
        var m = new Mem("increment", "Increment", """
            int x = 5;
            Increment(x);
            Console.WriteLine($"x після Increment: {x}");

            static void Increment(int n)
            {
                n++;
                Console.WriteLine($"  всередині Increment: n = {n}");
            }
            """);
        using Frame main = m.Call("Main");

        int x = 5;
        Cell cx = main.Val("x", () => x);
        m.Step("int x = 5;", "Змінна x лежить у кадрі Main.");

        Run(x);

        void Run(int n)
        {
            using (Frame f = m.Call("Increment"))
            {
                m.Copy(cx, f.Val("n", () => n));
                m.Step("static void Increment", "Виклик створює новий кадр. У параметр n копіюється значення x.");

                n++;
                m.Step("n++;", "Збільшується копія. Комірка x у кадрі Main не змінюється.");

                m.Print($"  всередині Increment: n = {n}");
                m.Step("всередині Increment", "Метод бачить своє значення: 6.");
            }

            m.Step("Increment(x);", "Метод завершився: кадр знято разом з n.");
        }

        m.Print($"x після Increment: {x}");
        m.Step("x після Increment", "x лишився 5.");
        return m.Check("  всередині Increment: n = 6", "x після Increment: 5");
    }

    private static Scene FillWithZeros()
    {
        var m = new Mem("fill", "FillWithZeros", """
            int[] data = [1, 2, 3];
            FillWithZeros(data);
            Console.WriteLine($"після FillWithZeros: {string.Join(", ", data)}");

            static void FillWithZeros(int[] items)
            {
                for (int i = 0; i < items.Length; i++)
                    items[i] = 0;
            }
            """);
        using Frame main = m.Call("Main");

        int[] data = [1, 2, 3];
        Cell cdata = main.Obj("data", () => data);
        m.Step("int[] data", "Масив у купі, у кадрі Main — посилання на нього.");

        Run(data);

        void Run(int[] items)
        {
            using (Frame f = m.Call("FillWithZeros"))
            {
                m.Copy(cdata, f.Obj("items", () => items));
                m.Step("static void FillWithZeros", "У параметр items копіюється посилання. Масив той самий.");

                int i = 0;
                f.Val("i", () => i);

                for (; i < items.Length; i++)
                {
                    items[i] = 0;
                    m.Step("items[i] = 0;", $"Запис у items[{i}] змінює спільний масив.");
                }
            }

            m.Step("FillWithZeros(data);", "Кадр знято, а масив у купі лишився зміненим.");
        }

        m.Print($"після FillWithZeros: {string.Join(", ", data)}");
        m.Step("після FillWithZeros", "Викликач бачить нулі.");
        return m.Check("після FillWithZeros: 0, 0, 0");
    }

    private static Scene Replace()
    {
        var m = new Mem("replace", "Replace", """
            int[] data = [0, 0, 0];
            Replace(data);
            Console.WriteLine($"після Replace: {string.Join(", ", data)}");

            static void Replace(int[] items)
            {
                items = [9, 9, 9];
                Console.WriteLine($"  всередині Replace: {string.Join(", ", items)}");
            }
            """);
        using Frame main = m.Call("Main");

        int[] data = [0, 0, 0];
        Cell cdata = main.Obj("data", () => data);
        m.Step("int[] data", "Масив у купі, data веде до нього.");

        Run(data);

        void Run(int[] items)
        {
            using (Frame f = m.Call("Replace"))
            {
                m.Copy(cdata, f.Obj("items", () => items));
                m.Step("static void Replace", "items — копія посилання.");

                items = [9, 9, 9];
                m.Step("items = [9, 9, 9];", "Присвоєння параметру змінює лише копію: items веде до нового масиву, data — до старого.");

                m.Print($"  всередині Replace: {string.Join(", ", items)}");
                m.Step("всередині Replace", "Усередині методу видно новий масив.");
            }

            m.Step("Replace(data);", "Кадр знято. На новий масив посилань не лишилося, його звільнить збирач сміття.");
        }

        m.Print($"після Replace: {string.Join(", ", data)}");
        m.Step("після Replace", "data не змінилась.");
        return m.Check("  всередині Replace: 9, 9, 9", "після Replace: 0, 0, 0");
    }

    private static Scene Shout()
    {
        var m = new Mem("shout", "Shout", """
            string title = "звіт";
            Shout(title);
            Console.WriteLine($"title після Shout: {title}");

            static void Shout(string text)
            {
                text = text.ToUpper();
                Console.WriteLine($"  всередині Shout: {text}");
            }
            """);
        using Frame main = m.Call("Main");

        string title = "звіт";
        Cell ctitle = main.Obj("title", () => title);
        m.Step("string title", "title веде до рядка в купі.");

        Run(title);

        void Run(string text)
        {
            using (Frame f = m.Call("Shout"))
            {
                m.Copy(ctitle, f.Obj("text", () => text));
                m.Step("static void Shout", "text — копія посилання на той самий рядок.");

                text = text.ToUpper();
                m.Step("text.ToUpper()", "ToUpper створює новий рядок, і посилання на нього записується в копію.");

                m.Print($"  всередині Shout: {text}");
                m.Step("всередині Shout", "Метод друкує новий рядок.");
            }

            m.Step("Shout(title);", "Кадр знято, на новий рядок посилань не лишилося.");
        }

        m.Print($"title після Shout: {title}");
        m.Step("title після Shout", "title веде до того самого рядка, що й раніше.");
        return m.Check("  всередині Shout: ЗВІТ", "title після Shout: звіт");
    }

    private static Scene CallChain()
    {
        var m = new Mem("chain", "A → B → C", """
            A();

            static void A()
            {
                int a = 1;
                Console.WriteLine($"A: a = {a}");
                B(a + 1);
            }

            static void B(int b)
            {
                Console.WriteLine($"B: b = {b}");
                C(b + 1);
            }

            static void C(int c)
            {
                Console.WriteLine($"C: c = {c}");
            }
            """);
        using Frame main = m.Call("Main");

        m.Step("", "На стеку один кадр — Main.");
        A();
        m.Step("A();", "Усі виклики повернулися, лишився кадр Main.");
        return m.Check("A: a = 1", "B: b = 2", "C: c = 3");

        void A()
        {
            using (Frame f = m.Call("A"))
            {
                m.Step("static void A()", "A викликано: новий кадр на вершині стеку. Кадри на схемі ростуть донизу.");
                int a = 1;
                Cell ca = f.Val("a", () => a);
                m.Step("int a = 1;", "a — локальна змінна кадру A.");
                m.Print($"A: a = {a}");
                m.Step("A: a =", "A друкує своє значення.");
                B(a + 1, ca);
            }

            m.Step("B(a + 1);", "B повернувся, тепер і A завершується: його кадр знімається.");
        }

        void B(int b, Cell from)
        {
            using (Frame f = m.Call("B"))
            {
                Cell cb = f.Val("b", () => b);
                m.Copy(from, cb);
                m.Step("static void B", "B отримує b = a + 1. Кадр A чекає під ним.");
                m.Print($"B: b = {b}");
                m.Step("B: b =", "Виконується лише метод на вершині стеку.");
                C(b + 1, cb);
            }

            m.Step("C(b + 1);", "C повернувся, B завершується: кадр B знімається.");
        }

        void C(int c, Cell from)
        {
            using Frame f = m.Call("C");
            m.Copy(from, f.Val("c", () => c));
            m.Step("static void C", "C отримує c = b + 1. На стеку чотири кадри.");
            m.Print($"C: c = {c}");
            m.Step("C: c =", "Кадри знімаються у зворотному порядку: спочатку C.");
        }
    }

    private static Scene Factorial()
    {
        var m = new Mem("factorial", "Factorial(4)", """
            Console.WriteLine(Factorial(4));

            static long Factorial(int n)
            {
                if (n <= 1)
                    return 1;                  // базовий випадок
                return n * Factorial(n - 1);   // рекурсивний випадок
            }
            """);
        using Frame main = m.Call("Main");

        m.Step("", "На стеку лише Main.");
        Cell? returned = null;
        long result = Run(4);
        m.Print($"{result}");
        m.Step("Console.WriteLine", "Увесь ланцюжок згорнувся в одне число.");
        return m.Check("24");

        long Run(int n)
        {
            using Frame f = m.Call($"Factorial({n})");
            f.Val("n", () => n);
            m.Step("static long Factorial", $"Новий кадр зі своїм n = {n}.");

            if (n <= 1)
            {
                returned = f.Returns(1L);
                m.Step("return 1;", "Базовий випадок: рекурсія зупиняється і повертає 1.");
                return 1;
            }

            m.Step("return n * Factorial", $"Щоб порахувати {n} * …, спершу потрібен Factorial({n - 1}). Кадр чекає.");
            long inner = Run(n - 1);

            m.Copy(returned!, f.Val("з виклику", () => inner));
            returned = f.Returns(n * inner);
            m.Step("return n * Factorial", $"Виклик повернув {inner}. Кадр домножує: {n} * {inner} = {n * inner}.");
            return n * inner;
        }
    }

    private static Scene TraceDepth()
    {
        var m = new Mem("trace", "Trace(3)", """
            Trace(3, 0);

            static void Trace(int n, int depth)
            {
                string pad = new string(' ', depth * 2);
                Console.WriteLine($"{pad}→ Trace({n})");
                if (n > 1)
                    Trace(n - 1, depth + 1);
                Console.WriteLine($"{pad}← Trace({n})");
            }
            """);
        using Frame main = m.Call("Main");

        m.Step("", "Метод друкує рядок на вході та на виході.");
        Run(3, 0);
        m.Step("Trace(3, 0);", "Стек знову такий, як на початку.");
        return m.Check("→ Trace(3)", "  → Trace(2)", "    → Trace(1)", "    ← Trace(1)", "  ← Trace(2)", "← Trace(3)");

        void Run(int n, int depth)
        {
            using (Frame f = m.Call($"Trace({n})"))
            {
                f.Val("n", () => n);
                f.Val("depth", () => depth);
                string pad = new string(' ', depth * 2);
                m.Print($"{pad}→ Trace({n})");
                m.Step("→ Trace", $"Вхід: рядок друкується до рекурсивного виклику. Глибина {depth}.");

                if (n > 1)
                {
                    Run(n - 1, depth + 1);
                }

                m.Print($"{pad}← Trace({n})");
                m.Step("← Trace", $"Вихід із Trace({n}): цей рядок чекав, доки завершаться глибші виклики.");
            }
        }
    }
}
