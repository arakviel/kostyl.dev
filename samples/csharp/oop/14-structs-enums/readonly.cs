// readonly struct не змінюється: «зміна» створює нове значення
Money price = new Money(100, "грн");
Money discounted = price.Subtract(15);
Money euros = price with { Currency = "EUR" };

Console.WriteLine(price);
Console.WriteLine(discounted);
Console.WriteLine(euros);

readonly struct Money
{
    public decimal Amount { get; init; }

    public string Currency { get; init; }

    public Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public Money Subtract(decimal value) => new Money(Amount - value, Currency);

    public override string ToString() => $"{Amount} {Currency}";
}
