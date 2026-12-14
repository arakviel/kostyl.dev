using System.Collections;
using System.Globalization;
using System.Text;

namespace MemViz;

public sealed record Scene(string Id, string Name, List<string> Code, List<Step> Steps);

public sealed record Step(int Line, string Note, List<FrameView> Frames, List<ObjView> Heap, List<string> Out, List<string[]>? Fly);

public sealed record FrameView(string Id, string Name, List<CellView> Cells);

/// <param name="K">ключ комірки</param>
/// <param name="N">ім'я змінної</param>
/// <param name="V">значення, якщо комірка тримає саме значення</param>
/// <param name="R">номер об'єкта в купі, якщо комірка тримає посилання</param>
/// <param name="T">ключ місця, іншим іменем якого є комірка (ref, out)</param>
public sealed record CellView(string K, string N, string? V, int? R, string? T, string? To, bool? C, bool? Ret);

public sealed record ObjView(int Id, string Type, string? Size, string? Text, List<ItemView>? Items, bool? Dead, bool? C, bool? New);

public sealed record ItemView(string V, bool? C);

/// <summary>Комірка в кадрі: знає, як прочитати свій поточний вміст зі справжньої змінної.</summary>
public sealed class Cell(string key, string name)
{
    internal string Key { get; } = key;
    internal string Name { get; } = name;
    internal Func<string>? Value { get; init; }
    internal Func<object?>? Reference { get; init; }
    internal string? Target { get; init; }
    internal string? TargetName { get; init; }
    internal bool IsReturn { get; init; }
}

public sealed class Frame(Mem mem, string id, string name) : IDisposable
{
    internal string Id { get; } = id;
    internal string Name { get; } = name;
    internal List<Cell> Cells { get; } = [];

    /// <summary>Змінна значущого типу: значення лежить у самій комірці.</summary>
    public Cell Val<T>(string name, Func<T> read) where T : struct =>
        Add(new Cell(Key(name), name) { Value = () => Mem.Show(read()) });

    /// <summary>Змінна посилального типу: у комірці посилання на об'єкт у купі.</summary>
    public Cell Obj<T>(string name, Func<T> read) where T : class? =>
        Add(new Cell(Key(name), name) { Reference = () => read() });

    /// <summary>Комірка, значення якої ще не присвоєно.</summary>
    public Cell Empty(string name) => Add(new Cell(Key(name), name) { Value = () => "?" });

    /// <summary>ref або out: інше ім'я змінної викликача. <paramref name="same"/> — результат Unsafe.AreSame.</summary>
    public Cell Alias(string name, Cell target, bool same) =>
        same
            ? Add(new Cell(Key(name), name) { Target = target.Key, TargetName = target.Name })
            : throw new InvalidOperationException($"{name} не є іншим іменем {target.Name}");

    /// <summary>ref на елемент масиву.</summary>
    public Cell AliasItem(string name, Array array, int index, bool same, bool isReturn = false) =>
        same
            ? Add(new Cell(Key(name), name)
            {
                Target = $"o{mem.IdOf(array)}.{index}",
                TargetName = $"#{mem.IdOf(array)}[{index}]",
                IsReturn = isReturn,
            })
            : throw new InvalidOperationException($"{name} не є іншим іменем елемента {index}");

    /// <summary>Значення, яке метод віддає викликачеві.</summary>
    public Cell Returns<T>(T value) where T : struct
    {
        string shown = Mem.Show(value);
        return Add(new Cell(Key("повертає"), "повертає") { Value = () => shown, IsReturn = true });
    }

    public void Dispose() => mem.Pop(this);

    private string Key(string name) => $"{Id}.{name}";

    private Cell Add(Cell cell)
    {
        int at = Cells.FindIndex(c => c.Key == cell.Key);

        if (at < 0)
        {
            Cells.Add(cell);
        }
        else
        {
            Cells[at] = cell;
        }

        return cell;
    }
}

/// <summary>
/// Записує стек і купу після кожного кроку. Значення й посилання читаються зі справжніх змінних,
/// тож спільність об'єктів — це ReferenceEquals, а не припущення автора сцени.
/// </summary>
public sealed class Mem
{
    private readonly string _id;
    private readonly string _name;
    private readonly List<string> _code;
    private readonly List<Frame> _stack = [];
    private readonly Dictionary<object, int> _ids = new(ReferenceEqualityComparer.Instance);
    private readonly List<object> _objects = [];
    private readonly Dictionary<int, string> _sizes = [];
    private readonly List<string> _out = [];
    private readonly List<string[]> _fly = [];
    private readonly List<Step> _steps = [];
    private int _frames;

    public Mem(string id, string name, string code)
    {
        _id = id;
        _name = name;
        _code = [.. code.ReplaceLineEndings("\n").Split('\n')];
    }

    public static string Show<T>(T value) => value switch
    {
        bool b => b ? "True" : "False",
        char c => $"'{c}'",
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => value?.ToString() ?? "null",
    };

