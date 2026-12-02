using System.Runtime.CompilerServices;

// Життя об'єкта: delete немає, об'єкт живе, поки на нього є посилання
WeakReference weak = CreateWeak();
Console.WriteLine($"об'єкт створено і прибрано посилання: IsAlive = {weak.IsAlive} (збирач сміття ще не запускався)");
GC.Collect();
GC.WaitForPendingFinalizers();
Console.WriteLine($"після GC.Collect():                  IsAlive = {weak.IsAlive}");

Node keep = new Node();
WeakReference weak2 = new WeakReference(keep);
GC.Collect();
Console.WriteLine($"посилання keep ще існує:             IsAlive = {weak2.IsAlive}");
GC.KeepAlive(keep);

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference CreateWeak()
{
    Node node = new Node();
    return new WeakReference(node);
}

class Node
{
    public int value = 1;
}
