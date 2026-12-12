// switch expression за значеннями перелічення
foreach (OrderStatus status in Enum.GetValues<OrderStatus>())
{
    Console.WriteLine($"{status}: {Describe(status)}");
}

string Describe(OrderStatus status) => status switch
{
    OrderStatus.New => "чекає на оплату",
    OrderStatus.Paid => "комплектується",
    OrderStatus.Shipped => "у дорозі",
    OrderStatus.Delivered => "отримано",
    _ => throw new ArgumentOutOfRangeException(nameof(status))
};

enum OrderStatus
{
    New,
    Paid,
    Shipped,
    Delivered
}
