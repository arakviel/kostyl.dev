using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;

namespace YieldViz;

public sealed record Scene(string Id, string Name, List<string> Code, List<Step> Steps);

/// <param name="Hold">рядок yield return, на якому ітератор стоїть на паузі</param>
/// <param name="Who">caller або iterator: хто зараз виконується</param>
/// <param name="Call">що щойно передано між ними: MoveNext(), true, false, Dispose()</param>
public sealed record Step(int Line, int? Hold, string Note, string Who, string? Call, List<VarView> Caller, ObjectView? Object, List<string> Out, bool? Fly);

public sealed record VarView(string N, string V, bool? C);

public sealed record ObjectView(string Name, string Status, List<VarView> Fields);

/// <summary>
/// Записує крок: змінні викликача з делегатів, а поля кінцевого автомата — відображенням
/// зі справжнього об'єкта, який створив компілятор.
/// </summary>
public sealed partial class Tracer(string id, string name, string code)
{
    private readonly List<string> _code = [.. code.ReplaceLineEndings("\n").Split('\n')];
    private readonly List<(string Name, Func<object?> Read)> _variables = [];
    private readonly List<string> _out = [];
    private readonly List<Step> _steps = [];
    private object? _enumerator;
    private string _objectName = "";
    private string _status = "";
    private int? _hold;

    [GeneratedRegex("^<(?<name>[A-Za-z_]\\w*)>5__\\d+$")]
    private static partial Regex Hoisted();

    public void Variable(string variable, Func<object?> read)
    {
        _variables.RemoveAll(v => v.Name == variable);
        _variables.Add((variable, read));
    }

    public void Forget(string variable) => _variables.RemoveAll(v => v.Name == variable);

    public void Watch(object enumerator, string title)
    {
        _enumerator = enumerator;
        _objectName = title;
        _status = "new";
        _hold = null;
    }

    public void Print(string line) => _out.Add(line);

    /// <summary>MoveNext зі статусом: усередині кроки бачать «виконується».</summary>
    public bool MoveNext(IEnumerator enumerator)
    {
        _status = "running";
        _hold = null;
        bool moved = enumerator.MoveNext();
        _status = moved ? "paused" : "done";

        if (moved)
        {
            int state = (int)Field(enumerator, "<>1__state")!;

            if (state <= 0)
            {
                throw new InvalidOperationException($"{id}: після yield return стан {state}");
            }
        }

        return moved;
    }

    /// <summary>Запам'ятати, на якому рядку ітератор зупинився.</summary>
    public void PausedAt(string at, int nth = 1) => _hold = Find(at, nth);

    public void Done()
    {
        _status = "done";
        _hold = null;
    }

    public void Step(string who, string at, string note, string? call = null, int nth = 1, bool fly = false)
    {
        Step? before = _steps.Count > 0 ? _steps[^1] : null;

        List<VarView> caller = _variables.Select(v =>
        {
            string value = Show(v.Read());
            VarView? old = before?.Caller.FirstOrDefault(c => c.N == v.Name);
            return new VarView(v.Name, value, before is not null && old?.V != value ? true : null);
        }).ToList();

        ObjectView? view = null;

        if (_enumerator is not null)
        {
            var fields = new List<VarView>();

            foreach (FieldInfo field in _enumerator.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
                string? shown = field.Name switch
                {
                    "<>1__state" or "<>2__current" => field.Name,
                    var local when Hoisted().Match(local) is { Success: true } match => match.Groups["name"].Value,
                    // параметри методу стають полями зі своїм іменем; службові копії та сам трасувальник не показуємо
                    var parameter when !parameter.StartsWith('<') && field.FieldType != typeof(Tracer) => parameter,
                    _ => null,
                };

                if (shown is null)
                {
                    continue;
                }

                string value = Show(field.GetValue(_enumerator));
                VarView? old = before?.Object?.Name == _objectName ? before.Object.Fields.FirstOrDefault(f => f.N == shown) : null;
                fields.Add(new VarView(shown, value, old is not null && old.V != value ? true : null));
            }

            // крок усередині методу (зокрема finally під час Dispose) — це «виконується»
            view = new ObjectView(_objectName, who == "iterator" ? "running" : _status, fields.OrderBy(f => f.N switch { "<>1__state" => 0, "<>2__current" => 1, _ => 2 }).ToList());
        }

        _steps.Add(new Step(Find(at, nth), _hold, note, who, call, caller, view, [.. _out], fly ? true : null));
    }

    public Scene Check(params string[] expected)
    {
        if (!_out.SequenceEqual(expected))
        {
            throw new InvalidOperationException($"{id}: вивід «{string.Join(" | ", _out)}» не збігається з «{string.Join(" | ", expected)}»");
        }

        return new Scene(id, name, _code, _steps);
    }

    private static object? Field(object target, string field) =>
        target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(target);

    private int Find(string at, int nth) =>
        _code.Select((text, index) => (text, index))
            .Where(x => x.text.Contains(at, StringComparison.Ordinal))
            .Select(x => (int?)x.index)
            .ElementAtOrDefault(nth - 1)
        ?? throw new InvalidOperationException($"{id}: немає рядка «{at}» #{nth}");

    private static string Show(object? value) => value switch
    {
        null => "null",
        string s => $"\"{s}\"",
        IEnumerable items and ICollection => $"[{string.Join(", ", items.Cast<object?>().Select(Show))}]",
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? "null",
    };
}
