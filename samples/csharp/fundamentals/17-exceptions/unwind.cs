// Stack unwinding (розмотування стека): виняток піднімається по викликах, finally виконуються по дорозі
try
{
    Console.WriteLine("Main: виклик A");
    A();
    Console.WriteLine("Main: після A (не буде надруковано)");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Main: catch — {ex.Message}");
}

static void A()
{
    try
    {
        Console.WriteLine("  A: виклик B");
        B();
        Console.WriteLine("  A: після B (не буде надруковано)");
    }
    finally
    {
        Console.WriteLine("  A: finally");
    }
}

static void B()
{
    try
    {
        Console.WriteLine("    B: виклик C");
        C();
    }
    catch (FormatException)
    {
        Console.WriteLine("    B: catch FormatException (не підходить)");
    }
    finally
    {
        Console.WriteLine("    B: finally");
    }
}

static void C()
{
    Console.WriteLine("      C: throw");
    throw new InvalidOperationException("зламалось у C");
}
