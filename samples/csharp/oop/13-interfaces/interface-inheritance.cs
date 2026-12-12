// Інтерфейс може розширювати інший: реалізувати доведеться обидва
IStorage storage = new MemoryStorage();
storage.Write("нотатка");

Show(storage);

void Show(IReadable source) => Console.WriteLine($"прочитано: {source.Read()}");

interface IReadable
{
    string Read();
}

interface IStorage : IReadable
{
    void Write(string text);
}

class MemoryStorage : IStorage
{
    private string _text = "";

    public string Read() => _text;

    public void Write(string text) => _text = text;
}
