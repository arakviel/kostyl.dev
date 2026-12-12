// Equals віртуальний, а == вибирається за типом змінних
Money first = new Money(50m, "UAH");
Money second = new Money(50m, "UAH");
object third = second;
List<Money> prices = [new Money(50m, "UAH")];

Console.WriteLine($"first == second:        {first == second}");
Console.WriteLine($"first.Equals(second):   {first.Equals(second)}");
Console.WriteLine($"first.Equals(third):    {first.Equals(third)}");
Console.WriteLine($"prices.Contains(first): {prices.Contains(first)}");
Console.WriteLine($"first.Equals(null):     {first.Equals(null)}");

class Money
{
    public decimal Amount { get; }

    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public override bool Equals(object? obj) =>
        obj is Money other && Amount == other.Amount && Currency == other.Currency;

    public override int GetHashCode() => HashCode.Combine(Amount, Currency);
}
