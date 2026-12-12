// Абстрактний клас реалізує спільну частину інтерфейсу, решту — нащадки
IPrintable[] items = [new Invoice(1200), new Receipt(80)];

foreach (IPrintable item in items)
{
    item.Print();
}

interface IPrintable
{
    string Title { get; }

    void Print();
}

abstract class Document : IPrintable
{
    private readonly decimal _total;

    protected Document(decimal total) => _total = total;

    public abstract string Title { get; }

    public void Print() => Console.WriteLine($"{Title}: {_total} грн");
}

class Invoice : Document
{
    public Invoice(decimal total) : base(total) { }

    public override string Title => "рахунок";
}

class Receipt : Document
{
    public Receipt(decimal total) : base(total) { }

    public override string Title => "квитанція";
}
