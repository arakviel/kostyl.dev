namespace WebViz;

public sealed record Scene(string Id, string Name, string Layout, List<string> Code, List<Step> Steps);

public sealed record Step(int Line, string Note, List<string> Out, PipelineView? Pipeline, DiView? Di);

/// <param name="Direction">in — запит іде вниз, out — відповідь повертається</param>
public sealed record PipelineView(string Request, List<LayerView> Layers, string? At, string? Direction, int? Status);

/// <param name="State">idle, run, wait, done, skipped або failed</param>
public sealed record LayerView(string Id, string Title, string State);

public sealed record DiView(List<BoxView> Boxes, string? Got, bool? Fresh);

/// <param name="State">none — ще не створений, open, closed</param>
public sealed record BoxView(string Id, string Title, string State, List<ItemView> Items);

public sealed record ItemView(string Id, string Lifetime, string? Holds, bool Disposed);

public sealed class Recorder(string id, string name, string layout, string code)
{
    private readonly List<string> _code = [.. code.ReplaceLineEndings("\n").Split('\n')];
    private readonly List<Step> _steps = [];
    public List<string> Out { get; } = [];

    public void Add(string at, string note, PipelineView? pipeline = null, DiView? di = null, int nth = 1)
    {
        int line = _code.Select((text, index) => (text, index))
            .Where(x => x.text.Contains(at, StringComparison.Ordinal))
            .Select(x => (int?)x.index)
            .ElementAtOrDefault(nth - 1)
            ?? throw new InvalidOperationException($"{id}: немає рядка «{at}» #{nth}");

        _steps.Add(new Step(line, note, [.. Out], pipeline, di));
    }

    public Scene Check(params string[] expected)
    {
        if (!Out.SequenceEqual(expected))
        {
            throw new InvalidOperationException($"{id}: вивід «{string.Join(" | ", Out)}» не збігається з «{string.Join(" | ", expected)}»");
        }

        return new Scene(id, name, layout, _code, _steps);
    }
}
