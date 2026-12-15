namespace QueueViz;

public sealed record Scene(string Id, string Name, string Layout, string Caveat, List<string> Code, List<Step> Steps);

public sealed record Step(int Line, string Note, List<string> Out, ChannelView? Channel, PoolView? Pool);

/// <param name="Producer">writing, waiting або done</param>
public sealed record ChannelView(int Capacity, List<int> Items, string Producer, int? Value, int? Consuming, List<int>? Dropped);

/// <param name="From">звідки щойно взято задачу: global, own або steal</param>
public sealed record PoolView(List<string> Global, List<WorkerView> Workers, string? From, int? By);

public sealed record WorkerView(string Name, List<string> Local, string? Running, string State);

public sealed class Recorder(string id, string name, string layout, string caveat, string code)
{
    private readonly List<string> _code = [.. code.ReplaceLineEndings("\n").Split('\n')];
    private readonly List<Step> _steps = [];
    public List<string> Out { get; } = [];

    public void Add(string at, string note, ChannelView? channel = null, PoolView? pool = null, int nth = 1)
    {
        int line = _code.Select((text, index) => (text, index))
            .Where(x => x.text.Contains(at, StringComparison.Ordinal))
            .Select(x => (int?)x.index)
            .ElementAtOrDefault(nth - 1)
            ?? throw new InvalidOperationException($"{id}: немає рядка «{at}» #{nth}");

        _steps.Add(new Step(line, note, [.. Out], channel, pool));
    }

    public Scene Done() => new(id, name, layout, caveat, _code, _steps);
}
