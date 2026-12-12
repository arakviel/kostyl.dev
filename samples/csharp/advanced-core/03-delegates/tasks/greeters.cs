// Один метод, два об'єкти з різним станом
Greeter morning = new Greeter("Добрий ранок");
Greeter evening = new Greeter("Добрий вечір");

Format[] formats = [morning.Greet, evening.Greet];

foreach (Format format in formats)
{
    Console.WriteLine(format("Олена"));
}

Console.WriteLine(morning.Count);

delegate string Format(string name);

class Greeter
{
    private readonly string _greeting;

    public Greeter(string greeting) => _greeting = greeting;

    public int Count { get; private set; }

    public string Greet(string name)
    {
        Count++;
        return $"{_greeting}, {name}!";
    }
}
