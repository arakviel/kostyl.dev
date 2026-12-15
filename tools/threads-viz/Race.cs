// Потоки справжні; лише порядок їхніх кроків задає режисер, щоб сценарій відтворювався.
namespace ThreadsViz;

public static class Race
{
    private const string Fixed = "Один із можливих порядків, заданий навмисно. Без синхронізації планувальник щоразу чергує потоки по-своєму.";

    private const string RaceCode = """
        int counter = 0;

        var a = new Thread(Increment);
        var b = new Thread(Increment);
        a.Start(); b.Start();
        a.Join();  b.Join();

        Console.WriteLine(counter);

        void Increment()            // це й робить counter++
        {
            int copy = counter;     // прочитати
            copy = copy + 1;        // додати
            counter = copy;         // записати
        }
        """;

    private const string LockCode = """
        int counter = 0;
        Lock gate = new();

        var a = new Thread(Increment);
        var b = new Thread(Increment);
        a.Start(); b.Start();
        a.Join();  b.Join();

        Console.WriteLine(counter);

        void Increment()
        {
            lock (gate)
            {
                int copy = counter;     // прочитати
                copy = copy + 1;        // додати
                counter = copy;         // записати
            }
        }
        """;

    /// <summary>Те, що бачить сцена: два потоки та спільні дані.</summary>
    private sealed class Board(Recorder r)
    {
        public Dictionary<string, (string State, string Action, string? Local, int? Line)> Threads { get; } = new()
        {
            ["A"] = ("idle", "ще не почав", null, null),
            ["B"] = ("idle", "ще не почав", null, null),
        };

        public List<(string Name, Func<string> Value, Func<string?> Owner)> Shared { get; } = [];

        public void Set(string who, string state, string action, string? local, int? line) => Threads[who] = (state, action, local, line);

        public void Snap(string note, params Mark[] extra)
        {
            List<SharedView> shared = Shared.Select(s =>
            {
                string value = s.Value();
                string? before = r.Last?.Shared.FirstOrDefault(x => x.Name == s.Name)?.Value;
                return new SharedView(s.Name, value, s.Owner(), before is not null && before != value ? true : null);
            }).ToList();

            r.Add(note,
                [.. extra, .. Threads.Where(t => t.Value.Line is not null).Select(t => new Mark(t.Value.Line!.Value, t.Key))],
                Threads.Select(t => new ThreadView($"Потік {t.Key}", t.Value.State, t.Value.Action, t.Value.Local)).ToList(),
                shared);
        }
    }

    public static Scene LostUpdate()
    {
        var r = new Recorder("lost", "Загублене оновлення", "threads", Fixed, RaceCode);
        var board = new Board(r);
        int counter = 0;
        var copies = new Dictionary<string, int>();
        board.Shared.Add(("counter", () => counter.ToString(), () => null));

        void Increment(Actor actor)
        {
            int copy = counter;
            copies[actor.Name] = copy;
            actor.Pause();
            copy = copy + 1;
            copies[actor.Name] = copy;
            actor.Pause();
            counter = copy;
        }

        var a = new Actor("A", Increment);
        var b = new Actor("B", Increment);
        board.Snap("Обидва потоки виконують той самий метод. Спільна лише змінна counter, а copy у кожного своя.", new Mark(r.Line("int counter"), ""));

        void Advance(Actor actor, string at, string action, string note, string state = "run")
        {
            if (!actor.Step())
            {
                throw new InvalidOperationException($"lost: потік {actor.Name} не мав чекати");
            }

            board.Set(actor.Name, state, action, $"copy = {copies[actor.Name]}", r.Line(at));
            board.Snap(note);
        }

        Advance(a, "int copy = counter", "прочитав", "A прочитав counter: у його copy нуль.");
        Advance(b, "int copy = counter", "прочитав", "Планувальник переключився. B читає той самий нуль.");
        Advance(a, "copy = copy + 1", "додав", "A додає одиницю у своїй копії. Спільна змінна ще не змінилася.");
        Advance(b, "copy = copy + 1", "додав", "B теж рахує від нуля.");
        Advance(a, "counter = copy", "записав", "A записує 1.", "done");
        Advance(b, "counter = copy", "записав", "B записує 1 поверх: результат роботи A загублено.", "done");

        a.Join();
        b.Join();

        if (counter != 1)
        {
            throw new InvalidOperationException($"lost: counter = {counter}");
        }

        r.Out.Add(counter.ToString());
        board.Snap("Два виклики counter++, а результат 1.", new Mark(r.Line("Console.WriteLine"), ""));
        return r.Done();
    }

