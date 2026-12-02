// Конструктор копіювання: автоматичного немає, його пишуть вручну
Order original = new Order("Олена");
original.Add("хліб");
original.Add("молоко");

Order copy = new Order(original);
copy.Add("сир");
Console.WriteLine($"original: {original.Describe()}");
Console.WriteLine($"copy:     {copy.Describe()}");

// той самий конструктор, але список скопійовано як посилання
ShallowOrder shallowOriginal = new ShallowOrder("Тарас");
shallowOriginal.Add("чай");
ShallowOrder shallowCopy = new ShallowOrder(shallowOriginal);
shallowCopy.Add("кава");
Console.WriteLine($"shallow original: {shallowOriginal.Describe()}");
Console.WriteLine($"shallow copy:     {shallowCopy.Describe()}");

class Order
{
    private string _customer;
    private List<string> _items = [];

    public Order(string customer)
    {
        _customer = customer;
    }

    // глибока копія: новий список з тими самими елементами
    public Order(Order other)
    {
        _customer = other._customer;
        _items = new List<string>(other._items);
    }

    public void Add(string item)
    {
        _items.Add(item);
    }

    public string Describe()
    {
        return $"{_customer}: {string.Join(", ", _items)}";
    }
}

class ShallowOrder
{
    private string _customer;
    private List<string> _items = [];

    public ShallowOrder(string customer)
    {
        _customer = customer;
    }

    // поверхнева копія: обидва об'єкти вказують на один список
    public ShallowOrder(ShallowOrder other)
    {
        _customer = other._customer;
        _items = other._items;
    }

    public void Add(string item)
    {
        _items.Add(item);
    }

    public string Describe()
    {
        return $"{_customer}: {string.Join(", ", _items)}";
    }
}
