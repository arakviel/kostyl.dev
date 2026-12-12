OrderStatus status = 2;
int code = OrderStatus.Paid;
OrderStatus text = "Paid";

Console.WriteLine($"{status} {code} {text}");

enum OrderStatus
{
    New,
    Paid
}
