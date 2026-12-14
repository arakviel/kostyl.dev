// Фіналізатор запускає GC, а не програма
using System.Runtime.CompilerServices;

Create("перший");
Console.WriteLine("після Create");

GC.Collect();
GC.WaitForPendingFinalizers();
Console.WriteLine("після збирання");

Create("другий");
Console.WriteLine("кінець програми");

[MethodImpl(MethodImplOptions.NoInlining)]
static void Create(string name)
{
    _ = new Noisy(name);
}

class Noisy(string name)
{
    ~Noisy() => Console.WriteLine($"фіналізатор: {name}");
}
