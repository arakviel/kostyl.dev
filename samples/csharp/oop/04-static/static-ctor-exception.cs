// Виняток у статичному конструкторі робить тип непридатним до кінця роботи програми
for (int attempt = 1; attempt <= 2; attempt++)
{
    try
    {
        Console.WriteLine($"спроба {attempt}: порт {Settings.Port()}");
    }
    catch (TypeInitializationException ex)
    {
        Console.WriteLine($"спроба {attempt}: {ex.GetType().Name}");
        Console.WriteLine($"  причина: {ex.InnerException!.GetType().Name}: {ex.InnerException.Message}");
    }
}

class Settings
{
    private static int _port;

    static Settings()
    {
        Console.WriteLine("  статичний конструктор Settings");
        _port = int.Parse("80x");
    }

    public static int Port() => _port;
}
