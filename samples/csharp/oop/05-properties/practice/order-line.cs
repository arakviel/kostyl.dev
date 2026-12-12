// Практичне завдання 2: рядок замовлення
OrderLine line = new OrderLine { Product = "Клавіатура", Price = 1250m, Quantity = 2 };
Console.WriteLine($"{line.Product}: {line.Quantity} x {line.Price:F2} = {line.Total:F2}");

line.Quantity = 3;
Console.WriteLine($"{line.Product}: {line.Quantity} x {line.Price:F2} = {line.Total:F2}");

try
{
    OrderLine broken = new OrderLine { Product = "Миша", Price = 400m, Quantity = 0 };
    Console.WriteLine(broken.Total);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"рядок не створено: кількість {ex.ActualValue}");
}

class OrderLine
{
    public required string Product { get; init; }

    public required decimal Price
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            field = value;
        }
    }

    public required int Quantity
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            field = value;
        }
    }

    public decimal Total => Price * Quantity;
}
