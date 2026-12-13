// finally в ітераторі виконується, коли перебір закінчено або перервано
foreach (int number in Read())
{
    Console.WriteLine(number);

    if (number == 2)
    {
        break;
    }
}

Console.WriteLine("після циклу");

static IEnumerable<int> Read()
{
    Console.WriteLine("відкрили джерело");

    try
    {
        yield return 1;
        yield return 2;
        yield return 3;
    }
    finally
    {
        Console.WriteLine("закрили джерело");
    }
}
