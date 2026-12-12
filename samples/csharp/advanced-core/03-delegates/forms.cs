// Усі способи створити й викликати делегат
Rule explicitly = new Rule(Checks.IsEven);
Rule shortly = Checks.IsEven;
var inferred = Checks.IsEven;

Gate gate = new Gate(10);
Rule instance = gate.Allows;
Rule local = IsSmall;
CharRule digit = char.IsDigit;

Console.WriteLine(explicitly(2));
Console.WriteLine(shortly.Invoke(3));
Console.WriteLine(inferred.GetType());
Console.WriteLine(instance(12));
Console.WriteLine(local(12));
Console.WriteLine(digit('7'));

Rule? nothing = null;
Console.WriteLine(nothing?.Invoke(1) is null);

static bool IsSmall(int number) => number < 100;

delegate bool Rule(int number);

delegate bool CharRule(char symbol);

static class Checks
{
    public static bool IsEven(int number) => number % 2 == 0;
}

class Gate
{
    private readonly int _limit;

    public Gate(int limit) => _limit = limit;

    public bool Allows(int number) => number < _limit;
}
