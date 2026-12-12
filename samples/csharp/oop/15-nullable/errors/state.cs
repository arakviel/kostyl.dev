// Стан змінної змінюється від рядка до рядка
string? city = Console.ReadLine();

if (city is null)
{
    Console.WriteLine("місто не вказано");
    return;
}

Console.WriteLine(city.Length);
city = null;
Console.WriteLine(city.Length);
