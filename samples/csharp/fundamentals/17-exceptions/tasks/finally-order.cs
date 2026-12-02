// Розв'язок «Спробуйте: порядок finally»: порядок рядків у виводі
Console.WriteLine(Test(0));
Console.WriteLine(Test(1));
Console.WriteLine(Test(2));

static string Test(int mode)
{
    try
    {
        Console.Write($"[try {mode}] ");
        if (mode == 1)
        {
            throw new InvalidOperationException();
        }
        if (mode == 2)
        {
            return "return з try";
        }
        return "кінець try";
    }
    catch (InvalidOperationException)
    {
        Console.Write("[catch] ");
        return "return з catch";
    }
    finally
    {
        Console.Write("[finally] ");
    }
}
