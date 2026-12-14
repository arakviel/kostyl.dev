// Рівень 3. Підписники, яких утримує подія
using System.Runtime.CompilerServices;

Publisher publisher = new();

List<WeakReference> forgotten = Create(publisher, unsubscribe: false);
List<WeakReference> removed = Create(publisher, unsubscribe: true);
GC.Collect();

Console.WriteLine($"без відписки живих: {forgotten.Count(w => w.IsAlive)}");
Console.WriteLine($"з відпискою живих:  {removed.Count(w => w.IsAlive)}");
Console.WriteLine($"обробників у події: {publisher.HandlerCount}");
GC.KeepAlive(publisher);

[MethodImpl(MethodImplOptions.NoInlining)]
static List<WeakReference> Create(Publisher publisher, bool unsubscribe)
{
    List<WeakReference> references = new();

    for (int i = 0; i < 1_000; i++)
    {
        Subscriber subscriber = new();
        publisher.Changed += subscriber.OnChanged;

        if (unsubscribe)
        {
            publisher.Changed -= subscriber.OnChanged;
        }

        references.Add(new WeakReference(subscriber));
    }

    return references;
}

class Publisher
{
    public event Action? Changed;

    public int HandlerCount => Changed?.GetInvocationList().Length ?? 0;
}

class Subscriber
{
    private readonly byte[] _buffer = new byte[1_000];

    public void OnChanged() => _buffer[0]++;
}
