// Рівень 2. Тимчасовий файл, який видаляється сам
string path = "";

try
{
    using TempFile file = new("рядок 1\nрядок 2");
    path = file.Path;

    Console.WriteLine($"існує всередині using: {File.Exists(path)}");
    Console.WriteLine($"рядків: {File.ReadAllLines(path).Length}");
    throw new InvalidOperationException("щось пішло не так");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"виняток: {ex.Message}");
}

Console.WriteLine($"існує після using: {File.Exists(path)}");

sealed class TempFile : IDisposable
{
    public TempFile(string content)
    {
        Path = System.IO.Path.GetTempFileName();
        File.WriteAllText(Path, content);
    }

    public string Path { get; }

    public void Dispose() => File.Delete(Path);
}
