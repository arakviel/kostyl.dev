// OfType відбирає за типом, Cast вимагає, щоб усі підходили
object?[] mixed = [1, "два", 3.5, 4, null, "п'ять"];

Console.WriteLine(string.Join(", ", mixed.OfType<int>()));
Console.WriteLine(string.Join(", ", mixed.OfType<string>()));

try
{
    Console.WriteLine(mixed.Cast<int>().Sum());
}
catch (InvalidCastException ex)
{
    Console.WriteLine(ex.GetType().Name);
}
