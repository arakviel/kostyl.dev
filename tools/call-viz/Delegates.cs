// Списки викликів читаються зі справжніх делегатів через GetInvocationList,
// а номер об'єкта означає саме посилання (ReferenceEquals).
namespace CallViz;

public static class Delegates
{
    private delegate void Notify(string message);

    private delegate void Action0();

    /// <summary>Нумерує об'єкти делегатів у порядку появи й показує лише досяжні зі змінних.</summary>
    private sealed class Heap
    {
        private readonly List<Delegate> _seen = [];

        private int Number(Delegate? value)
        {
            if (value is null)
            {
                return 0;
            }

            int i = _seen.FindIndex(d => ReferenceEquals(d, value));

            if (i < 0)
            {
                _seen.Add(value);
                i = _seen.Count - 1;
            }

            return i + 1;
        }

        // локальні функції компілятор називає на кшталт <Multicast>g__Email|1
        private static string Name(Delegate method) =>
            System.Text.RegularExpressions.Regex.Match(method.Method.Name, @"g__(\w+)\|") is { Success: true } m ? m.Groups[1].Value : method.Method.Name;

        public DelegateView View((string Name, Delegate? Value)[] variables, (Delegate Value, int Index)? current = null, List<int>? failed = null)
        {
            List<VariableView> names = variables.Select(v => new VariableView(v.Name, Number(v.Value))).ToList();
            List<DelegateObject> objects = names.Select(n => n.Target).Where(t => t > 0).Distinct().Order()
                .Select(t => new DelegateObject(t, _seen[t - 1].GetInvocationList().Select(Name).ToList()))
                .ToList();

            return new DelegateView(names, objects, current is { } c ? [Number(c.Value), c.Index] : null, failed);
        }
    }

    // ---- multicast.cs ----------------------------------------------------------------

    private const string MulticastCode = """
        Notify? notify = Channels.Email;
        notify += Channels.Sms;
        notify += Channels.Email;

        notify?.Invoke("замовлення прийнято");
        Console.WriteLine($"методів у списку: {notify?.GetInvocationList().Length}");

        notify -= Channels.Email;
        notify?.Invoke("замовлення відправлено");

        notify -= Channels.Email;
        notify -= Channels.Sms;
        Console.WriteLine($"делегат порожній: {notify is null}");

        notify?.Invoke("ніхто не почує");
        """;

    public static Scene Multicast()
    {
        var r = new Recorder("multicast", "+= і -=", "delegates", MulticastCode);
        var heap = new Heap();
        Notify? notify = null;
        int index = 0;

        void Email(string message) => Called("Email", "пошта", message);
        void Sms(string message) => Called("Sms", "sms", message);

        DelegateView View() => heap.View([("notify", notify)]);

        void Called(string method, string channel, string message)
        {
            string note = $"Виконується метод {index + 1} зі списку: {method}.";
            r.Out.Add($"{channel}: {message}");
            r.Add("Invoke(\"" + message, note, heap.View([("notify", notify)], (notify!, index)));
            index++;
        }

        notify = Email;
        r.Add("Notify? notify = Channels.Email", "Змінна посилається на об'єкт делегата з одним методом.", View());
        notify += Sms;
        r.Add("notify += Channels.Sms", "+= додає метод у кінець списку.", View());
        notify += Email;
        r.Add("notify += Channels.Email", "Той самий метод можна додати двічі.", View());

        index = 0;
        notify?.Invoke("замовлення прийнято");
        r.Out.Add($"методів у списку: {notify?.GetInvocationList().Length}");
        r.Add("методів у списку", "Один виклик виконав три методи в порядку додавання.", View());

        notify -= Email;
        r.Add("notify -= Channels.Email", "-= прибирає останнє входження Email, перше лишається.", View());
        index = 0;
        notify?.Invoke("замовлення відправлено");

        notify -= Email;
        r.Add("notify -= Channels.Email", "Прибрано й перший Email: лишився Sms.", View(), nth: 2);
        notify -= Sms;
        r.Add("notify -= Channels.Sms", "Прибрано останній метод: делегата зі списком із нуля методів не буває, змінна стає null.", View());
        r.Out.Add($"делегат порожній: {notify is null}");
        r.Add("делегат порожній", "Тому такі змінні оголошують як Notify?.", View());
        notify?.Invoke("ніхто не почує");
        r.Add("ніхто не почує", "?.Invoke нічого не викликає, бо змінна дорівнює null.", View());

        return r.Check("пошта: замовлення прийнято", "sms: замовлення прийнято", "пошта: замовлення прийнято", "методів у списку: 3",
            "пошта: замовлення відправлено", "sms: замовлення відправлено", "делегат порожній: True");
    }

