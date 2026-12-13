// Інші форми фільтра: кілька типів, catch без типу, журнал
int attempt = 1;

try
{
    Read("99999999999");
}
catch (Exception ex) when (ex is FormatException or OverflowException)
{
    Console.WriteLine($"1. погане значення: {ex.GetType().Name}");
}

try
{
    Read("abc");
}
catch when (attempt < 3)
{
    Console.WriteLine($"2. спроба {attempt} не остання");
}

try
{
    try
    {
        Read("abc");
    }
    catch (Exception ex) when (Log(ex))
    {
        Console.WriteLine("сюди виконання не дійде");
    }
}
catch (FormatException)
{
    Console.WriteLine("3. виняток пройшов далі");
}

static void Read(string text) => int.Parse(text);

static bool Log(Exception error)
{
    Console.WriteLine($"3. журнал: {error.GetType().Name}");
    return false;
}
