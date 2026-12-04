Invoice a = new Invoice("Олена", 1000m);
Invoice b = new Invoice("Тарас", 250.50m);
Invoice c = new Invoice("Ірина", 80m);

Console.WriteLine(a.Describe());
Console.WriteLine(b.Describe());
Console.WriteLine(c.Describe());
Console.WriteLine($"виставлено рахунків: {Invoice.IssuedCount()}, на суму {Invoice.IssuedTotal():F2}");

class Invoice
{
    private const decimal VatRate = 0.2m;
    private static int _issued;
    private static decimal _issuedTotal;
    private readonly int _number;
    private readonly string _customer;
    private readonly decimal _total;

    public Invoice(string customer, decimal amount)
    {
        ArgumentException.ThrowIfNullOrEmpty(customer);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        _issued++;
        _number = _issued;
        _customer = customer;
        _total = Math.Round(amount * (1 + VatRate), 2);
        _issuedTotal += _total;
    }

    public string Describe() => $"№{_number:D4} {_customer}: {_total:F2}";

    public static int IssuedCount() => _issued;

    public static decimal IssuedTotal() => _issuedTotal;
}
