using System.Reflection;

namespace CollViz;

public sealed record Scene(string Id, string Name, string Layout, List<string> Code, List<Step> Steps);

public sealed record Step(int Line, string Note, List<string> Out, ListView? List, DictView? Dict, HeapView? Heap);

/// <param name="Old">попередній масив на кроці, коли виділено новий</param>
public sealed record ListView(List<string?> Items, int Count, List<string?>? Old);

/// <param name="Buckets">номер запису + 1, як у полі _buckets; 0 — кошик порожній</param>
public sealed record DictView(List<int> Buckets, List<EntryView?> Entries, int? Bucket, List<int>? Probed, int? Found);

public sealed record EntryView(string Key, string Value, uint Hash, int Next);

/// <param name="Compare">два значення, які купа щойно порівняла</param>
/// <param name="Hole">вільна комірка, для якої шукають елемент</param>
/// <param name="Moving">елемент, який ще не записано в масив</param>
public sealed record HeapView(List<int?> Nodes, int[]? Compare, int? Hole, int? Moving);

public sealed class Recorder(string id, string name, string layout, string code)
{
    private readonly List<string> _code = [.. code.ReplaceLineEndings("\n").Split('\n')];
    private readonly List<Step> _steps = [];
    public List<string> Out { get; } = [];

    public void Add(string at, string note, ListView? list = null, DictView? dict = null, HeapView? heap = null, int nth = 1)
    {
        int line = _code.Select((text, index) => (text, index))
            .Where(x => x.text.Contains(at, StringComparison.Ordinal))
            .Select(x => (int?)x.index)
            .ElementAtOrDefault(nth - 1)
            ?? throw new InvalidOperationException($"{id}: немає рядка «{at}» #{nth}");

        _steps.Add(new Step(line, note, [.. Out], list, dict, heap));
    }

    public Scene Check(params string[] expected)
    {
        if (!Out.SequenceEqual(expected))
        {
            throw new InvalidOperationException($"{id}: вивід «{string.Join(" | ", Out)}» не збігається з «{string.Join(" | ", expected)}»");
        }

        return new Scene(id, name, layout, _code, _steps);
    }

    public static T Field<T>(object target, string field)
    {
        FieldInfo info = target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"{target.GetType().Name}: немає поля {field} (інша версія .NET?)");
        return (T)info.GetValue(target)!;
    }
}
