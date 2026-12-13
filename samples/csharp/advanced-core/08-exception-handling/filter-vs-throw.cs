// Хибний фільтр лишає сусідні catch доступними, throw; — ні
Console.WriteLine("if і throw;");
try
{
    try
    {
        Fail();
    }
    catch (TimeoutException ex)
    {
        if (!ex.Message.Contains("банк")) throw;
        Console.WriteLine("  банк не відповідає");
    }
    catch (Exception)
    {
        Console.WriteLine("  загальний обробник");
    }
}
catch (Exception)
{
    Console.WriteLine("  виняток вийшов назовні");
}

Console.WriteLine("when");
try
{
    Fail();
}
catch (TimeoutException ex) when (ex.Message.Contains("банк"))
{
    Console.WriteLine("  банк не відповідає");
}
catch (Exception)
{
    Console.WriteLine("  загальний обробник");
}

static void Fail() => throw new TimeoutException("пошта не відповідає");
