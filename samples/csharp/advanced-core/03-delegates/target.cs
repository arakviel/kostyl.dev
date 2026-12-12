// Делегат зберігає і метод, і об'єкт, на якому його викликати
Gate low = new Gate(10);
Gate high = new Gate(100);

Rule first = low.Allows;
Rule second = high.Allows;

Console.WriteLine($"{first(50)} {second(50)}");
Console.WriteLine($"{first.Method.Name}, об'єкт: {first.Target}");
Console.WriteLine($"{second.Method.Name}, об'єкт: {second.Target}");

low.Limit = 60;
Console.WriteLine(first(50));

Rule even = Checks.IsEven;
Console.WriteLine($"статичний метод без об'єкта: {even.Target is null}");

delegate bool Rule(int number);

static class Checks
{
    public static bool IsEven(int number) => number % 2 == 0;
}

class Gate
{
    public Gate(int limit) => Limit = limit;

    public int Limit { get; set; }

    public bool Allows(int number) => number < Limit;

    public override string ToString() => $"Gate({Limit})";
}
