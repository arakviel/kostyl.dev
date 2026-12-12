// Додавання через метод: кожна операція — виклик з крапкою
Money food = new Money(250m);
Money taxi = new Money(120m);
Money coffee = new Money(65m);

Money total = food.Add(taxi).Add(coffee);
Console.WriteLine($"разом: {total.Amount:F2}");

class Money
{
    public decimal Amount { get; }

    public Money(decimal amount) => Amount = amount;

    public Money Add(Money other) => new Money(Amount + other.Amount);
}
