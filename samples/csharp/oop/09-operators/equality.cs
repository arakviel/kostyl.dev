// Власні == і != порівнюють суми, а не посилання
Money first = new Money(50m);
Money second = new Money(50m);
Money? missing = null;

Console.WriteLine($"first == second: {first == second}");
Console.WriteLine($"first != second: {first != second}");
Console.WriteLine($"first == missing: {first == missing}");
Console.WriteLine($"missing == null: {missing == null}");
Console.WriteLine($"той самий об'єкт: {ReferenceEquals(first, second)}");

class Money
{
    public decimal Amount { get; }

    public Money(decimal amount) => Amount = amount;

    public static bool operator ==(Money? left, Money? right)
    {
        if (left is null || right is null)
        {
            return left is null && right is null;
        }
        return left.Amount == right.Amount;
    }

    public static bool operator !=(Money? left, Money? right) => !(left == right);
}
