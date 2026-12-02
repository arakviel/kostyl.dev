// Усі форми try/catch: один catch, кілька catch, catch без змінної, catch без типу
Console.WriteLine("1. один catch");
try
{
    int zero = 0;
    Console.WriteLine(10 / zero);
}
catch (DivideByZeroException ex)
{
    Console.WriteLine($"   {ex.GetType().Name}: {ex.Message}");
}

Console.WriteLine("2. кілька catch: спрацьовує перший підходящий");
foreach (string text in new[] { "42", "abc", "99999999999", "" })
{
    try
    {
        int value = int.Parse(text);
        Console.WriteLine($"   '{text}' -> {value}");
    }
    catch (FormatException)
    {
        Console.WriteLine($"   '{text}' -> не число");
    }
    catch (OverflowException)
    {
        Console.WriteLine($"   '{text}' -> завелике для int");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"   '{text}' -> {ex.GetType().Name}");
    }
}

Console.WriteLine("3. catch без змінної");
try
{
    int[] a = new int[2];
    a[5] = 1;
}
catch (Exception)
{
    Console.WriteLine("   тип відомий, об'єкт не потрібен");
}
