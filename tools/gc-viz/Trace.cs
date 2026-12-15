using System.Runtime.CompilerServices;

namespace GcViz;

public sealed record Scene(string Id, string Name, string Layout, List<string> Code, List<Step> Steps);

public sealed record Step(int Line, string Note, List<RootView> Roots, List<ObjView> Objects, List<string> Out);

/// <param name="Kind">local, static або weak (не утримує об'єкт)</param>
public sealed record RootView(string K, string Name, string Kind, int? To);

/// <param name="Slot">порядковий номер місця в купі (для стрічки пам'яті)</param>
/// <param name="Gen">0, 1, 2 або 3 — купа великих об'єктів (для поколінь)</param>
/// <param name="State">live, new, marked, garbage або freed</param>
public sealed record ObjView(int Id, string Type, string State, List<FieldView>? Fields, int? Size, int? Slot, int? Gen, string? Address);

public sealed record FieldView(string N, int? To);

public sealed class Node
{
    public Node? Next;
}

/// <summary>
/// Тримає тільки слабкі посилання на об'єкти сцени, тож GC поводиться так, ніби трасувальника немає.
/// Досяжність рахується обходом від коренів, а після кожного збирання звіряється з тим, що справді зібрано.
/// </summary>
public sealed class Tracer(string id, string name, string layout, string code)
{
    private sealed class Tracked(WeakReference weak, string type)
    {
        public WeakReference Weak { get; } = weak;
        public string Type { get; } = type;
        public int? Size { get; set; }
        public int? Slot { get; set; }
        public int? Gen { get; set; }
        public string? Address { get; set; }
        public bool Shown { get; set; }
        public bool Gone { get; set; }
    }

    private sealed record Root(string Name, string Kind, Func<object?> Read);

    private readonly List<string> _code = [.. code.ReplaceLineEndings("\n").Split('\n')];
    private readonly List<Tracked> _objects = [];
    private readonly List<Root> _roots = [];
    private readonly List<string> _out = [];
    private readonly List<Step> _steps = [];
    private readonly HashSet<int> _marked = [];

    [MethodImpl(MethodImplOptions.NoInlining)]
    public int Track(object value, string type, int? size = null)
    {
        _objects.Add(new Tracked(new WeakReference(value), type) { Size = size });
        return _objects.Count;
    }

    /// <summary>Локальна або статична змінна. Делегат читає справжню змінну.</summary>
    public void Local(string name, Func<object?> read) => AddRoot(new Root(name, "local", read));

    public void Static(string name, Func<object?> read) => AddRoot(new Root(name, "static", read));

    public void Weak(string name, WeakReference weak) => AddRoot(new Root(name, "weak", () => weak.Target));

    /// <summary>Метод завершився: його змінні більше не корені (і трасувальник їх відпускає).</summary>
    public void Forget(params string[] names) => _roots.RemoveAll(r => names.Contains(r.Name));

    public void Place(int id, int? slot = null, int? gen = null, string? address = null)
    {
        Tracked item = _objects[id - 1];
        item.Slot = slot ?? item.Slot;
        item.Gen = gen ?? item.Gen;
        item.Address = address ?? item.Address;
    }

    public void Print(string line) => _out.Add(line);

    public void Mark(params int[] ids) => _marked.UnionWith(ids);

    public void Unmark() => _marked.Clear();

    /// <summary>Перевірка після GC.Collect: досяжні живі, недосяжні зібрані.</summary>
    public void Verify()
    {
        HashSet<int> reachable = Reachable();

        for (int i = 0; i < _objects.Count; i++)
        {
            bool alive = _objects[i].Weak.IsAlive;

            if (alive != reachable.Contains(i + 1))
            {
                throw new InvalidOperationException($"{id}: об'єкт #{i + 1} {(alive ? "живий, хоч недосяжний" : "зібраний, хоч досяжний")}");
            }
        }

        _marked.Clear();
    }

    public void Step(string at, string note, int nth = 1)
    {
        int line = -1;

        if (at.Length > 0)
        {
            line = _code.Select((text, index) => (text, index))
                .Where(x => x.text.Contains(at, StringComparison.Ordinal))
                .Select(x => (int?)x.index)
                .ElementAtOrDefault(nth - 1)
                ?? throw new InvalidOperationException($"{id}: немає рядка «{at}» #{nth}");
        }

        HashSet<int> reachable = Reachable();
        List<RootView> roots = _roots.Select(r => new RootView(r.Name, r.Name, r.Kind, Find(r.Read))).ToList();
        List<ObjView> objects = [];

        for (int i = 0; i < _objects.Count; i++)
        {
            Tracked item = _objects[i];
            int number = i + 1;

            if (item.Gone)
            {
                continue;
            }

            bool alive = item.Weak.IsAlive;
            string state = !alive ? "freed"
                : !reachable.Contains(number) ? "garbage"
                : _marked.Contains(number) ? "marked"
                : !item.Shown ? "new"
                : "live";

            objects.Add(new ObjView(number, item.Type, state, alive ? Fields(item.Weak) : null, item.Size, item.Slot, item.Gen, item.Address));
            item.Shown = true;
            item.Gone = !alive; // зібраний об'єкт видно лише на кроці збирання
        }

        _steps.Add(new Step(line, note, roots, objects, [.. _out]));
    }

    public Scene Check(params string[] expected)
    {
        if (!_out.SequenceEqual(expected))
        {
            throw new InvalidOperationException($"{id}: вивід «{string.Join(" | ", _out)}» не збігається з «{string.Join(" | ", expected)}»");
        }

        return new Scene(id, name, layout, _code, _steps);
    }

    private void AddRoot(Root root)
    {
        _roots.RemoveAll(r => r.Name == root.Name);
        _roots.Add(root);
    }

    // NoInlining: сильні посилання з цих методів не переживають їх і не заважають наступному GC.Collect

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int? Find(Func<object?> read) => IdOf(read());

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int? IdOf(object? value)
    {
        if (value is null)
        {
            return null;
        }

        int index = _objects.FindIndex(o => ReferenceEquals(o.Weak.Target, value));
        return index >= 0 ? index + 1 : throw new InvalidOperationException($"{id}: невідомий об'єкт {value.GetType().Name}");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private List<FieldView>? Fields(WeakReference weak) => weak.Target switch
    {
        Node node => [new FieldView("Next", IdOf(node.Next))],
        List<Node> list => list.Select((item, i) => new FieldView($"[{i}]", IdOf(item))).ToList(),
        _ => null,
    };

    [MethodImpl(MethodImplOptions.NoInlining)]
    private HashSet<int> Reachable()
    {
        var seen = new HashSet<int>();
        var queue = new Queue<int>(_roots.Where(r => r.Kind != "weak").Select(r => Find(r.Read)).OfType<int>());

        while (queue.TryDequeue(out int number))
        {
            if (!seen.Add(number))
            {
                continue;
            }

            foreach (FieldView field in Fields(_objects[number - 1].Weak) ?? [])
            {
                if (field.To is { } next)
                {
                    queue.Enqueue(next);
                }
            }
        }

        return seen;
    }
}
