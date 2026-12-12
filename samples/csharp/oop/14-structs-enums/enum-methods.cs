// Методи для перелічення живуть у статичному класі
OrderStatus status = OrderStatus.Paid;

Console.WriteLine(OrderStatusRules.CanCancel(status));
Console.WriteLine(status.CanCancel());
Console.WriteLine(status.Next());
Console.WriteLine(status.Next().CanCancel());

enum OrderStatus
{
    New,
    Paid,
    Shipped,
    Delivered
}

static class OrderStatusRules
{
    public static bool CanCancel(this OrderStatus status) =>
        status == OrderStatus.New || status == OrderStatus.Paid;

    public static OrderStatus Next(this OrderStatus status) =>
        status == OrderStatus.Delivered ? status : status + 1;
}
