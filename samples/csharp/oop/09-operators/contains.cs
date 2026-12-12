// List.Contains порівнює методом Equals, а не оператором ==
Money price = new Money(50m);
List<Money> prices = [new Money(50m)];

Console.WriteLine($"prices[0] == price: {prices[0] == price}");
Console.WriteLine($"prices.Contains(price): {prices.Contains(price)}");
Console.WriteLine($"price.Equals(prices[0]): {price.Equals(prices[0])}");

class Money
{
    public decimal Amount { get; }

    public Money(decimal amount) => Amount = amount;

    public static bool operator ==(Money left, Money right) => left.Amount == right.Amount;

    public static bool operator !=(Money left, Money right) => !(left == right);
}
