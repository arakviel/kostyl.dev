// Запис одного виконання запиту LINQ у кроки для компонента ::linq-viz.
// Читання джерела, виклики лямбд і результати — справжні; те, що оператор
// тримає в пам'яті (буфер, множина, групи), відтворюється з цих подій.
using System.Globalization;
using System.Text.Json.Serialization;

namespace LinqViz;

public sealed class Token
{
    public int Id { get; init; }
    public string Label { get; set; } = "";
    public string Sub { get; set; } = "";

    // "" — елемента на сцені немає; "op0", "mem", "out"
    public string Zone { get; set; } = "";
    public string Row { get; set; } = "";

    // "", "hot", "ok", "no"
    public string State { get; set; } = "";
    public object? Value { get; set; }
    public int Source { get; init; } = -1;
    public int Index { get; init; } = -1;
}

public sealed record CallInfo(int Op, string Text, string Res, bool? Ok);

public sealed record Step(
    string Note,
    int Op,
    CallInfo? Call,
    object[][] Tokens,
    string[][] Slots,
    string[][] Chips,
    string? Value,
    string? Row);

public sealed record OpInfo(string Name, string? Arg);

public sealed record SourceInfo(string Name, List<string> Items);

public sealed class Scene
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public List<object[]> Code { get; } = [];
    public List<SourceInfo> Sources { get; } = [];
    public List<OpInfo> Ops { get; } = [];
    public string? Mem { get; set; }
    public List<string> MemRows { get; } = [];
    public string Out { get; set; } = "результат";
    public List<string> OutRows { get; } = [];

    // звідки з'являється кожен елемент: [id, "s0-2" або "op0"]
    public List<object[]> Origins { get; } = [];
    public List<Step> Steps { get; } = [];

    [JsonIgnore]
    public List<string> Results { get; } = [];
}

public sealed class Trace
{
    public Scene Scene { get; } = new();

    private readonly List<Token> _tokens = [];
    private readonly List<string[]> _slots = [];
    private readonly List<(string Row, string Label)> _chips = [];
    private Token? _current;
    private int _nextId;

    // куди потрапляє щойно прочитаний елемент: "op0", "mem" або "out"
    public Func<int, string> PullTo { get; set; } = _ => "op0";

    // що означає елемент, який лишився на операторі: відкинутий чи врахований
    public bool UnclaimedIsRejected { get; set; } = true;

    // пояснення під час читання замість стандартного
    public Func<Token, string?>? PullNote { get; set; }

    // Zip і SequenceEqual тримають на операторі по елементу з кожного джерела
    public bool Pairs { get; set; }

    // реакція на читання: оновити пам'ять, накопичувач тощо
    public Action<Token>? AfterPull { get; set; }

    // відбувається перед першим результатом (сортування буфера)
    public Action? BeforeFirstOut { get; set; }

    public Trace(string id, string name)
    {
        Scene.Id = id;
        Scene.Name = name;
    }

    // ---- опис сцени ----------------------------------------------------------

    public Trace From(string source)
    {
        Scene.Code.Add([source, -1]);
        return this;
    }

    // card — коротший підпис на картці оператора, коли аргументи довгі
    public Trace Then(string name, string argument = "", string? card = null)
    {
        int op = Scene.Ops.Count;
        Scene.Ops.Add(new OpInfo(name, card ?? argument));
        Scene.Code.Add([$".{name}({argument})", op]);
        return this;
    }

    // оператор без запису через крапку: Enumerable.Range(1, 5)
    public Trace Static(string name, string argument)
    {
        Scene.Ops.Add(new OpInfo(name, argument));
        Scene.Code.Add([$"Enumerable.{name}({argument})", 0]);
        return this;
    }

    public Trace Memory(string title, params string[] rows)
    {
        Scene.Mem = title;
        Scene.MemRows.AddRange(rows);
        return this;
    }

    public Trace Output(string title)
    {
        Scene.Out = title;
        return this;
    }

    public string OpName(int op) => op >= 0 && op < Scene.Ops.Count ? Scene.Ops[op].Name : "запит";

    // ---- кроки ---------------------------------------------------------------

    public void Add(string note, int op = 0, CallInfo? call = null, string? value = null, string? row = null)
    {
        var tokens = _tokens
            .Where(t => t.Zone.Length > 0)
            .Select(t => new object[] { t.Id, t.Zone, t.Row, t.Label, t.Sub, t.State })
            .ToArray();

        Scene.Steps.Add(new Step(
            note,
            op,
            call,
            tokens,
            _slots.Select(s => s.ToArray()).ToArray(),
            _chips.Select(c => new[] { c.Row, c.Label }).ToArray(),
            value,
            row));
    }

    public void Start(string note = "Запит створено, джерело ще не читалося.") => Add(note, -1);

    // ---- пам'ять -------------------------------------------------------------

    public void Chip(string label, string row = "") => _chips.Add((row, label));

    public bool HasChip(string label) => _chips.Any(c => c.Label == label);

