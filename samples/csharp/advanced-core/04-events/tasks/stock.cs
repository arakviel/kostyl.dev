// Склад повідомляє стару й нову кількість
Stock stock = new Stock("Кава", 10);

stock.QuantityChanged += Listeners.Journal;
stock.QuantityChanged += Listeners.LowStock;

stock.Take(4);
stock.Take(4);

class QuantityChangedEventArgs : EventArgs
{
    public QuantityChangedEventArgs(int before, int after)
    {
        Before = before;
        After = after;
    }

    public int Before { get; }

    public int After { get; }
}

class Stock
{
    public Stock(string product, int quantity)
    {
        Product = product;
        Quantity = quantity;
    }

    public string Product { get; }

    public int Quantity { get; private set; }

    public event EventHandler<QuantityChangedEventArgs>? QuantityChanged;

    public void Take(int count)
    {
        int before = Quantity;
        Quantity -= count;
        QuantityChanged?.Invoke(this, new QuantityChangedEventArgs(before, Quantity));
    }
}

static class Listeners
{
    public static void Journal(object? sender, QuantityChangedEventArgs e) =>
        Console.WriteLine($"було {e.Before}, стало {e.After}");

    public static void LowStock(object? sender, QuantityChangedEventArgs e)
    {
        if (e.After < 3 && sender is Stock stock)
        {
            Console.WriteLine($"замовити: {stock.Product}");
        }
    }
}
