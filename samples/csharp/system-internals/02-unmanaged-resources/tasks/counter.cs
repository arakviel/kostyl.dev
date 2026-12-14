// Лічильник відкритих з'єднань повертається до нуля навіть після винятків
for (int i = 1; i <= 3; i++)
{
    try
    {
        Run(i);
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"{ex.Message}");
    }

    Console.WriteLine($"відкрито з'єднань: {Connection.Open}");
}

static void Run(int attempt)
{
    using Connection connection = new();

    if (attempt == 2)
    {
        throw new InvalidOperationException($"спроба {attempt}: помилка");
    }

    Console.WriteLine($"спроба {attempt}: успіх");
}

sealed class Connection : IDisposable
{
    public static int Open { get; private set; }

    public Connection() => Open++;

    public void Dispose() => Open--;
}