    public void DropChip(string label) => _chips.RemoveAll(c => c.Label == label);

    public void SetChip(string label, string row = "")
    {
        int at = _chips.FindIndex(c => c.Row == row);

        if (at < 0)
        {
            _chips.Add((row, label));
        }
        else
        {
            _chips[at] = (row, label);
        }
    }

    public void MemRow(string key)
    {
        if (!Scene.MemRows.Contains(key))
        {
            Scene.MemRows.Add(key);
        }
    }

    public void OutRow(string key)
    {
        if (!Scene.OutRows.Contains(key))
        {
            Scene.OutRows.Add(key);
        }
    }

    // ---- елементи ------------------------------------------------------------

    public Token? Current => _current;

    public List<Token> InZone(string zone) => _tokens.Where(t => t.Zone == zone).ToList();

    public Token? TryFind(object? value)
    {
        return Match(t => ReferenceEquals(t.Value, value)) ?? Match(t => Equals(t.Value, value));

        Token? Match(Func<Token, bool> same) =>
            _current is { Zone.Length: > 0 } && _current.Zone != "out" && same(_current)
                ? _current
                : _tokens.FirstOrDefault(t => (t.Zone == "mem" || t.Zone.StartsWith("op")) && same(t));
    }

    public Token Find(object? value) =>
        TryFind(value) ?? throw new InvalidOperationException($"{Scene.Id}: немає елемента для {value}");

    public Token Spawn(string label, object? value, string zone, string origin, string sub = "")
    {
        var token = new Token { Id = _nextId++, Label = label, Sub = sub, Zone = zone, Value = value };
        _tokens.Add(token);
        Scene.Origins.Add([token.Id, origin]);
        return token;
    }

    private void Slot(Token token, string state)
    {
        if (token.Source >= 0)
        {
            _slots[token.Source][token.Index] = state;
        }
    }

    public void Remove(Token token, string slotState)
    {
        token.Zone = "";
        Slot(token, slotState);

        if (ReferenceEquals(_current, token))
        {
            _current = null;
        }
    }

    private string Verdict(Token token) =>
        token.State == "ok" ? "ok" : token.State == "no" || UnclaimedIsRejected ? "no" : "used";

    // прибирає з операторів елементи, які лишилися після попереднього кроку
    public void Release()
    {
        foreach (Token token in _tokens.Where(t => t.Zone.StartsWith("op")).ToList())
        {
            Remove(token, Verdict(token));
        }
    }

    public void Highlight(Token token)
    {
        foreach (Token other in _tokens.Where(t => t.State == "hot"))
        {
            other.State = "";
        }

        token.State = "hot";
    }

    public void Change(Token token, int op, object? value, string label, string call, string? note = null)
    {
        Move(token, $"op{op}");
        Highlight(token);
        token.Label = label;
        token.Sub = "";
        token.Value = value;
        Add(note ?? $"{call} → {label}", op, new CallInfo(op, call, label, null));
    }

    // елемент зі свого місця в джерелі переходить у пам'ять, на оператор чи в результат
    public void Move(Token token, string zone, string row = "", string state = "")
    {
        token.Zone = zone;
        token.Row = row;
        token.State = state;

        if (zone == "out")
        {
            Slot(token, "ok");
        }

        if (zone.StartsWith("op"))
        {
            _current = token;
        }
        else if (ReferenceEquals(_current, token))
        {
            _current = null;
        }
    }

    public void Reorder<T>(IEnumerable<T> order)
    {
        List<Token> buffer = InZone("mem");
        buffer.ForEach(t => _tokens.Remove(t));

        foreach (T item in order)
        {
            Token token = buffer.First(t => Equals(t.Value, item));
            buffer.Remove(token);
            _tokens.Add(token);
        }

        _tokens.AddRange(buffer);
    }

    // ---- джерело -------------------------------------------------------------

    public IEnumerable<T> Source<T>(string name, IReadOnlyList<T> items, Func<T, string>? show = null)
    {
        show ??= item => Text(item);
        int src = Scene.Sources.Count;
        Scene.Sources.Add(new SourceInfo(name, items.Select(show).ToList()));
        _slots.Add(items.Select(_ => "wait").ToArray());

        return Iterate();

        IEnumerable<T> Iterate()
        {
            for (int i = 0; i < items.Count; i++)
            {
                Pull(src, i, items[i], show(items[i]));
                yield return items[i];
            }
        }
    }

    private void Pull(int src, int index, object? value, string label)
    {
        string zone = PullTo(src);

        if (zone.StartsWith("op") && (!Pairs || src == 0))
        {
            Release();
        }

        foreach (Token other in _tokens.Where(t => t.State == "hot"))
        {
            other.State = "";
        }

        var token = new Token
        {
            Id = _nextId++,
            Label = label,
            Zone = zone,
            Value = value,
            Source = src,
            Index = index,
            State = "hot",
        };
        _tokens.Add(token);
        Scene.Origins.Add([token.Id, $"s{src}-{index}"]);
        _slots[src][index] = zone == "out" ? "ok" : "taken";

        if (zone.StartsWith("op"))
        {
            _current = token;
        }

        int op = zone.StartsWith("op") ? int.Parse(zone[2..]) : 0;
        string from = Scene.Sources.Count > 1 ? $" з {Scene.Sources[src].Name}" : "";
        Add(PullNote?.Invoke(token) ?? $"{OpName(0)} читає{from}: {label}", op);
        AfterPull?.Invoke(token);
    }

