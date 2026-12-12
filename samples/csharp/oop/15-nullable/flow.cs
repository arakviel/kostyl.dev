// Після перевірки компілятор знає, що null тут бути не може
Report("Київ");
Report(null);

void Report(string? city)
{
    if (city != null)
    {
        Console.WriteLine($"!= null: {city.Length}");
    }

    if (city is not null)
    {
        Console.WriteLine($"is not null: {city.Length}");
    }

    if (city?.Length > 3)
    {
        Console.WriteLine($"?. в умові: {city.ToUpper()}");
    }

    if (!string.IsNullOrWhiteSpace(city))
    {
        Console.WriteLine($"IsNullOrWhiteSpace: {city.Trim()}");
    }

    if (city is null)
    {
        Console.WriteLine("місто не вказано");
        return;
    }

    Console.WriteLine($"після return: {city.Length}");
}