    public static Scene WithLock()
    {
        var r = new Recorder("lock", "Те саме з lock", "threads", Fixed, LockCode);
        var board = new Board(r);
        int counter = 0;
        Lock gate = new();
        string? owner = null;
        var copies = new Dictionary<string, int>();
        board.Shared.Add(("counter", () => counter.ToString(), () => null));
        board.Shared.Add(("gate", () => owner is null ? "вільний" : "зайнятий", () => owner));

        void Increment(Actor actor)
        {
            lock (gate)
            {
                owner = $"Потік {actor.Name}";
                actor.Pause();
                int copy = counter;
                copies[actor.Name] = copy;
                actor.Pause();
                copy = copy + 1;
                copies[actor.Name] = copy;
                actor.Pause();
                counter = copy;
                owner = null;
            }
        }

        var a = new Actor("A", Increment);
        var b = new Actor("B", Increment);
        board.Snap("Ті самі три кроки, але всередині lock (gate).", new Mark(r.Line("Lock gate"), ""));

        void Expect(bool condition)
        {
            if (!condition)
            {
                throw new InvalidOperationException("lock: потоки повелися інакше, ніж показує анімація");
            }
        }

        Expect(a.Step());
        board.Set("A", "run", "увійшов у lock", null, r.Line("lock (gate)"));
        board.Snap("A заходить першим і забирає gate.");

        Expect(!b.Step() && b.Blocked);
        board.Set("B", "wait", "чекає на gate", null, r.Line("lock (gate)"));
        board.Snap("B підійшов до lock і зупинився: gate зайнятий.");

        Expect(a.Step());
        board.Set("A", "run", "прочитав", "copy = 0", r.Line("int copy = counter"));
        board.Snap("A читає. B нікуди не подінеться, доки lock не звільниться.");
        Expect(a.Step());
        board.Set("A", "run", "додав", "copy = 1", r.Line("copy = copy + 1"));
        board.Snap("A додає одиницю.");

        Expect(a.Step());
        a.Join();
        b.Resumed();
        board.Set("A", "done", "вийшов із lock", "copy = 1", null);
        board.Set("B", "run", "увійшов у lock", null, r.Line("lock (gate)"));
        board.Snap("A записав 1 і вийшов: gate вільний, B одразу його отримує.");

        Expect(b.Step());
        board.Set("B", "run", "прочитав", $"copy = {copies["B"]}", r.Line("int copy = counter"));
        board.Snap("B читає вже оновлене значення.");
        Expect(b.Step());
        board.Set("B", "run", "додав", $"copy = {copies["B"]}", r.Line("copy = copy + 1"));
        board.Snap("Додає.");
        Expect(b.Step());
        b.Join();
        board.Set("B", "done", "вийшов із lock", $"copy = {copies["B"]}", null);
        board.Snap("Записує 2 і звільняє gate.");

        Expect(counter == 2);
        r.Out.Add(counter.ToString());
        board.Snap("Жодне оновлення не загубилося: три кроки одного потоку не перемішуються з кроками іншого.", new Mark(r.Line("Console.WriteLine"), ""));
        return r.Done();
    }

    // ---- два блокування -------------------------------------------------------------

    private const string DeadlockCode = """
        Lock accountA = new();
        Lock accountB = new();

        var a = new Thread(() => Transfer(accountA, accountB));
        var b = new Thread(() => Transfer(accountB, accountA));

        void Transfer(Lock from, Lock to)
        {
            lock (from)
            {
                lock (to)
                {
                    Console.WriteLine("переказ виконано");
                }
            }
        }
        """;

    private const string OrderedCode = """
        Lock accountA = new();
        Lock accountB = new();

        var a = new Thread(() => Transfer(accountA, accountB));
        var b = new Thread(() => Transfer(accountB, accountA));

        void Transfer(Lock from, Lock to)
        {
            // завжди спершу той самий рахунок, хоч куди йдуть гроші
            Lock first = from == accountA ? from : to;
            Lock second = from == accountA ? to : from;

            lock (first)
            {
                lock (second)
                {
                    Console.WriteLine("переказ виконано");
                }
            }
        }
        """;

