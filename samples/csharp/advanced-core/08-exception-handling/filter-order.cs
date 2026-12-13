// Фільтр виконується раніше за finally, хоча стоїть вище по стеку
try
{
    Work();
}
catch (InvalidOperationException) when (Ask())
{
    Console.WriteLine("3. catch");
}

static void Work()
{
    try
    {
        throw new InvalidOperationException();
    }
    finally
    {
        Console.WriteLine("2. finally у Work");
    }
}

static bool Ask()
{
    Console.WriteLine("1. фільтр");
    return true;
}