    public Frame Call(string name)
    {
        var frame = new Frame(this, $"f{++_frames}", name);
        _stack.Add(frame);
        return frame;
    }

    internal void Pop(Frame frame)
    {
        if (_stack[^1] != frame)
        {
            throw new InvalidOperationException($"Знімається не верхній кадр: {frame.Name}");
        }

        _stack.RemoveAt(_stack.Count - 1);
    }

    /// <summary>Копія їде з однієї комірки в іншу (аргумент, присвоєння, результат).</summary>
    public void Copy(Cell from, Cell to) => _fly.Add([from.Key, to.Key]);

    /// <summary>Виміряний розмір об'єкта в купі.</summary>
    public void Size(object value, long bytes) => _sizes[IdOf(value)] = $"{bytes} Б";

    public void Print(string line) => _out.Add(line);

    internal int IdOf(object value)
    {
        if (!_ids.TryGetValue(value, out int id))
        {
            _objects.Add(value);
            _ids[value] = id = _objects.Count;
        }

        return id;
    }

    /// <summary>Знімок після виконання рядка, що містить <paramref name="at"/> (nth — котрий такий рядок).</summary>
    public void Step(string at, string note, int nth = 1)
    {
        int line = -1;

        if (at.Length > 0)
        {
            line = _code.Select((text, index) => (text, index))
                .Where(x => x.text.Contains(at, StringComparison.Ordinal))
                .Select(x => (int?)x.index)
                .ElementAtOrDefault(nth - 1)
                ?? throw new InvalidOperationException($"{_id}: немає рядка «{at}» #{nth}");
        }

        Step? before = _steps.Count > 0 ? _steps[^1] : null;
        var oldCells = before?.Frames.SelectMany(f => f.Cells).ToDictionary(c => c.K) ?? [];
        var oldObjects = before?.Heap.ToDictionary(o => o.Id) ?? [];
        var reachable = new HashSet<int>();

        List<FrameView> frames = _stack.Select(frame => new FrameView(frame.Id, frame.Name, frame.Cells.Select(cell =>
        {
            string? value = cell.Value?.Invoke();
            int? reference = null;

            if (cell.Reference is not null)
            {
                if (cell.Reference() is { } target)
                {
                    reference = IdOf(target);
                    reachable.Add(reference.Value);
                }
                else
                {
                    value = "null";
                }
            }

            if (cell.Target is { } alias && alias.StartsWith('o'))
            {
                reachable.Add(int.Parse(alias[1..alias.IndexOf('.')], CultureInfo.InvariantCulture));
            }

            bool changed = before is not null &&
                (!oldCells.TryGetValue(cell.Key, out CellView? old) || old.V != value || old.R != reference || old.T != cell.Target);

            return new CellView(cell.Key, cell.Name, value, reference, cell.Target, cell.TargetName,
                changed ? true : null, cell.IsReturn ? true : null);
        }).ToList())).ToList();

        List<ObjView> heap = _objects.Select((value, index) =>
        {
            int id = index + 1;
            oldObjects.TryGetValue(id, out ObjView? old);
            (string type, string? text, List<string>? items) = Describe(value);

            List<ItemView>? views = items?.Select((item, i) =>
                new ItemView(item, old?.Items is { } o && (i >= o.Count || o[i].V != item) ? true : null)).ToList();

            return new ObjView(id, type, _sizes.GetValueOrDefault(id), text, views,
                reachable.Contains(id) ? null : true,
                old is not null && old.Text != text ? true : null,
                before is not null && old is null ? true : null);
        }).ToList();

        _steps.Add(new Step(line, note, frames, heap, [.. _out], _fly.Count > 0 ? [.. _fly] : null));
        _fly.Clear();
    }

    private static (string Type, string? Text, List<string>? Items) Describe(object value) => value switch
    {
        string s => ("string", $"\"{s}\"", null),
        StringBuilder sb => ("StringBuilder", $"\"{sb}\"", null),
        Array array => ($"{Alias(array.GetType().GetElementType()!)}[]", null, array.Cast<object>().Select(x => Show(x)).ToList()),
        _ when value.GetType().IsValueType => ($"boxed {Alias(value.GetType())}", Show(value), null),
        _ => (value.GetType().Name, value.ToString(), null),
    };

    private static string Alias(Type type) => Type.GetTypeCode(type) switch
    {
        TypeCode.Int32 => "int",
        TypeCode.Int64 => "long",
        TypeCode.Double => "double",
        TypeCode.Boolean => "bool",
        TypeCode.Char => "char",
        TypeCode.String => "string",
        _ => type.Name,
    };

    /// <summary>Вивід сцени має збігатися з виводом програми в лекції.</summary>
    public Scene Check(params string[] expected)
    {
        if (!_out.SequenceEqual(expected))
        {
            throw new InvalidOperationException(
                $"{_id}: вивід «{string.Join(" | ", _out)}» не збігається з «{string.Join(" | ", expected)}»");
        }

        return new Scene(_id, _name, _code, _steps);
    }
}
