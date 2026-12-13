// Виняток усередині фільтра зникає, а фільтр вважається хибним
string? user = null;

try
{
    throw new InvalidOperationException("доступ заборонено");
}
catch (InvalidOperationException) when (user!.Length > 0)
{
    Console.WriteLine("перший catch");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"другий catch: {ex.Message}");
}
