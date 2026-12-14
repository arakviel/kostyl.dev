// Об'єкт із фіналізатором переживає ще одне збирання
using System.Runtime.CompilerServices;

WeakReference plain = Create(() => new Plain());
WeakReference finalizable = Create(() => new Finalizable());

GC.Collect();
Console.WriteLine($"після 1-го збирання: звичайний {plain.IsAlive}, з фіналізатором {finalizable.IsAlive}");

GC.WaitForPendingFinalizers();
GC.Collect();
Console.WriteLine($"після 2-го збирання: звичайний {plain.IsAlive}, з фіналізатором {finalizable.IsAlive}");

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference Create(Func<object> factory) => new(factory(), trackResurrection: true);

class Plain;

class Finalizable
{
    ~Finalizable()
    {
    }
}
