// Об'єкт живий, поки до нього можна дістатися від кореня
using System.Runtime.CompilerServices;

WeakReference cycle = CreateCycle();
GC.Collect();
Console.WriteLine($"цикл без коренів:       {cycle.IsAlive}");

Node root = new();
WeakReference child = AttachChild(root);
GC.Collect();
Console.WriteLine($"досяжний через поле:    {child.IsAlive}");

root.Next = null;
GC.Collect();
Console.WriteLine($"після root.Next = null: {child.IsAlive}");

WeakReference stored = Register();
GC.Collect();
Console.WriteLine($"лежить у static-списку: {stored.IsAlive}");

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference CreateCycle()
{
    Node first = new();
    Node second = new();
    first.Next = second;
    second.Next = first;
    return new WeakReference(first);
}

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference AttachChild(Node parent)
{
    parent.Next = new Node();
    return new WeakReference(parent.Next);
}

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference Register()
{
    Node node = new();
    Registry.All.Add(node);
    return new WeakReference(node);
}

class Node
{
    public Node? Next;
}

static class Registry
{
    public static readonly List<Node> All = new();
}