    // ---- immutable.cs ----------------------------------------------------------------

    private const string ImmutableCode = """
        Notify first = Channels.Email;
        Notify copy = first;

        first += Channels.Sms;

        Console.WriteLine($"first: {first.GetInvocationList().Length}, copy: {copy.GetInvocationList().Length}");
        Console.WriteLine($"той самий об'єкт: {ReferenceEquals(first, copy)}");
        """;

    public static Scene Immutable()
    {
        var r = new Recorder("immutable", "Незмінність", "delegates", ImmutableCode);
        var heap = new Heap();
        void Email(string message) { }
        void Sms(string message) { }

        Notify first = Email;
        r.Add("Notify first", "first посилається на об'єкт делегата №1.", heap.View([("first", first)]));
        Notify copy = first;
        r.Add("Notify copy", "Присвоєння копіює посилання: обидві змінні вказують на той самий об'єкт.", heap.View([("first", first), ("copy", copy)]));
        first += Sms;
        r.Add("first += Channels.Sms", "+= не змінює об'єкт №1: створює новий зі списком із двох методів і записує його в first.", heap.View([("first", first), ("copy", copy)]));

        r.Out.Add($"first: {first.GetInvocationList().Length}, copy: {copy.GetInvocationList().Length}");
        r.Add("first: {first", "copy досі бачить старий список з одним методом.", heap.View([("first", first), ("copy", copy)]));
        r.Out.Add($"той самий об'єкт: {ReferenceEquals(first, copy)}");
        r.Add("той самий об'єкт", "Хто зберіг копію делегата, пізніших підписок у ній не побачить.", heap.View([("first", first), ("copy", copy)]));

        return r.Check("first: 2, copy: 1", "той самий об'єкт: False");
    }

    // ---- exceptions.cs ---------------------------------------------------------------

    private const string ExceptionsCode = """
        Step chain = Steps.First;
        chain += Steps.Broken;
        chain += Steps.Last;

        try
        {
            chain();
        }
        catch (InvalidOperationException error)
        {
            Console.WriteLine($"перехоплено: {error.Message}");
        }

        Console.WriteLine("--- по одному");

        foreach (Step step in Delegate.EnumerateInvocationList(chain))
        {
            try
            {
                step();
            }
            catch (InvalidOperationException error)
            {
                Console.WriteLine($"перехоплено: {error.Message}");
            }
        }
        """;

    public static Scene Exceptions()
    {
        var r = new Recorder("exceptions", "Виняток", "delegates", ExceptionsCode);
        var heap = new Heap();
        Action0? chain = null;
        string here = "chain();";

        DelegateView View(int? current = null, List<int>? failed = null) =>
            heap.View([("chain", chain)], current is { } i ? (chain!, i) : null, failed);

        void Run(int position, string method, string text)
        {
            r.Out.Add(text);
            r.Add(here, $"Виконується {method}.", View(position));
        }

        void First() => Run(0, "First", "перший");

        void Broken()
        {
            r.Add(here, "Broken кидає виняток просто посеред списку.", View(1, [1]));
            throw new InvalidOperationException("другий зламався");
        }

        void Last() => Run(2, "Last", "останній");

        chain = First;
        chain += Broken;
        chain += Last;
        r.Add("chain += Steps.Last", "Один делегат із трьома методами.", View());

        try
        {
            chain();
        }
        catch (InvalidOperationException error)
        {
            r.Out.Add($"перехоплено: {error.Message}");
            r.Add("перехоплено", "Виняток перервав увесь виклик: Last не виконався.", View(failed: [1]));
        }

        r.Out.Add("--- по одному");
        r.Add("--- по одному", "Тепер викличемо методи зі списку по одному, кожен у своєму try.", View());
        here = "step();";

        foreach (Action0 step in Delegate.EnumerateInvocationList(chain))
        {
            try
            {
                step();
            }
            catch (InvalidOperationException error)
            {
                r.Out.Add($"перехоплено: {error.Message}");
                r.Add("перехоплено", "Виняток спіймано тут же, цикл іде далі.", View(1, [1]), nth: 2);
            }
        }

        r.Add("foreach (Step step", "Усі три методи отримали свій шанс.", View());

        return r.Check("перший", "перехоплено: другий зламався", "--- по одному", "перший", "перехоплено: другий зламався", "останній");
    }
}