    // ---- лямбди --------------------------------------------------------------

    public void Judge(Token token, int op, string expression, bool result, bool keeps, string? note = null)
    {
        token.State = keeps ? "ok" : "no";
        string verdict = result ? "true" : "false";
        Add(note ?? $"{expression} → {verdict}", op, new CallInfo(op, expression, verdict, keeps));
    }

    public Func<T, bool> Test<T>(int op, Func<T, bool> predicate, Func<T, string> expression, bool dropWhenTrue = false) =>
        value =>
        {
            bool result = predicate(value);
            Token token = Find(value);

            if (token.Zone != "mem")
            {
                Move(token, $"op{op}");
            }

            Judge(token, op, expression(value), result, result != dropWhenTrue);
            return result;
        };

    public Func<T, TResult> Map<T, TResult>(int op, Func<T, TResult> selector, Func<T, string> expression, Func<TResult, string>? show = null) =>
        value =>
        {
            BeforeOut();
            TResult result = selector(value);
            Change(Find(value), op, result, show is null ? Text(result) : show(result), expression(value));
            return result;
        };

    // ---- результат -----------------------------------------------------------

    public void BeforeOut()
    {
        Action? hook = BeforeFirstOut;
        BeforeFirstOut = null;
        hook?.Invoke();
    }

    // переносить у результат елемент, що дорівнює значенню
    public void Emit(object? value, string? note = null, int op = -1, string row = "")
    {
        BeforeOut();
        Token token = Find(value);
        Move(token, "out", row, "ok");
        Scene.Results.Add(token.Label);
        Add(note ?? $"{token.Label} — у результаті", op < 0 ? Math.Max(0, Scene.Ops.Count - 1) : op, row: row);
    }

    // новий елемент, якого не було в джерелі: пара, група, згенероване значення
    public void Produce(string label, object? value, string? note = null, int op = 0, string row = "")
    {
        BeforeOut();
        Token token = Spawn(label, value, "out", $"op{op}");
        token.Row = row;
        token.State = "ok";
        Scene.Results.Add(label);
        Add(note ?? $"{label} — у результаті", op, row: row);
    }

    public void Results<T>(IEnumerable<T> query, Func<T, string?>? note = null)
    {
        foreach (T item in query)
        {
            Emit(item, note?.Invoke(item));
        }
    }

    // джерело, яке саме створює значення: Range, Repeat, Sequence
    public IEnumerable<T> Generated<T>(IEnumerable<T> inner, int op = 0)
    {
        foreach (T item in inner)
        {
            Release();
            string label = Text(item);
            _current = Spawn(label, item, $"op{op}", $"op{op}");
            Highlight(_current);
            Add($"{OpName(op)} створює {label}", op);
            yield return item;
        }
    }

    // звіряє показане з тим, що дає той самий запит без запису
    public Scene Check<T>(IEnumerable<T> expected, Func<T, string>? show = null) =>
        Check(string.Join(" | ", expected.Select(show ?? (item => Text(item)))));

    public Scene Check(string expected)
    {
        // кроки, записані до реєстрації джерела, отримують його ще не прочитаним
        for (int i = 0; i < Scene.Steps.Count; i++)
        {
            Step step = Scene.Steps[i];
            var missing = Scene.Sources.Skip(step.Slots.Length).Select(s => s.Items.Select(_ => "wait").ToArray());
            Scene.Steps[i] = step with { Slots = [.. step.Slots, .. missing] };
        }

        string actual = string.Join(" | ", Scene.Results);

        return actual == expected
            ? Scene
            : throw new InvalidOperationException($"{Scene.Id}: показано «{actual}», а має бути «{expected}»");
    }

    public void Finish(string note, bool clearMemory = false, string? value = null)
    {
        foreach (Token token in _tokens.Where(t => t.Zone.StartsWith("op") || (clearMemory && t.Zone == "mem")).ToList())
        {
            Remove(token, Verdict(token));
        }

        foreach (Token token in _tokens.Where(t => t.State == "hot"))
        {
            token.State = "";
        }

        if (value is not null)
        {
            Scene.Results.Add(value);
        }

        Add(note, -1, value: value);
    }

    public static string Text(object? value) => value switch
    {
        null => "null",
        bool flag => flag ? "True" : "False",
        string text => text,
        double number => number.ToString(CultureInfo.InvariantCulture),
        decimal number => number.ToString(CultureInfo.InvariantCulture),
        _ => value.ToString() ?? "",
    };
}
