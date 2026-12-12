// Приведення не перевіряє, чи є таке значення серед імен
OrderStatus known = (OrderStatus)2;
OrderStatus unknown = (OrderStatus)42;
OrderStatus empty = default;

Console.WriteLine($"{known}, {unknown}, {empty}");
Console.WriteLine(Enum.IsDefined(known));
Console.WriteLine(Enum.IsDefined(unknown));

enum OrderStatus
{
    New,
    Paid,
    Shipped,
    Delivered
}
