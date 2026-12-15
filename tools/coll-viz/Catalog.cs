// Вміст кожного кроку читається з внутрішніх полів справжніх колекцій .NET
using System.Reflection;

namespace CollViz;

public static class Catalog
{
    // ---- List<T> ------------------------------------------------------------------

    private const string ListCode = """
        List<int> list = [];

        for (int i = 1; i <= 9; i++)
        {
            list.Add(i);
        }

        list.TrimExcess();
        """;

    public static Scene ListGrowth()
    {
        var r = new Recorder("list", "Подвоєння масиву", "list", ListCode);
        List<int> list = [];
        r.Add("List<int> list = []", "Порожній список ще не має масиву: Capacity = 0.", list: Snapshot(list));

        var capacities = new List<int>();

        for (int i = 1; i <= 9; i++)
        {
            int[] before = Recorder.Field<int[]>(list, "_items");
            list.Add(i);
            int[] after = Recorder.Field<int[]>(list, "_items");

            if (ReferenceEquals(before, after))
            {
                r.Add("list.Add(i)", $"Місце є: {i} просто записано в комірку {i - 1}. Count = {list.Count}.", list: Snapshot(list));
            }
            else
            {
                capacities.Add(after.Length);
                string note = before.Length == 0
                    ? $"Перший Add виділяє масив на {after.Length} елементи."
                    : $"Масив повний: виділено новий на {after.Length}, усе зі старого (на {before.Length}) скопійовано, старий стане сміттям.";
                r.Add("list.Add(i)", note, list: Snapshot(list, before.Length == 0 ? null : before));
            }
        }

        if (!capacities.SequenceEqual([4, 8, 16]))
        {
            throw new InvalidOperationException($"list: ємності {string.Join(",", capacities)}, у лекції 4, 8, 16");
        }

        int[] untrimmed = Recorder.Field<int[]>(list, "_items");
        list.TrimExcess();
        r.Add("list.TrimExcess()", $"TrimExcess копіює елементи в масив рівно на {list.Capacity}: зайве місце звільнено.", list: Snapshot(list, untrimmed));

        return r.Check();
    }

    private static ListView Snapshot(List<int> list, int[]? old = null)
    {
        int[] items = Recorder.Field<int[]>(list, "_items");
        int size = Recorder.Field<int>(list, "_size");

        return new ListView(
            items.Select((value, i) => i < size ? value.ToString() : null).ToList(), size,
            old?.Select((value, i) => i < size ? value.ToString() : null).ToList());
    }

    // ---- Dictionary -----------------------------------------------------------------

    private const string AddCode = """
        Dictionary<int, string> marks = new(capacity: 3);

        marks[10] = "Оля";
        marks[23] = "Іван";
        marks[13] = "Марко";
        marks[8] = "Ніна";
        """;

    private const string LookupCode = """
        Dictionary<int, string> marks = new(capacity: 3)
        {
            [10] = "Оля", [23] = "Іван", [13] = "Марко",
        };

        Console.WriteLine(marks[10]);

        Console.WriteLine(marks.ContainsKey(16));
        """;

    public static Scene Adding()
    {
        var r = new Recorder("add", "Додавання", "dict", AddCode);
        Dictionary<int, string> marks = new(capacity: 3);
        r.Add("new(capacity: 3)", "Два масиви: кошики й записи. Розмір — просте число 3.", dict: Snapshot(marks));

        (int Key, string Name)[] data = [(10, "Оля"), (23, "Іван"), (13, "Марко"), (8, "Ніна")];

        foreach (var (key, value) in data)
        {
            int size = Recorder.Field<int[]>(marks, "_buckets").Length;
            marks[key] = value;
            int[] buckets = Recorder.Field<int[]>(marks, "_buckets");
            int bucket = (int)((uint)key.GetHashCode() % (uint)buckets.Length);
            int entry = buckets[bucket] - 1;
            int next = Snapshot(marks).Entries[entry]!.Next;

            string note = buckets.Length != size
                ? $"Місця немає: кошиків і записів тепер {buckets.Length}, а всі ключі розкладено заново. {key} % {buckets.Length} = {bucket}."
                : next >= 0
                    ? $"{key} % {size} = {bucket}, а кошик уже зайнятий: колізія. Новий запис стає першим і посилається на попередній (next = {next})."
                    : $"Хеш-код int — саме число. {key} % {size} = {bucket}: кошик {bucket} посилається на запис {entry}.";

            r.Add($"marks[{key}]", note, dict: Snapshot(marks, bucket, [entry]));
        }

        return r.Check();
    }

