// finally виконується завжди: після нормального завершення, return, винятку
Console.WriteLine($"Normal() = {Normal()}");
Console.WriteLine($"EarlyReturn() = {EarlyReturn()}");
try
{
    Fails();
}
catch (InvalidOperationException)
{
    Console.WriteLine("виняток дійшов до викликача");
}

static int Normal()
{
    try
    {
        Console.WriteLine("  Normal: try");
        return 1;
    }
    finally
    {
        Console.WriteLine("  Normal: finally");
    }
}

static int EarlyReturn()
{
    int result = 0;
    try
    {
        result = 10;
        return result;
    }
    finally
    {
        result = 99;                     // return уже обчислив значення, змінна на результат не впливає
        Console.WriteLine($"  EarlyReturn: finally, result = {result}");
    }
}

static void Fails()
{
    try
    {
        Console.WriteLine("  Fails: try");
        throw new InvalidOperationException();
    }
    finally
    {
        Console.WriteLine("  Fails: finally");
    }
}
