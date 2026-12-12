Money price = new Money(120, "UAH");
Money delivery = new Money(60, "UAH");

Money total = price + delivery;
Money discounted = total with { Amount = 150 };

Console.WriteLine(total);
Console.WriteLine(discounted);
Console.WriteLine(total == new Money(180, "UAH"));

try
{
    Console.WriteLine(price + new Money(5, "USD"));
}
catch (InvalidOperationException error)
{
    Console.WriteLine(error.Message);
}

try
{
    Money broken = total with { Amount = -1 };
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("від'ємну суму відхилено");
}

record Money(decimal Amount, string Currency)
{
    public decimal Amount { get; init => field = NotNegative(value); } = NotNegative(Amount);

    public static Money operator +(Money left, Money right)
    {
        if (left.Currency != right.Currency)
        {
            throw new InvalidOperationException($"не можна додати {right.Currency} до {left.Currency}");
        }

        return left with { Amount = left.Amount + right.Amount };
    }

    public override string ToString() => $"{Amount} {Currency}";

    private static decimal NotNegative(decimal value) =>
        value >= 0 ? value : throw new ArgumentOutOfRangeException(nameof(value));
}
