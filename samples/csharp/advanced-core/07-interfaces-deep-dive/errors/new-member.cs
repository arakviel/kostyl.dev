// Новий член без реалізації ламає всі наявні класи
ILogger logger = new ConsoleLogger();
logger.Log("старт");

interface ILogger
{
    void Log(string message);

    void Flush();
}

class ConsoleLogger : ILogger
{
    public void Log(string message) => Console.WriteLine(message);
}
