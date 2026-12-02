using System.Diagnostics;

Chain.A();

static class Chain
{
    public static void A()
    {
        int a = 1;
        Console.WriteLine($"A: a = {a}");
        B(a + 1);
    }

    static void B(int b)
    {
        Console.WriteLine($"B: b = {b}");
        C(b + 1);
    }

    static void C(int c)
    {
        Console.WriteLine($"C: c = {c}");
        // стек викликів у цей момент: хто кого викликав
        Console.WriteLine(new StackTrace(false).ToString().TrimEnd());
    }
}
