// Узгоджений набір: Equals, GetHashCode, == і !=
Money first = new Money(50m);
Money second = new Money(50m);
Money? none = null;

Console.WriteLine($"first == second:  {first == second}");
Console.WriteLine($"first != second:  {first != second}");
Console.WriteLine($"first == none:    {first == none}");
Console.WriteLine($"none == null:     {none == null}");

HashSet<Money> prices = [first, second];
Console.WriteLine($"Count у HashSet:  {prices.Count}");

class Money
{
    public decimal Amount { get; }

    public Money(decimal amount) => Amount = amount;

    public override bool Equals(object? obj) => obj is Money other && Amount == other.Amount;

    public override int GetHashCode() => Amount.GetHashCode();

    public static bool operator ==(Money? left, Money? right) => Equals(left, right);

    public static bool operator !=(Money? left, Money? right) => !Equals(left, right);
}
