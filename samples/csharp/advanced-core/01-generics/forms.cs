// Усі способи оголосити й використати узагальнений тип
Box<int> box = new Box<int>(5);
Pair<string, int> pair = new Pair<string, int>("Олена", 91);
Cell<double> cell = new Cell<double> { Value = 7 };
Tagged<bool> tagged = new Tagged<bool>("готово", true);
IShow<int> screen = new Screen<int>();
IntBox exact = new IntBox(10);
NamedBox<char> named = new NamedBox<char>("літера", 'ґ');
Box<Box<string>> nested = new Box<Box<string>>(new Box<string>("всередині"));
Dictionary<string, List<int>> grades = new Dictionary<string, List<int>>();
grades["Олена"] = [91, 84];

Console.WriteLine(box.Value + 1);
Console.WriteLine($"{pair.First}: {pair.Second}");
Console.WriteLine(cell.Value);
Console.WriteLine(tagged);
screen.Show(42);
Console.WriteLine(exact.Doubled);
Console.WriteLine($"{named.Name} = {named.Value}");
Console.WriteLine(nested.Value.Value);
Console.WriteLine(grades["Олена"].Count);

class Box<T>
{
    public T Value { get; }

    public Box(T value) => Value = value;
}

class Pair<TFirst, TSecond>
{
    public TFirst First { get; }

    public TSecond Second { get; }

    public Pair(TFirst first, TSecond second)
    {
        First = first;
        Second = second;
    }
}

struct Cell<T>
{
    public required T Value { get; set; }
}

record Tagged<T>(string Tag, T Value);

interface IShow<T>
{
    void Show(T value);
}

class Screen<T> : IShow<T>
{
    public void Show(T value) => Console.WriteLine($"[{value}]");
}

class IntBox : Box<int>
{
    public IntBox(int value) : base(value)
    {
    }

    public int Doubled => Value * 2;
}

class NamedBox<T> : Box<T>
{
    public string Name { get; }

    public NamedBox(string name, T value) : base(value) => Name = name;
}
