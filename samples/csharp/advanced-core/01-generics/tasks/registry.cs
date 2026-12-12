Registry<int>.Add();
Registry<string>.Add();
Registry<int?>.Add();
Registry<Nullable<int>>.Add();
Registry<string?>.Add();
Registry<object>.Add();

class Registry<T>
{
    private static int _count;

    public static void Add()
    {
        _count++;
        Console.WriteLine($"{typeof(T).Name}: {_count}");
    }
}
