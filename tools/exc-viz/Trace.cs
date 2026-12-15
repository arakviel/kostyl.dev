namespace ExcViz;

public sealed record Scene(string Id, string Name, List<string> Code, List<Step> Steps);

/// <param name="Phase">run, search, unwind або done</param>
/// <param name="At">кадр, біля якого зараз виняток</param>
public sealed record Step(int Line, string Note, string Phase, string? At, string? Error, List<FrameView> Frames, List<string> Out);

public sealed record FrameView(string Id, string Title, bool Gone, List<HandlerView> Handlers);

/// <param name="Mark">ask — перевіряємо, yes — підходить, no — не підходить, run — виконується, done — виконано</param>
public sealed record HandlerView(string Id, string Text, string? Mark);

public sealed class Recorder(string id, string name, string code)
{
    private readonly List<string> _code = [.. code.ReplaceLineEndings("\n").Split('\n')];
    private readonly List<FrameView> _frames = [];
    private readonly List<Step> _steps = [];
    private readonly List<string> _out = [];

    public string Phase { get; set; } = "run";
    public string? At { get; set; }
    public string? Error { get; set; }

    public void Print(string line) => _out.Add(line);

    public void Push(string frame, string title, params (string Id, string Text)[] handlers) =>
        _frames.Add(new FrameView(frame, title, false, handlers.Select(h => new HandlerView(h.Id, h.Text, null)).ToList()));

    public void Pop(string frame) => Change(frame, f => f with { Gone = true });

    public void Clear() => _frames.Clear();

    public void Mark(string frame, string handler, string? mark) =>
        Change(frame, f => f with { Handlers = f.Handlers.Select(h => h.Id == handler ? h with { Mark = mark } : h).ToList() });

    public void Step(string at, string note, int nth = 1)
    {
        int line = _code.Select((text, index) => (text, index))
            .Where(x => x.text.Contains(at, StringComparison.Ordinal))
            .Select(x => (int?)x.index)
            .ElementAtOrDefault(nth - 1)
            ?? throw new InvalidOperationException($"{id}: немає рядка «{at}» #{nth}");

        _steps.Add(new Step(line, note, Phase, At, Error, [.. _frames], [.. _out]));
    }

    public Scene Check(params string[] expected)
    {
        if (!_out.SequenceEqual(expected))
        {
            throw new InvalidOperationException($"{id}: вивід «{string.Join(" | ", _out)}» не збігається з «{string.Join(" | ", expected)}»");
        }

        return new Scene(id, name, _code, _steps);
    }

    private void Change(string frame, Func<FrameView, FrameView> change)
    {
        int i = _frames.FindIndex(f => f.Id == frame);
        _frames[i] = change(_frames[i]);
    }
}
