// Поглиблений розділ: фільтр, який читає stdin до кінця введення.
if (!Console.IsInputRedirected)
{
    Console.Error.WriteLine("Передайте дані через pipe або перенаправлення: echo текст | dotnet run stdin-filter.cs");
    return 2;
}

int lines = 0;
int words = 0;
string? line;
while ((line = Console.ReadLine()) is not null)
{
    lines++;
    words += line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
    Console.WriteLine(line.ToUpper());
}
Console.Error.WriteLine($"рядків {lines}, слів {words}");
return 0;
