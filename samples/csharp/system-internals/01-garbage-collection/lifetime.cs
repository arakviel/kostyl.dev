// У Release локальна змінна перестає бути коренем після останнього використання
#:property TieredCompilation=false
using System.Runtime.CompilerServices;

WithoutKeepAlive();
WithKeepAlive();

[MethodImpl(MethodImplOptions.NoInlining)]
static void WithoutKeepAlive()
{
    byte[] data = new byte[1000];
    WeakReference probe = new(data);

    GC.Collect();

    Console.WriteLine($"без KeepAlive: {probe.IsAlive}");
}

[MethodImpl(MethodImplOptions.NoInlining)]
static void WithKeepAlive()
{
    byte[] data = new byte[1000];
    WeakReference probe = new(data);

    GC.Collect();

    Console.WriteLine($"з KeepAlive:   {probe.IsAlive}");
    GC.KeepAlive(data);
}
