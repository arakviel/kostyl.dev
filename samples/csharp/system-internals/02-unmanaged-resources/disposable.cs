// Власний IDisposable: прапорець, повторний Dispose, звернення після звільнення
string path = Path.Combine(Directory.CreateTempSubdirectory().FullName, "log.txt");

Log log = new(path);
log.Add("старт");
log.Add("стоп");
log.Dispose();
log.Dispose();

Console.WriteLine($"рядків у файлі: {File.ReadAllLines(path).Length}");

try
{
    log.Add("ще один");
}
catch (ObjectDisposedException ex)
{
    Console.WriteLine($"{ex.GetType().Name}: {ex.ObjectName}");
}

sealed class Log(string path) : IDisposable
{
    private readonly StreamWriter _writer = new(path);
    private bool _disposed;

    public void Add(string line)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        _writer.WriteLine(line);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _writer.Dispose();
        _disposed = true;
        Console.WriteLine("журнал закрито");
    }
}
