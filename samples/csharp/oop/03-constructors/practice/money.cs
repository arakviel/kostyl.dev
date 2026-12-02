// Практичне завдання 1: закритий конструктор, фабричні методи, перевірки
Money price = Money.Uah(150.50m);
Money fee = Money.Uah(20m);
Console.WriteLine($"{price.Describe()} + {fee.Describe()} = {price.Add(fee).Describe()}");

Money dollars = Money.Usd(10m);
try
{
    price.Add(dollars);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"відмова: {ex.Message}");
}

try
{
    Money.Uah(-1m);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"відмова: {ex.ParamName} = {ex.ActualValue}");
}

class Money
{
    private decimal _amount;
    private string _currency;

    private Money(decimal amount, string currency)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        _amount = amount;
        _currency = currency;
    }

    public static Money Uah(decimal amount)
    {
        return new Money(amount, "UAH");
    }

    public static Money Usd(decimal amount)
    {
        return new Money(amount, "USD");
    }

    public Money Add(Money other)
    {
        if (_currency != other._currency)
        {
            throw new InvalidOperationException($"не можна додати {other._currency} до {_currency}");
        }
        return new Money(_amount + other._amount, _currency);
    }

    public string Describe()
    {
        return $"{_amount:F2} {_currency}";
    }
}
