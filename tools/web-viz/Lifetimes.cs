// Справжній контейнер Microsoft.Extensions.DependencyInjection: номери екземплярів і порядок Dispose — з виконання.
using Microsoft.Extensions.DependencyInjection;

namespace WebViz;

public static class Lifetimes
{
    private abstract class Service : IDisposable
    {
        public static Dictionary<string, int> Counters { get; } = [];
        public static List<string> Log { get; } = [];

        protected Service()
        {
            string type = GetType().Name;
            Counters[type] = Counters.GetValueOrDefault(type) + 1;
            Name = $"{type} #{Counters[type]}";
        }

        public string Name { get; }
        public bool Disposed { get; private set; }

        public void Dispose()
        {
            Disposed = true;
            Log.Add(Name);
        }
    }

    private sealed class Clock : Service;

    private sealed class Cart : Service;

    private sealed class Letter : Service;

    private sealed class Repo : Service;

    private sealed class Worker(Repo repo) : Service
    {
        public Repo Repo { get; } = repo;
    }

    /// <summary>Коробки на сцені: кореневий провайдер і два scope.</summary>
    private sealed class Boxes(string rootTitle)
    {
        private readonly Dictionary<string, (string Title, string State, List<(Service Item, string Lifetime)> Items)> _boxes = new()
        {
            ["root"] = (rootTitle, "open", []),
            ["first"] = ("scope запиту 1", "none", []),
            ["second"] = ("scope запиту 2", "none", []),
        };

        public void State(string box, string state) => _boxes[box] = _boxes[box] with { State = state };

        public void Keep(string box, Service item, string lifetime) => _boxes[box].Items.Add((item, lifetime));

        public DiView View(Service? got = null, bool? fresh = null) => new(
            _boxes.Select(b => new BoxView(b.Key, b.Value.Title, b.Value.State,
                b.Value.Items.Select(i => new ItemView(i.Item.Name, i.Lifetime, (i.Item as Worker)?.Repo.Name, i.Item.Disposed)).ToList())).ToList(),
            got?.Name, fresh);
    }

    private const string ThreeCode = """
        services.AddSingleton<Clock>();
        services.AddScoped<Cart>();
        services.AddTransient<Letter>();

        using (var first = provider.CreateScope())
        {
            first.ServiceProvider.GetRequiredService<Clock>();
            first.ServiceProvider.GetRequiredService<Cart>();
            first.ServiceProvider.GetRequiredService<Cart>();
            first.ServiceProvider.GetRequiredService<Letter>();
            first.ServiceProvider.GetRequiredService<Letter>();
        }

        using (var second = provider.CreateScope())
        {
            second.ServiceProvider.GetRequiredService<Clock>();
            second.ServiceProvider.GetRequiredService<Cart>();
        }

        provider.Dispose();
        """;

    public static Scene Three()
    {
        Service.Counters.Clear();
        Service.Log.Clear();
        var r = new Recorder("three", "Три часи життя", "di", ThreeCode);
        var services = new ServiceCollection();
        services.AddSingleton<Clock>();
        services.AddScoped<Cart>();
        services.AddTransient<Letter>();
        ServiceProvider provider = services.BuildServiceProvider();
        var boxes = new Boxes("кореневий провайдер");
        var known = new HashSet<Service>();

        r.Add("AddSingleton<Clock>", "Три реєстрації: три різні правила, де жити екземпляру. Поки не створено нічого.", di: boxes.View());

        T Get<T>(IServiceScope scope, string box, string home, string lifetime, string at, string whenNew, string whenSame, int nth = 1) where T : Service
        {
            T item = scope.ServiceProvider.GetRequiredService<T>();
            bool fresh = known.Add(item);

            if (fresh)
            {
                boxes.Keep(home, item, lifetime);
            }

            r.Add(at, $"{(fresh ? whenNew : whenSame)}", di: boxes.View(item, fresh), nth: nth);
            return item;
        }

        using (IServiceScope first = provider.CreateScope())
        {
            boxes.State("first", "open");
            r.Add("using (var first", "Почався запит 1: ASP.NET Core створив для нього scope.", di: boxes.View());
            Get<Clock>(first, "first", "root", "singleton", "GetRequiredService<Clock>", "Singleton створено вперше. Він належить кореневому провайдеру, а не scope.", "");
            Get<Cart>(first, "first", "first", "scoped", "GetRequiredService<Cart>", "Scoped: новий екземпляр, його пам'ятає scope запиту.", "");
            Get<Cart>(first, "first", "first", "scoped", "GetRequiredService<Cart>", "", "Друге звернення в тому самому scope повертає той самий Cart.", nth: 2);
            Get<Letter>(first, "first", "first", "transient", "GetRequiredService<Letter>", "Transient: новий екземпляр. Scope лише запам'ятовує його, щоб колись викликати Dispose.", "");
            Get<Letter>(first, "first", "first", "transient", "GetRequiredService<Letter>", "Друге звернення — ще один новий Letter.", "", nth: 2);
        }

        boxes.State("first", "closed");
        string order = string.Join(", ", Service.Log);
        r.Add("using (var first", $"Scope 1 закрито. Dispose викликано у зворотному порядку створення: {order}.", di: boxes.View());

        using (IServiceScope second = provider.CreateScope())
        {
            boxes.State("second", "open");
            r.Add("using (var second", "Запит 2 отримує власний scope.", di: boxes.View());
            Get<Clock>(second, "second", "root", "singleton", "GetRequiredService<Clock>", "", "Той самий Clock #1: singleton один на весь застосунок.", nth: 2);
            Get<Cart>(second, "second", "second", "scoped", "GetRequiredService<Cart>", "Новий scope — новий Cart.", "", nth: 3);
        }

        boxes.State("second", "closed");
        r.Add("using (var second", "Scope 2 закрито, його Cart знищено. Clock живе далі.", di: boxes.View());
        provider.Dispose();
        boxes.State("root", "closed");
        r.Add("provider.Dispose()", "Singleton знищується лише разом із провайдером, тобто під час зупинки застосунку.", di: boxes.View());

        string[] expected = ["Letter #2", "Letter #1", "Cart #1", "Cart #2", "Clock #1"];

        if (!Service.Log.SequenceEqual(expected))
        {
            throw new InvalidOperationException($"three: порядок Dispose {string.Join(", ", Service.Log)}");
        }

        return r.Check();
    }

