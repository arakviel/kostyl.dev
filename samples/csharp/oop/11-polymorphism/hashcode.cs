// HashSet шукає рівні об'єкти спершу за хеш-кодом, а тоді через Equals
HashSet<OnlyEquals> broken = [new OnlyEquals("978-1"), new OnlyEquals("978-1")];
HashSet<Isbn> correct = [new Isbn("978-1"), new Isbn("978-1")];

Console.WriteLine($"лише Equals:          Count = {broken.Count}");
Console.WriteLine($"Equals і GetHashCode: Count = {correct.Count}");
Console.WriteLine($"коди рівних збігаються: {new Isbn("978-1").GetHashCode() == new Isbn("978-1").GetHashCode()}");

class OnlyEquals
{
    public string Code { get; }

    public OnlyEquals(string code) => Code = code;

    public override bool Equals(object? obj) => obj is OnlyEquals other && Code == other.Code;
}

class Isbn
{
    public string Code { get; }

    public Isbn(string code) => Code = code;

    public override bool Equals(object? obj) => obj is Isbn other && Code == other.Code;

    public override int GetHashCode() => Code.GetHashCode();
}
