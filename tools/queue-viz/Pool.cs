// Подвійний запуск: спершу справжній пул із двома потоками виконує задачі (порядок подій задано сигналами),
// записуючи, який потік що взяв. Потім сцена будується лише з того, що реально сталося.
using System.Collections.Concurrent;

namespace QueueViz;

public static class Pool
{
    private const string Code = """
        // з головного потоку: задача потрапляє у спільну чергу
        ThreadPool.QueueUserWorkItem(_ => Parent());

        void Parent()
        {
            // з потоку пулу: задачі йдуть у власну чергу цього потоку
            ThreadPool.QueueUserWorkItem(Work, "A", preferLocal: true);
            ThreadPool.QueueUserWorkItem(Work, "B", preferLocal: true);
            ThreadPool.QueueUserWorkItem(Work, "C", preferLocal: true);
        }

        // ще одна задача з головного потоку
        ThreadPool.QueueUserWorkItem(Work, "G", preferLocal: false);
        """;

    public static Scene Stealing()
    {
        Run observed = Execute();

        // усе, що покаже анімація, мусить збігатися з тим, що зробив пул
        string story = string.Join(" ", observed.Order.Select(o => $"{o.Task}:{(o.Thread == observed.First ? 1 : o.Thread == observed.Second ? 2 : 0)}"));

        if (story != "G:2 A:2 C:1 B:1")
        {
            throw new InvalidOperationException($"pool: задачі виконались інакше: {story}");
        }

        var r = new Recorder("stealing", "Крадіжка задач", "pool",
            "Записано зі справжнього пулу з двома робочими потоками. Порядок подій заданий сигналами: у програмі без них він щоразу інший.", Code);

        var global = new List<string>();
        var one = new List<string>();
        var two = new List<string>();
        (string? Running, string State) first = (null, "idle");
        (string? Running, string State) second = ("інша задача", "busy");

        PoolView View(string? from = null, int? by = null) => new(
            [.. global],
            [new WorkerView("Потік 1", [.. one], first.Running, first.State), new WorkerView("Потік 2", [.. two], second.Running, second.State)],
            from, by);

        r.Add("QueueUserWorkItem(_ => Parent())", "Потік 2 зайнятий іншою задачею, потік 1 вільний. У спільній черзі порожньо.", pool: View());
        global.Add("Parent");
        r.Add("QueueUserWorkItem(_ => Parent())", "Головний потік не входить до пулу, тому Parent потрапляє у спільну чергу.", pool: View());
        global.Remove("Parent");
        first = ("Parent", "busy");
        r.Add("void Parent()", "Вільний потік 1 бере Parent зі спільної черги.", pool: View("global", 1));

        foreach (string task in new[] { "A", "B", "C" })
        {
            one.Add(task);
            r.Add($"Work, \"{task}\"", task == "A"
                ? "Parent додає задачу з потоку пулу з preferLocal: true: вона лягає у власну чергу потоку 1."
                : $"{task} додано в кінець тієї самої локальної черги.", pool: View());
        }

        global.Add("G");
        r.Add("Work, \"G\"", "Тим часом головний потік додає G у спільну чергу.", pool: View());

        global.Remove("G");
        second = ("G", "busy");
        r.Add("Work, \"G\"", "Потік 2 звільнився. Власна черга порожня, тому він дивиться у спільну й бере G.", pool: View("global", 2));

        second = (null, "idle");
        r.Add("Work, \"G\"", "G виконано. У потоку 2 порожньо і у власній черзі, і у спільній.", pool: View());

        one.Remove("A");
        second = ("A", "busy");
        r.Add("Work, \"A\"", "Тоді він краде з чужої черги з іншого кінця: забирає найстарішу задачу A.", pool: View("steal", 2));

        first = (null, "idle");
        r.Add("Work, \"C\"", "Parent завершився. Потік 1 повертається до своєї черги.", pool: View());

        one.Remove("C");
        first = ("C", "busy");
        r.Add("Work, \"C\"", "Власник бере з кінця: спочатку C, додану останньою (LIFO). Її дані ще в кеші цього ядра.", pool: View("own", 1));

        one.Remove("B");
        first = ("B", "busy");
        r.Add("Work, \"B\"", "Далі B. Обидва потоки працюють паралельно, хоча всі три задачі з'явилися в одному.", pool: View("own", 1));

        first = (null, "idle");
        second = (null, "idle");
        r.Add("void Parent()", "Черги порожні: потоки чекають нової роботи.", pool: View());

        return r.Done();
    }

    private sealed record Run(int First, int Second, List<(string Task, int Thread)> Order);

    private static Run Execute()
    {
        if (!ThreadPool.SetMinThreads(2, 1) || !ThreadPool.SetMaxThreads(2, 1000))
        {
            throw new InvalidOperationException("pool: не вдалося обмежити пул двома потоками");
        }

        var order = new ConcurrentQueue<(string Task, int Thread)>();
        using var otherStarted = new ManualResetEventSlim();
        using var queued = new ManualResetEventSlim();
        using var globalAdded = new ManualResetEventSlim();
        using var stolen = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        using var finished = new CountdownEvent(4);
        int parentThread = 0, otherThread = 0;

        void Sync(ManualResetEventSlim signal)
        {
            if (!signal.Wait(TimeSpan.FromSeconds(10)))
            {
                throw new TimeoutException("pool: сигнал не прийшов, сценарій не відтворився");
            }
        }

        void Work(string task)
        {
            order.Enqueue((task, Environment.CurrentManagedThreadId));

            if (task == "A")
            {
                stolen.Set();
                Sync(release);
            }

            if (task == "B")
            {
                release.Set();
            }

            finished.Signal();
        }

        // Parent і «інша задача» займають обидва потоки пулу
        ThreadPool.QueueUserWorkItem(_ =>
        {
            parentThread = Environment.CurrentManagedThreadId;
            Sync(otherStarted);
            ThreadPool.QueueUserWorkItem(Work, "A", preferLocal: true);
            ThreadPool.QueueUserWorkItem(Work, "B", preferLocal: true);
            ThreadPool.QueueUserWorkItem(Work, "C", preferLocal: true);
            queued.Set();
            Sync(stolen);
        });

        ThreadPool.QueueUserWorkItem(_ =>
        {
            otherThread = Environment.CurrentManagedThreadId;
            otherStarted.Set();
            Sync(globalAdded);
        });

        Sync(queued);
        ThreadPool.QueueUserWorkItem(Work, "G", preferLocal: false);
        globalAdded.Set();

        if (!finished.Wait(TimeSpan.FromSeconds(10)))
        {
            throw new TimeoutException("pool: не всі задачі виконалися");
        }

        return new Run(parentThread, otherThread, [.. order]);
    }
}
