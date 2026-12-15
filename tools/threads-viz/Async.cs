// Обидва методи справжні. Стан автомата читається з об'єкта, який компілятор згенерував для CalculateAsync:
// runtime кладе посилання на нього в повернуту Task. Потрібна Debug-збірка (тоді автомат — клас).
using System.Reflection;

namespace ThreadsViz;

public static class Async
{
    private const string Code = """
        async Task HandleAsync()
        {
            Task<int> task = CalculateAsync();
            Console.WriteLine("Task ще не завершена");

            int result = await task;
            Console.WriteLine($"результат: {result}");
        }

        async Task<int> CalculateAsync()
        {
            Console.WriteLine("початок");
            int bytes = await download;      // ввід-вивід триває
            Console.WriteLine($"отримано {bytes}");
            await save;                      // ще одна операція
            return bytes * 2;
        }
        """;

    private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    public static Scene TwoAwaits()
    {
        var r = new Recorder("async", "Два await", "async",
            "download і save завершує генератор анімації. Який саме потік пулу продовжить метод, щоразу вирішує пул.", Code);
        var download = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        var save = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var reached = new SemaphoreSlim(0);
        using var proceed = new SemaphoreSlim(0);
        int callerThread = Environment.CurrentManagedThreadId;
        int calculateResumedOn = callerThread, calculateFinishedOn = callerThread, handleResumedOn = callerThread;

        (string State, string Action) caller = ("run", "виконує HandleAsync");
        (string State, string Action) pool = ("idle", "вільний");
        Task<int>? task = null;
        object? machine = null;
        var previous = new Dictionary<string, string>();

        FieldInfo Field(string start) => machine!.GetType().GetFields(Any).Single(f => f.Name.StartsWith(start, StringComparison.Ordinal));
        int State() => (int)Field("<>1__state").GetValue(machine)!;

        MachineView Machine()
        {
            var fields = new List<FieldView>();

            if (machine is not null)
            {
                foreach (var (shown, start) in new[] { ("<>1__state", "<>1__state"), ("bytes", "<bytes>") })
                {
                    string value = Field(start).GetValue(machine)!.ToString()!;
                    fields.Add(new FieldView(shown, value, previous.TryGetValue(shown, out string? old) && old != value ? true : null));
                    previous[shown] = value;
                }
            }

            string status = task is null ? "ще немає" : task.IsCompletedSuccessfully ? $"завершена: {task.Result}" : "не завершена";
            return new MachineView(status, fields,
                [new OperationView("download", download.Task.IsCompleted), new OperationView("save", save.Task.IsCompleted)]);
        }

        void Snap(string at, string note) => r.Add(note, [new Mark(r.Line(at), "")],
            [new ThreadView("потік викликача", caller.State, caller.Action, null), new ThreadView("потік пулу", pool.State, pool.Action, null)],
            machine: Machine());

        async Task<int> CalculateAsync()
        {
            r.Out.Add("початок");
            int bytes = await download.Task;
            calculateResumedOn = Environment.CurrentManagedThreadId;
            r.Out.Add($"отримано {bytes}");
            reached.Release();
            proceed.Wait();                  // пауза для знімка, на слайді її немає
            await save.Task;
            calculateFinishedOn = Environment.CurrentManagedThreadId;
            return bytes * 2;
        }

        async Task HandleAsync()
        {
            Snap("Task<int> task", "CalculateAsync викликається як звичайний метод і починає виконуватися на тому самому потоці.");
            task = CalculateAsync();

            object started = task.GetType().GetField("StateMachine", Any)?.GetValue(task)
                ?? throw new InvalidOperationException("async: у Task немає StateMachine (інша версія .NET?)");

            if (started.GetType().IsValueType)
            {
                throw new InvalidOperationException("async: запускайте в Debug, у Release автомат — структура");
            }

            machine = started;
            Snap("await download", "download ще не готовий. Метод запам'ятав, де зупинився (стан 0), і повернув незавершену Task.");
            r.Out.Add("Task ще не завершена");
            Snap("\"Task ще не завершена\"", "Викликач отримав Task і виконується далі, не чекаючи на результат.");

            int result = await task;

            handleResumedOn = Environment.CurrentManagedThreadId;
            reached.Release();
            proceed.Wait();
            r.Out.Add($"результат: {result}");
        }

        void Wait()
        {
            if (!reached.Wait(TimeSpan.FromSeconds(5)))
            {
                throw new TimeoutException("async: метод не продовжився");
            }
        }

        Task handle = HandleAsync();

        if (handle.IsCompleted || task is null || task.IsCompleted)
        {
            throw new InvalidOperationException("async: методи не мали завершитися одразу");
        }

        caller = ("idle", "вільний");
        Snap("int result = await task", "HandleAsync теж не може продовжити: він зупиняється на await і повертає керування. Потік не заблокований.");
        Snap("await download", "Поки триває ввід-вивід, жоден потік не зайнятий цими двома методами.");

        download.SetResult(21);
        Wait();

        if (calculateResumedOn == callerThread)
        {
            throw new InvalidOperationException("async: продовження мало піти на потік пулу");
        }

        pool = ("run", "продовжує CalculateAsync");
        Snap("отримано {bytes}", "download завершився: потік пулу викликав MoveNext, і метод продовжився з місця зупинки, уже на іншому потоці.");
        proceed.Release();

        if (!SpinWait.SpinUntil(() => State() == 1, TimeSpan.FromSeconds(5)))
        {
            throw new TimeoutException("async: метод не дійшов до другого await");
        }

        pool = ("idle", "вільний");
        Snap("await save", "Другий await, стан 1: потік знову вільний.");

        save.SetResult();
        Wait();

        if (task.Result != 42 || handleResumedOn != calculateFinishedOn)
        {
            throw new InvalidOperationException("async: порядок продовжень інший, ніж показує анімація");
        }

        pool = ("run", "завершує CalculateAsync");
        Snap("return bytes * 2", "save завершився: метод доходить до return і кладе 42 у свою Task. Стан -2: автомат відпрацював.");
        pool = ("run", "продовжує HandleAsync");
        Snap("int result = await task", "Task завершена, тому той самий потік пулу відновлює HandleAsync, який на неї чекав.");
        proceed.Release();

        if (!handle.Wait(TimeSpan.FromSeconds(5)))
        {
            throw new TimeoutException("async: HandleAsync не завершився");
        }

        Snap("результат: {result}", "Результат отримано.");
        pool = ("idle", "вільний");
        Snap("результат: {result}", "Обидва методи виконувалися шматками, а під час очікування не тримали жодного потоку.");

        return r.Done();
    }
}
