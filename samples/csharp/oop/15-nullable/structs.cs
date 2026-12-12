// ? працює з будь-якою структурою й переліченням, а оператори структури враховують null
Money price = new Money(200);
Money? delivery = new Money(50);
Money? bonus = null;

Money? total = price + delivery;
Money? unknown = price + bonus;

Console.WriteLine(total?.ToString() ?? "суми немає");
Console.WriteLine(unknown?.ToString() ?? "суми немає");
Console.WriteLine(total?.Amount);

OrderStatus? status = null;
Console.WriteLine(Describe(status));
Console.WriteLine(Describe(OrderStatus.Paid));

string Describe(OrderStatus? value) => value switch
{
    null => "статус невідомий",
    OrderStatus.New => "нове",
    OrderStatus.Paid => "оплачене",
    _ => "відправлене"
};

enum OrderStatus
{
    New,
    Paid,
    Shipped
}

readonly record struct Money(decimal Amount)
{
    public static Money operator +(Money left, Money right) => new Money(left.Amount + right.Amount);

    public override string ToString() => $"{Amount} грн";
}
