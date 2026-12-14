// Фіналізатор може «воскресити» об'єкт, але запуститься лише один раз
using System.Runtime.CompilerServices;

Create();
Collect();
Console.WriteLine($"об'єкт досяжний знову: {Phoenix.Saved is not null}");

Phoenix.Saved = null;
Collect();
Console.WriteLine("після другого збирання фіналізатор не викликався");

[MethodImpl(MethodImplOptions.NoInlining)]
static void Create()
{
    _ = new Phoenix();
}

static void Collect()
{
    GC.Collect();
    GC.WaitForPendingFinalizers();
    GC.Collect();
}

class Phoenix
{
    public static Phoenix? Saved;

    ~Phoenix()
    {
        Console.WriteLine("фіналізатор");
        Saved = this;
    }
}
