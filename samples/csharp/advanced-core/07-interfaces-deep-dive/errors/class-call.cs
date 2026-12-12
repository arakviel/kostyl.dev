// Клас не отримує членів інтерфейсу з реалізацією за замовчуванням
ConsoleLogger logger = new ConsoleLogger();
logger.LogError("диск");

interface ILogger
{
    void Log(string message);

    void LogError(string message) => Log($"ПОМИЛКА: {message}");
}

class ConsoleLogger : ILogger
{
    public void Log(string message) => Console.WriteLine(message);
}
