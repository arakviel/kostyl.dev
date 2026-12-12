// Практичне завдання 3: гроші з валютою
Money food = new Money(250m, "UAH");
Money taxi = new Money(120m, "UAH");
Money book = new Money(10m, "USD");

Console.WriteLine((food + taxi).Describe());
Console.WriteLine((food * 2).Describe());
Console.WriteLine($"food == 250 UAH: {food == new Money(250m, "UAH")}");
Console.WriteLine($"food == book: {food == book}");

try
{
    Console.WriteLine((food + book).Describe());
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}

class Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        (Amount, Currency) = (amount, currency);
    }

    public string Describe() => $"{Amount:F2} {Currency}";

    public static Money operator +(Money left, Money right)
    {
        if (left.Currency != right.Currency)
        {
            throw new InvalidOperationException($"різні валюти: {left.Currency} і {right.Currency}");
        }
        return new Money(left.Amount + right.Amount, left.Currency);
    }

    public static Money operator *(Money money, int count) =>
        new Money(money.Amount * count, money.Currency);

    public static bool operator ==(Money left, Money right) =>
        left.Amount == right.Amount && left.Currency == right.Currency;

    public static bool operator !=(Money left, Money right) => !(left == right);
}
