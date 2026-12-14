// Кеш, який не заважає GC звільняти пам'ять
using System.Runtime.CompilerServices;

Cache cache = new();

UseTwice(cache);
Console.WriteLine("збирання сміття");
GC.Collect();
UseTwice(cache);

[MethodImpl(MethodImplOptions.NoInlining)]
static void UseTwice(Cache cache)
{
    Console.WriteLine($"отримано {cache.Get("звіт").Length} байтів");
    Console.WriteLine($"отримано {cache.Get("звіт").Length} байтів");
}

class Cache
{
    private readonly Dictionary<string, WeakReference<byte[]>> _items = new();

    public byte[] Get(string key)
    {
        if (_items.TryGetValue(key, out WeakReference<byte[]>? weak) && weak.TryGetTarget(out byte[]? data))
        {
            return data;
        }

        Console.WriteLine($"завантаження «{key}»");
        data = new byte[1_000_000];
        _items[key] = new WeakReference<byte[]>(data);
        return data;
    }
}