    public static Scene Lookup()
    {
        var r = new Recorder("lookup", "Пошук", "dict", LookupCode);
        Dictionary<int, string> marks = new(capacity: 3) { [10] = "Оля", [23] = "Іван", [13] = "Марко" };
        r.Add("[10] =", "Ключі 10 та 13 потрапили в один кошик і пов'язані ланцюжком.", dict: Snapshot(marks));

        foreach (var (key, at) in new[] { (10, "marks[10]"), (16, "ContainsKey(16)") })
        {
            DictView view = Snapshot(marks);
            int bucket = (int)((uint)key.GetHashCode() % (uint)view.Buckets.Count);
            r.Add(at, $"Шукаємо {key}: {key} % {view.Buckets.Count} = {bucket}, дивимося лише в кошик {bucket}.", dict: Snapshot(marks, bucket));

            var probed = new List<int>();
            int? found = null;

            for (int i = view.Buckets[bucket] - 1; i >= 0; i = view.Entries[i]!.Next)
            {
                probed.Add(i);
                bool same = view.Entries[i]!.Key == key.ToString();
                r.Add(at, same
                    ? $"Запис {i}: ключ збігся ({view.Entries[i]!.Key}), значення знайдено."
                    : $"Запис {i}: ключ {view.Entries[i]!.Key}, не той. Ідемо далі за next.", dict: Snapshot(marks, bucket, [.. probed], same ? i : null));

                if (same)
                {
                    found = i;
                    break;
                }
            }

            bool actual = marks.ContainsKey(key);

            if (actual != found.HasValue)
            {
                throw new InvalidOperationException($"lookup: обхід ланцюжка не збігся з ContainsKey({key})");
            }

            r.Out.Add(key == 10 ? marks[10] : actual.ToString());
            r.Add(at, actual
                ? "Переглянуто два записи, а не весь словник."
                : "Ланцюжок закінчився: такого ключа немає. Решту записів навіть не переглядали.", dict: Snapshot(marks, bucket, [.. probed], found));
        }

        return r.Check("Оля", "False");
    }

    private static DictView Snapshot(Dictionary<int, string> dictionary, int? bucket = null, List<int>? probed = null, int? found = null)
    {
        int[] buckets = Recorder.Field<int[]>(dictionary, "_buckets");
        var entries = Recorder.Field<Array>(dictionary, "_entries");
        int count = Recorder.Field<int>(dictionary, "_count");
        var views = new List<EntryView?>();

        for (int i = 0; i < entries.Length; i++)
        {
            object entry = entries.GetValue(i)!;
            views.Add(i < count
                ? new EntryView(Member(entry, "key")!.ToString()!, (string)Member(entry, "value")!, (uint)Member(entry, "hashCode")!, (int)Member(entry, "next")!)
                : null);
        }

        return new DictView([.. buckets], views, bucket, probed, found);
    }

    private static object? Member(object entry, string name) =>
        entry.GetType().GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(entry);

    // ---- PriorityQueue --------------------------------------------------------------

    private const string EnqueueCode = """
        PriorityQueue<int, int> queue = new();

        foreach (int number in new[] { 50, 40, 30, 20, 10, 60, 5 })
        {
            queue.Enqueue(number, number);
        }
        """;

    private const string DequeueCode = """
        while (queue.Count > 0)
        {
            Console.Write($"{queue.Dequeue()} ");
        }
        """;

    private static readonly int[] Numbers = [50, 40, 30, 20, 10, 60, 5];

    /// <summary>Порівнює пріоритети й записує, як у цю мить лежить масив купи.</summary>
    private sealed class Spy : IComparer<int>
    {
        public Action<int, int>? Seen;

        public int Compare(int x, int y)
        {
            Seen?.Invoke(x, y);
            return x.CompareTo(y);
        }
    }

    public static Scene HeapEnqueue()
    {
        var r = new Recorder("enqueue", "Enqueue: вгору", "heap", EnqueueCode);
        var spy = new Spy();
        PriorityQueue<int, int> queue = new(spy);
        var plain = new PriorityQueue<int, int>();
        r.Add("PriorityQueue<int, int> queue", "Порожня купа. У кожного вузла до чотирьох дітей, а пріоритет батька не більший за пріоритети дітей.", heap: Snapshot(queue));

        foreach (int number in Numbers)
        {
            int hole = queue.Count;
            int comparisons = 0;

            if (hole > 0)
            {
                r.Add("queue.Enqueue", $"Для {number} відведено вільну комірку {hole}. Поки {number} не записано, порівнюємо його з батьком цієї комірки.",
                    heap: Snapshot(queue, hole: hole, moving: number));
            }

            spy.Seen = (x, y) =>
            {
                comparisons++;
                bool up = x < y;
                r.Add("queue.Enqueue", up
                    ? $"{x} менший за батька {y}: {y} спускається у вільну комірку, а вільною стає комірка батька."
                    : $"{x} не менший за батька {y}: {x} залишиться у вільній комірці.",
                    heap: Snapshot(queue, x, y, hole, x));

                if (up)
                {
                    hole = IndexOf(queue, y, hole);
                }
            };

            queue.Enqueue(number, number);
            plain.Enqueue(number, number);
            spy.Seen = null;
            Same(queue, plain);
            r.Add("queue.Enqueue", comparisons == 0
                ? $"{number} — перший елемент: він одразу стає коренем."
                : $"{number} записано в комірку {IndexOf(queue, number, -1)}. Порівнянь: {comparisons}.", heap: Snapshot(queue));
        }

        r.Out.Add($"у масиві:  {string.Join(" ", queue.UnorderedItems.Select(item => item.Element))}");
        Scene scene = r.Check("у масиві:  5 10 40 30 20 60 50");
        // вивід тут лише для звіряння з лекцією, на сцені його немає
        return scene with { Steps = scene.Steps.Select(s => s with { Out = [] }).ToList() };
    }

