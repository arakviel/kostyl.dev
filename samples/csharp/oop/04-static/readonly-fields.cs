// readonly: поле можна записати лише в оголошенні або в конструкторі
Invoice first = new Invoice("Олена", 1000m);
Invoice second = new Invoice("Тарас", 250m);

Console.WriteLine(first.Describe());
Console.WriteLine(second.Describe());

first.AddPayment(400m);
Console.WriteLine($"після оплати: {first.Describe()}");

class Invoice
{
    private static int _last;
    private readonly int _number;
    private readonly string _customer;
    private readonly decimal _total;
    private readonly decimal _vatRate = 0.2m;
    private decimal _paid;

    public Invoice(string customer, decimal amount)
    {
        _last++;
        _number = _last;
        _customer = customer;
        _total = amount + amount * _vatRate;
    }

    public void AddPayment(decimal amount)
    {
        _paid += amount;
    }

    public string Describe() => $"№{_number} {_customer}: до сплати {_total:F2}, сплачено {_paid:F2}";
}
