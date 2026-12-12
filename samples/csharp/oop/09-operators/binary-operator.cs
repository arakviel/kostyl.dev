// Власні оператори + і - для класу
Money food = new Money(250m);
Money taxi = new Money(120m);
Money discount = new Money(20m);

Money total = food + taxi - discount;
Console.WriteLine($"разом: {total.Amount:F2}");
Console.WriteLine($"food: {food.Amount:F2}, taxi: {taxi.Amount:F2}");

class Money
{
    public decimal Amount { get; }

    public Money(decimal amount) => Amount = amount;

    public static Money operator +(Money left, Money right) =>
        new Money(left.Amount + right.Amount);

    public static Money operator -(Money left, Money right) =>
        new Money(left.Amount - right.Amount);
}
