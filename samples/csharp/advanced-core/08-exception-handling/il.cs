// Фільтр, catch і finally в IL
try
{
    int.Parse("x");
}
catch (FormatException ex) when (ex.Message.Length > 0)
{
    Console.WriteLine("catch");
}
finally
{
    Console.WriteLine("finally");
}