    public static Scene HeapDequeue()
    {
        var r = new Recorder("dequeue", "Dequeue: униз", "heap", DequeueCode);
        var spy = new Spy();
        PriorityQueue<int, int> queue = new(spy);
        var plain = new PriorityQueue<int, int>();
        Array.ForEach(Numbers, n => queue.Enqueue(n, n));
        Array.ForEach(Numbers, n => plain.Enqueue(n, n));
        r.Add("while (queue.Count > 0)", "Купа після семи Enqueue. Найменший завжди в комірці 0.", heap: Snapshot(queue));

        var taken = new List<int>();

        while (queue.Count > 0)
        {
            int root = queue.Peek();
            int hole = 0;
            int moving = Recorder.Field<(int Element, int Priority)[]>(queue, "_nodes")[queue.Count - 1].Element;

            if (queue.Count > 1)
            {
                HeapView lifted = Snapshot(queue, hole: 0, moving: moving);
                lifted.Nodes[queue.Count - 1] = null;
                r.Add("queue.Dequeue()", $"Корінь {root} забираємо. Останній елемент {moving} знімаємо з кінця: йому треба знайти місце, а комірка 0 вільна.", heap: lifted);
            }

            spy.Seen = (x, y) =>
            {
                bool down = x == moving && x > y;
                r.Add("queue.Dequeue()", x != moving
                    ? $"Шукаємо найменшу дитину вільної комірки: порівнюємо {x} та {y}."
                    : down
                        ? $"{x} більший за найменшу дитину {y}: {y} піднімається у вільну комірку."
                        : $"{x} не більший за найменшу дитину {y}: {x} залишиться у вільній комірці.",
                    heap: Snapshot(queue, x, y, hole, moving));

                if (down)
                {
                    hole = IndexOf(queue, y, hole);
                }
            };

            int value = queue.Dequeue();
            int expected = plain.Dequeue();
            spy.Seen = null;

            if (value != expected)
            {
                throw new InvalidOperationException("heap: з IComparer вийшов інший елемент");
            }

            Same(queue, plain);
            taken.Add(value);
            r.Out.Clear();
            r.Out.Add(string.Join(" ", taken));
            r.Add("queue.Dequeue()", queue.Count == 0
                ? "Останній елемент забрано: елементи вийшли за зростанням."
                : $"Забрано {value}. Новий корінь — {queue.Peek()}.", heap: Snapshot(queue));
        }

        return r.Check("5 10 20 30 40 50 60");
    }

    /// <summary>З власним IComparer розкладка має бути такою самою, як без нього.</summary>
    private static void Same(PriorityQueue<int, int> spied, PriorityQueue<int, int> plain)
    {
        if (!spied.UnorderedItems.SequenceEqual(plain.UnorderedItems))
        {
            throw new InvalidOperationException("heap: розкладка з IComparer інша, ніж без нього");
        }
    }

    private static int IndexOf(PriorityQueue<int, int> queue, int value, int except)
    {
        var nodes = Recorder.Field<(int Element, int Priority)[]>(queue, "_nodes");
        return Enumerable.Range(0, Recorder.Field<int>(queue, "_size")).Single(i => i != except && nodes[i].Element == value);
    }

    private static HeapView Snapshot(PriorityQueue<int, int> queue, int? first = null, int? second = null, int? hole = null, int? moving = null)
    {
        var nodes = Recorder.Field<(int Element, int Priority)[]>(queue, "_nodes");
        int size = Recorder.Field<int>(queue, "_size");
        List<int?> values = Enumerable.Range(0, Numbers.Length).Select(i => i < size && i != hole ? (int?)nodes[i].Element : null).ToList();
        int[]? compare = first is { } a && second is { } b ? [a, b] : null;
        return new HeapView(values, compare, hole, moving);
    }
}
