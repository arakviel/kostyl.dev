// Перелічення дає імена набору цілих констант
OrderStatus status = OrderStatus.New;
Console.WriteLine($"{status} = {(int)status}");

status = OrderStatus.Shipped;
Console.WriteLine($"{status} = {(int)status}");
Console.WriteLine(status > OrderStatus.Paid);

status++;
Console.WriteLine(status);

enum OrderStatus
{
    New,
    Paid,
    Shipped,
    Delivered
}
