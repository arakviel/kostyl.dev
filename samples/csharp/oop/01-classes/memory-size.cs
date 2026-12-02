#pragma warning disable CS0649, CS8618 // поля навмисно не заповнюємо: міряємо лише розмір
// Скільки байтів займає об'єкт у купі (запускайте в Release)
Console.WriteLine($"Empty:        {Measure(() => new Empty())} B");
Console.WriteLine($"OneInt:       {Measure(() => new OneInt())} B");
Console.WriteLine($"TwoInts:      {Measure(() => new TwoInts())} B");
Console.WriteLine($"ThreeInts:    {Measure(() => new ThreeInts())} B");
Console.WriteLine($"IntAndLong:   {Measure(() => new IntAndLong())} B");
Console.WriteLine($"OneReference: {Measure(() => new OneReference())} B");
Console.WriteLine($"Book (4 поля):{Measure(() => new Book())} B");

static long Measure<T>(Func<T> create) where T : class
{
    const int N = 10_000;
    object[] keep = new object[N];
    create();                                   // прогрів
    long before = GC.GetAllocatedBytesForCurrentThread();
    for (int i = 0; i < N; i++)
    {
        keep[i] = create();
    }
    long after = GC.GetAllocatedBytesForCurrentThread();
    GC.KeepAlive(keep);
    return (after - before) / N;
}

class Empty { }
class OneInt { public int a; }
class TwoInts { public int a, b; }
class ThreeInts { public int a, b, c; }
class IntAndLong { public int a; public long b; }
class OneReference { public object a; }
class Book
{
    public string title = "";
    public string author = "";
    public int pages;
    public int year;
}
