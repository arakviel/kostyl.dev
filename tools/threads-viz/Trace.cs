namespace ThreadsViz;

public sealed record Scene(string Id, string Name, string Layout, string Caveat, List<string> Code, List<Step> Steps);

/// <param name="Marks">рядок коду та позначка потоку, який на ньому стоїть</param>
public sealed record Step(List<Mark> Marks, string Note, List<string> Out, List<ThreadView> Threads, List<SharedView> Shared, MachineView? Machine);

public sealed record Mark(int Line, string Who);

/// <param name="State">idle, run, wait або done</param>
public sealed record ThreadView(string Name, string State, string Action, string? Local);

/// <param name="Owner">хто зараз тримає блокування</param>
public sealed record SharedView(string Name, string Value, string? Owner, bool? Changed);

public sealed record MachineView(string Task, List<FieldView> Fields, List<OperationView> Operations);

public sealed record FieldView(string N, string V, bool? C);

public sealed record OperationView(string Name, bool Done);

public sealed class Recorder(string id, string name, string layout, string caveat, string code)
{
    private readonly List<string> _code = [.. code.ReplaceLineEndings("\n").Split('\n')];
    private readonly List<Step> _steps = [];
    public List<string> Out { get; } = [];

    public int Line(string at, int nth = 1) =>
        _code.Select((text, index) => (text, index))
            .Where(x => x.text.Contains(at, StringComparison.Ordinal))
            .Select(x => (int?)x.index)
            .ElementAtOrDefault(nth - 1)
        ?? throw new InvalidOperationException($"{id}: немає рядка «{at}» #{nth}");

    public void Add(string note, List<Mark> marks, List<ThreadView> threads, List<SharedView>? shared = null, MachineView? machine = null) =>
        _steps.Add(new Step(marks, note, [.. Out], threads, shared ?? [], machine));

    public Step? Last => _steps.Count > 0 ? _steps[^1] : null;

    public Scene Done() => new(id, name, layout, caveat, _code, _steps);
}

/// <summary>Справжній потік, який виконує по одному кроку, коли йому дозволяють.</summary>
public sealed class Actor
{
    private readonly SemaphoreSlim _go = new(0);
    private readonly SemaphoreSlim _stopped = new(0);
    private readonly Thread _thread;

    public Actor(string name, Action<Actor> body)
    {
        Name = name;
        _thread = new Thread(() =>
        {
            Pause();
            body(this);
            _stopped.Release();
        })
        { IsBackground = true, Name = name };

        _thread.Start();
        Expect(_stopped.Wait(TimeSpan.FromSeconds(5)), "потік не стартував");
    }

    public string Name { get; }

    /// <summary>Викликається всередині потоку: зупинитися до наступного дозволу.</summary>
    public void Pause()
    {
        _stopped.Release();
        _go.Wait();
    }

    /// <summary>Дозволити один крок. false — потік не дійшов до паузи, бо чекає на блокування.</summary>
    public bool Step()
    {
        _go.Release();
        return _stopped.Wait(TimeSpan.FromMilliseconds(300));
    }

    /// <summary>Дочекатися паузи потоку, який щойно отримав блокування.</summary>
    public void Resumed() => Expect(_stopped.Wait(TimeSpan.FromSeconds(5)), "потік не отримав блокування");

    public bool Blocked => (_thread.ThreadState & ThreadState.WaitSleepJoin) != 0;

    public void Join() => Expect(_thread.Join(TimeSpan.FromSeconds(5)), "потік не завершився");

    private static void Expect(bool condition, string message)
    {
        if (!condition)
        {
            throw new TimeoutException(message);
        }
    }
}
