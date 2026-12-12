// Інтерфейс отримав новий член, а стара реалізація про нього не знає
ILogger logger = new ConsoleLogger();

logger.Log("старт");
logger.LogError("диск переповнений");

interface ILogger
{
    void Log(string message);

    void LogError(string message) => Log($"ПОМИЛКА: {message}");
}

class ConsoleLogger : ILogger
{
    public void Log(string message) => Console.WriteLine(message);
}
