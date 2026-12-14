// ToString через рефлексію та згенерований (запускати з -c Release)
using System.Diagnostics;
using System.Reflection;
using Generators;

const int Calls = 1_000_000;
Book book = new() { Title = "Кобзар", Year = 1840 };

Console.WriteLine(Reflected(book));
Console.WriteLine(book);

Measure("рефлексія", () => Reflected(book));
Measure("генератор", () => book.ToString());

static string Reflected(object value)
{
    Type type = value.GetType();
    var parts = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
        .Select(p => $"{p.Name} = {p.GetValue(value)}");

    return $"{type.Name} {{ {string.Join(", ", parts)} }}";
}

static void Measure(string title, Func<string> make)
{
    for (int i = 0; i < Calls; i++) make();

    long before = GC.GetAllocatedBytesForCurrentThread();
    var watch = Stopwatch.StartNew();
    for (int i = 0; i < Calls; i++) make();
    long bytes = GC.GetAllocatedBytesForCurrentThread() - before;

    Console.WriteLine($"{title}: {watch.Elapsed.TotalMilliseconds,4:F0} мс, {bytes / Calls} байтів на виклик");
}

[AutoToString]
public partial class Book
{
    public string Title { get; set; } = "";

    public int Year { get; set; }
}
