// Оголошення using: Dispose в кінці блоку, у зворотному порядку
Process();
Console.WriteLine("після Process");

static void Process()
{
    using Resource file = new("файл");
    using Resource socket = new("з'єднання");

    Console.WriteLine("робота");

    if (file.Name.Length > 0)
    {
        using Resource temp = new("тимчасовий буфер");
        Console.WriteLine("всередині if");
    }

    Console.WriteLine("кінець методу");
}

class Resource : IDisposable
{
    public Resource(string name)
    {
        Name = name;
        Console.WriteLine($"+ {name}");
    }

    public string Name { get; }

    public void Dispose() => Console.WriteLine($"- {Name}");
}
