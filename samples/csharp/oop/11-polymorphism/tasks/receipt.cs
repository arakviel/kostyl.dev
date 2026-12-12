Item[] items = [new Item("зошит", 25), new DiscountItem("ручка", 40, 10)];
decimal total = 0;

foreach (Item item in items)
{
    Console.WriteLine(item.Line());
    total += item.Cost;
}

Console.WriteLine($"разом: {total} грн");

class Item
{
    public string Name { get; }

    public decimal Price { get; }

    public Item(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public virtual decimal Cost => Price;

    public virtual string Line() => $"{Name}: {Cost} грн";
}

class DiscountItem : Item
{
    public int Percent { get; }

    public DiscountItem(string name, decimal price, int percent) : base(name, price) => Percent = percent;

    public override decimal Cost => Price - Price * Percent / 100;

    public override string Line() => $"{base.Line()} (знижка {Percent}%)";
}