    public static Scene Deadlock()
    {
        var r = new Recorder("deadlock", "Deadlock", "threads",
            "Порядок задано навмисно: кожен потік встигає взяти перше блокування. У програмі це стається не щоразу, тому такі помилки важко відтворити.", DeadlockCode);
        var board = new Board(r);
        Lock accountA = new();
        Lock accountB = new();
        var owners = new Dictionary<Lock, string?> { [accountA] = null, [accountB] = null };
        board.Shared.Add(("accountA", () => owners[accountA] is null ? "вільний" : "зайнятий", () => owners[accountA]));
        board.Shared.Add(("accountB", () => owners[accountB] is null ? "вільний" : "зайнятий", () => owners[accountB]));

        Action<Actor> Transfer(Lock from, Lock to) => actor =>
        {
            lock (from)
            {
                owners[from] = $"Потік {actor.Name}";
                actor.Pause();

                lock (to)
                {
                    throw new InvalidOperationException("deadlock: друге блокування не мало дістатися");
                }
            }
        };

        var a = new Actor("A", Transfer(accountA, accountB));
        var b = new Actor("B", Transfer(accountB, accountA));
        board.Snap("Два перекази назустріч: A — з рахунку accountA на accountB, B — навпаки.", new Mark(r.Line("new Thread"), ""));

        void Expect(bool condition)
        {
            if (!condition)
            {
                throw new InvalidOperationException("deadlock: потоки повелися інакше, ніж показує анімація");
            }
        }

        Expect(a.Step());
        board.Set("A", "run", "тримає accountA", null, r.Line("lock (from)"));
        board.Snap("A заблокував свій перший рахунок.");
        Expect(b.Step());
        board.Set("B", "run", "тримає accountB", null, r.Line("lock (from)"));
        board.Snap("B встиг заблокувати свій перший.");
        Expect(!a.Step() && a.Blocked);
        board.Set("A", "wait", "чекає accountB", null, r.Line("lock (to)"));
        board.Snap("A хоче accountB, але той у B.");
        Expect(!b.Step() && b.Blocked);
        board.Set("B", "wait", "чекає accountA", null, r.Line("lock (to)"));
        board.Snap("B хоче accountA, але той у A. Кожен чекає на іншого.");
        Thread.Sleep(500);
        Expect(a.Blocked && b.Blocked);
        board.Snap("Deadlock: помилки немає, процесор вільний, але жоден із двох потоків уже ніколи не продовжить.");
        return r.Done();
    }

    public static Scene Ordered()
    {
        var r = new Recorder("ordered", "Один порядок", "threads",
            "Порядок задано навмисно. Deadlock тут неможливий за будь-якого порядку, бо обидва потоки беруть блокування однаково.", OrderedCode);
        var board = new Board(r);
        Lock accountA = new();
        Lock accountB = new();
        var owners = new Dictionary<Lock, string?> { [accountA] = null, [accountB] = null };
        board.Shared.Add(("accountA", () => owners[accountA] is null ? "вільний" : "зайнятий", () => owners[accountA]));
        board.Shared.Add(("accountB", () => owners[accountB] is null ? "вільний" : "зайнятий", () => owners[accountB]));
        int done = 0;

        Action<Actor> Transfer(Lock from, Lock to) => actor =>
        {
            Lock first = from == accountA ? from : to;
            Lock second = from == accountA ? to : from;

            lock (first)
            {
                owners[first] = $"Потік {actor.Name}";
                actor.Pause();

                lock (second)
                {
                    owners[second] = $"Потік {actor.Name}";
                    actor.Pause();
                    done++;
                    owners[second] = null;
                }

                owners[first] = null;
            }
        };

        var a = new Actor("A", Transfer(accountA, accountB));
        var b = new Actor("B", Transfer(accountB, accountA));
        board.Snap("Ті самі два перекази, але блокування беруться в одному порядку.", new Mark(r.Line("new Thread"), ""));

        void Expect(bool condition)
        {
            if (!condition)
            {
                throw new InvalidOperationException("ordered: потоки повелися інакше, ніж показує анімація");
            }
        }

        Expect(a.Step());
        board.Set("A", "run", "тримає accountA", null, r.Line("lock (first)"));
        board.Snap("A бере accountA.");
        Expect(!b.Step() && b.Blocked);
        board.Set("B", "wait", "чекає accountA", null, r.Line("lock (first)"));
        board.Snap("B теж починає з accountA, тому чекає і нічого не тримає.");
        Expect(a.Step());
        board.Set("A", "run", "тримає обидва", null, r.Line("lock (second)"));
        board.Snap("A спокійно бере accountB: його ніхто не тримає.");
        Expect(a.Step());
        a.Join();
        b.Resumed();
        r.Out.Add("переказ виконано");
        board.Set("A", "done", "переказав", null, null);
        board.Set("B", "run", "тримає accountA", null, r.Line("lock (first)"));
        board.Snap("A виконав переказ і відпустив обидва. B отримує accountA.");
        Expect(b.Step());
        board.Set("B", "run", "тримає обидва", null, r.Line("lock (second)"));
        board.Snap("Бере accountB.");
        Expect(b.Step());
        b.Join();
        r.Out.Add("переказ виконано");
        board.Set("B", "done", "переказав", null, null);
        board.Snap("Обидва перекази виконано.");
        Expect(done == 2);
        return r.Done();
    }
}