    private const string CaptiveCode = """
        services.AddSingleton<Worker>();      // Worker(Repo repo)
        services.AddScoped<Repo>();

        using (var first = provider.CreateScope())
        {
            var worker = first.ServiceProvider.GetRequiredService<Worker>();
            var repo = first.ServiceProvider.GetRequiredService<Repo>();
        }

        using (var second = provider.CreateScope())
        {
            var worker = second.ServiceProvider.GetRequiredService<Worker>();
            var repo = second.ServiceProvider.GetRequiredService<Repo>();
        }
        """;

    public static Scene Captive()
    {
        Service.Counters.Clear();
        Service.Log.Clear();
        var r = new Recorder("captive", "Captive dependency", "di", CaptiveCode);
        var services = new ServiceCollection();
        services.AddSingleton<Worker>();
        services.AddScoped<Repo>();
        using ServiceProvider provider = services.BuildServiceProvider();
        var boxes = new Boxes("кореневий провайдер");

        r.Add("AddSingleton<Worker>", "Singleton просить у конструкторі scoped-залежність. Перевірку scope тут вимкнено.", di: boxes.View());

        Worker worker;
        Repo one;

        using (IServiceScope first = provider.CreateScope())
        {
            boxes.State("first", "open");
            worker = first.ServiceProvider.GetRequiredService<Worker>();
            boxes.Keep("root", worker.Repo, "scoped");
            r.Add("GetRequiredService<Worker>", "Щоб побудувати singleton, контейнер бере Repo з кореневого провайдера, а не зі scope запиту.", di: boxes.View(worker.Repo, true));
            boxes.Keep("root", worker, "singleton");
            r.Add("GetRequiredService<Worker>", "Worker зберігає це посилання в полі.", di: boxes.View(worker, true));
            one = first.ServiceProvider.GetRequiredService<Repo>();
            boxes.Keep("first", one, "scoped");
            r.Add("GetRequiredService<Repo>", "Напряму зі scope приходить інший Repo: у запиті тепер два різні.", di: boxes.View(one, true));
        }

        boxes.State("first", "closed");
        r.Add("using (var first", $"Scope закрито: {one.Name} знищено, а {worker.Repo.Name} у полоні singleton живе далі.", di: boxes.View());

        using (IServiceScope second = provider.CreateScope())
        {
            boxes.State("second", "open");
            Worker again = second.ServiceProvider.GetRequiredService<Worker>();
            r.Add("GetRequiredService<Worker>", $"Наступний запит отримує той самий Worker і той самий {again.Repo.Name}.", di: boxes.View(again, false), nth: 2);
            Repo two = second.ServiceProvider.GetRequiredService<Repo>();
            boxes.Keep("second", two, "scoped");
            r.Add("GetRequiredService<Repo>", "Свій scoped-екземпляр запит 2 отримує, але Worker ним не користується.", di: boxes.View(two, true), nth: 2);

            if (!ReferenceEquals(again, worker) || ReferenceEquals(two, worker.Repo) || worker.Repo.Disposed || !one.Disposed)
            {
                throw new InvalidOperationException("captive: контейнер повівся інакше, ніж показує анімація");
            }
        }

        boxes.State("second", "closed");
        r.Add("using (var second", "Один Repo на всі запити: з DbContext усередині це спільний стан і помилки під навантаженням. ValidateScopes = true перетворює це на InvalidOperationException.", di: boxes.View());

        return r.Check();
    }
}
