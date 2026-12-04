// Статичний конструктор виконується один раз, перед першим використанням типу
Console.WriteLine("початок програми");
Console.WriteLine($"100 USD = {CurrencyRates.ToUah("USD", 100)} грн");
Console.WriteLine($"100 EUR = {CurrencyRates.ToUah("EUR", 100)} грн");

class CurrencyRates
{
    private static Dictionary<string, decimal> _rates = [];

    static CurrencyRates()
    {
        Console.WriteLine("  статичний конструктор CurrencyRates");
        _rates["USD"] = 41.50m;
        _rates["EUR"] = 45.00m;
    }

    public static decimal ToUah(string code, decimal amount)
    {
        return _rates[code] * amount;
    }
}
