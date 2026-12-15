// Сцени з reachability.cs лекції про збирання сміття
using System.Runtime.CompilerServices;

namespace GcViz;

public static partial class Catalog
{
    private static readonly List<Node> Registry = new();

    private const string CycleCode = """
        WeakReference cycle = CreateCycle();
        GC.Collect();
        Console.WriteLine($"цикл без коренів:       {cycle.IsAlive}");

        static WeakReference CreateCycle()
        {
            Node first = new();
            Node second = new();
            first.Next = second;
            second.Next = first;
            return new WeakReference(first);
        }

        class Node { public Node? Next; }
        """;

    private const string FieldCode = """
        Node root = new();
        WeakReference child = AttachChild(root);
        GC.Collect();
        Console.WriteLine($"досяжний через поле:    {child.IsAlive}");

        root.Next = null;
        GC.Collect();
        Console.WriteLine($"після root.Next = null: {child.IsAlive}");

        static WeakReference AttachChild(Node parent)
        {
            parent.Next = new Node();
            return new WeakReference(parent.Next);
        }
        """;

    private const string StaticCode = """
        WeakReference stored = Register();
        GC.Collect();
        Console.WriteLine($"лежить у static-списку: {stored.IsAlive}");

        static WeakReference Register()
        {
            Node node = new();
            Registry.All.Add(node);
            return new WeakReference(node);
        }

        static class Registry
        {
            public static readonly List<Node> All = new();
        }
        """;

    public static SceneSet[] Roots() =>
    [
        new("gc-roots", "Досяжність і корені",
            Cycle, Field, StaticList),
    ];

    private static Scene Cycle()
    {
        var t = new Tracer("cycle", "Цикл без коренів", "graph", CycleCode);
        WeakReference cycle = CreateCycle(t);

        t.Forget("first", "second");
        t.Step("WeakReference cycle = CreateCycle()", "Метод завершився: first і second зникли. Об'єкти досі посилаються один на одного, але з коренів до них не дійти.");
        t.Step("GC.Collect()", "GC обходить купу від коренів. Коренів, що ведуть до цих об'єктів, немає: позначати нічого. Слабке посилання cycle об'єкт не тримає.");

        GC.Collect();
        t.Step("GC.Collect()", "Обидва об'єкти зібрано разом з їхнім циклом. Слабке посилання тепер порожнє.");
        t.Verify();

        t.Print($"цикл без коренів:       {cycle.IsAlive}");
        t.Step("Console.WriteLine", "IsAlive — False. Підрахунок посилань такий цикл не звільнив би, а обхід від коренів звільняє.");

        return t.Check("цикл без коренів:       False");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference CreateCycle(Tracer t)
    {
        Node first = new();
        t.Track(first, "Node");
        t.Local("first", () => first);
        t.Step("Node first = new()", "Перший вузол у купі. Локальна змінна first — корінь.");

        Node second = new();
        t.Track(second, "Node");
        t.Local("second", () => second);
        t.Step("Node second = new()", "Другий вузол і другий корінь.");

        first.Next = second;
        t.Step("first.Next = second", "Поле першого вузла посилається на другий.");

        second.Next = first;
        t.Step("second.Next = first", "Другий посилається на перший: цикл.");

        var weak = new WeakReference(first);
        t.Weak("cycle", weak);
        t.Step("return new WeakReference(first)", "Слабке посилання лише спостерігає за об'єктом: коренем воно не є.");

        return weak;
    }

    private static Scene Field()
    {
        var t = new Tracer("field", "Поле тримає об'єкт", "graph", FieldCode);

        Node root = NewRoot(t);
        WeakReference child = AttachChild(t, root);

        t.Forget("parent");
        t.Step("WeakReference child = AttachChild(root)", "AttachChild завершився, parent зник. Новий вузол тримає тільки поле root.Next.");

        t.Mark(1);
        t.Step("GC.Collect()", "Позначення: GC стартує з кореня root і позначає перший вузол живим.");
        t.Mark(2);
        t.Step("GC.Collect()", "Далі йде за його полями: через Next досяжний і другий вузол.");

        GC.Collect();
        t.Verify();
        t.Step("GC.Collect()", "Недосяжних об'єктів немає: збирати нічого.");

        t.Print($"досяжний через поле:    {child.IsAlive}");
        t.Step("досяжний через поле", "Другий вузол живий, хоч жодна змінна на нього не вказує.");

        root.Next = null;
        t.Step("root.Next = null", "Єдиний шлях до другого вузла розірвано: тепер це сміття.");

        t.Mark(1);
        t.Step("GC.Collect()", "Обхід від root знаходить тільки перший вузол.", 2);

        GC.Collect();
        t.Step("GC.Collect()", "Непозначений вузол зібрано, його пам'ять вільна.", 2);
        t.Verify();

        t.Print($"після root.Next = null: {child.IsAlive}");
        t.Step("після root.Next = null:", "IsAlive — False.");
        GC.KeepAlive(root);

        return t.Check("досяжний через поле:    True", "після root.Next = null: False");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Node NewRoot(Tracer t)
    {
        Node root = new();
        t.Track(root, "Node");
        var box = new Node[] { root };
        t.Local("root", () => box[0]);
        t.Step("Node root = new()", "Змінна root — корінь.");
        return root;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference AttachChild(Tracer t, Node parent)
    {
        t.Local("parent", () => parent);
        t.Step("static WeakReference AttachChild", "Параметр parent — ще один корінь на той самий вузол.");

        parent.Next = new Node();
        t.Track(parent.Next, "Node");
        t.Step("parent.Next = new Node()", "Новий вузол посилають у поле. Власної змінної він не має.");

        var weak = new WeakReference(parent.Next);
        t.Weak("child", weak);
        t.Step("return new WeakReference(parent.Next)", "Слабке посилання child спостерігає за новим вузлом.");

        return weak;
    }

    private static Scene StaticList()
    {
        Registry.Clear();
        var t = new Tracer("static", "Статичний список", "graph", StaticCode);
        t.Track(Registry, "List<Node>");
        t.Static("Registry.All", () => Registry);
        t.Step("public static readonly", "Статичне поле — корінь, що живе весь час роботи програми.");

        WeakReference stored = Register(t);
        t.Forget("node");
        t.Step("WeakReference stored = Register()", "Локальна node зникла, але вузол лишився в списку.");

        t.Mark(1);
        t.Step("GC.Collect()", "Позначення починається зі статичного кореня: список живий.");
        t.Mark(2);
        t.Step("GC.Collect()", "Елементи списку досяжні через нього.");

        GC.Collect();
        t.Verify();
        t.Print($"лежить у static-списку: {stored.IsAlive}");
        t.Step("Console.WriteLine", "Вузол живий, доки його не приберуть зі списку. Так статичні колекції й спричиняють витоки пам'яті.");

        return t.Check("лежить у static-списку: True");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference Register(Tracer t)
    {
        Node node = new();
        t.Track(node, "Node");
        t.Local("node", () => node);
        t.Step("Node node = new()", "Вузол поки тримає лише локальна змінна.");

        Registry.Add(node);
        t.Step("Registry.All.Add(node)", "Список отримав посилання на вузол: тепер є і другий шлях, від статичного кореня.");

        var weak = new WeakReference(node);
        t.Weak("stored", weak);
        t.Step("return new WeakReference(node)", "Слабке посилання stored лише спостерігає.");

        return weak;
    }
}
