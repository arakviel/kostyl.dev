// Клас може замінити реалізацію за замовчуванням своєю
ILogger[] loggers = [new ConsoleLogger(), new FancyLogger()];

foreach (ILogger logger in loggers)
{
    logger.LogError("мережа");
}

interface ILogger
{
    void Log(string message);

    void LogError(string message) => Log($"ПОМИЛКА: {message}");
}

class ConsoleLogger : ILogger
{
    public void Log(string message) => Console.WriteLine(message);
}

class FancyLogger : ILogger
{
    public void Log(string message) => Console.WriteLine(message);

    public void LogError(string message) => Console.WriteLine($"!!! {message.ToUpper()}");
}
