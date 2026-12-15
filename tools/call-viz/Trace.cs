namespace CallViz;

public sealed record Scene(string Id, string Name, string Layout, List<string> Code, List<Step> Steps);

public sealed record Step(int Line, string Note, List<string> Out, DelegateView? Delegates, DispatchView? Dispatch);

/// <param name="Variables">змінна та номер об'єкта делегата, на який вона посилається (0 — null)</param>
/// <param name="Current">номер об'єкта та позиція методу, який зараз виконується</param>
public sealed record DelegateView(List<VariableView> Variables, List<DelegateObject> Objects, int[]? Current, List<int>? Failed);

public sealed record VariableView(string Name, int Target);

public sealed record DelegateObject(int Id, List<string> Methods);

/// <param name="Stage">compile — компілятор дивиться на тип змінної, run — runtime на тип об'єкта, done — метод вибрано</param>
public sealed record DispatchView(string? Variable, string? Static, List<TypeView> Types, string? Object, string? Slot, string? Target, string? Stage, string? Result);

public sealed record TypeView(string Name, string? Base, List<SlotView> Slots, List<SlotView> Plain);

/// <param name="Id">метод, з якого слот почався, наприклад Person.Role</param>
/// <param name="Impl">реалізація, що лежить у слоті цього типу</param>
public sealed record SlotView(string Id, string Impl, string Returns);

public sealed class Recorder(string id, string name, string layout, string code)
{
    private readonly List<string> _code = [.. code.ReplaceLineEndings("\n").Split('\n')];
    private readonly List<Step> _steps = [];
    public List<string> Out { get; } = [];

    public void Add(string at, string note, DelegateView? delegates = null, DispatchView? dispatch = null, int nth = 1)
    {
        int line = _code.Select((text, index) => (text, index))
            .Where(x => x.text.Contains(at, StringComparison.Ordinal))
            .Select(x => (int?)x.index)
            .ElementAtOrDefault(nth - 1)
            ?? throw new InvalidOperationException($"{id}: немає рядка «{at}» #{nth}");

        _steps.Add(new Step(line, note, [.. Out], delegates, dispatch));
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
