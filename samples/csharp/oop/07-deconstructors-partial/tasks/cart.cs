// Розв'язок «Спробуйте: кошик із двох частин»
Cart cart = new Cart();
cart.Add("книга", 350m);
cart.Add("зошит", 40m);
cart.Print();

partial class Cart
{
    private readonly List<string> _items = [];
    private decimal _total;

    public void Add(string item, decimal price)
    {
        _items.Add(item);
        _total += price;
    }
}

partial class Cart
{
    public void Print()
    {
        Console.WriteLine($"товари: {string.Join(", ", _items)}");
        Console.WriteLine($"разом: {_total:F2}");
    }
}
