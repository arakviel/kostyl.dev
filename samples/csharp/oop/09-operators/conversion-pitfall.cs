// Неявне перетворення в decimal змінює, який оператор * спрацює
Money ticket = new Money(80m);

var first = ticket * 3;
var second = 3 * ticket;

Console.WriteLine($"ticket * 3: {first.GetType().Name}");
Console.WriteLine($"3 * ticket: {second.GetType().Name} = {second}");

class Money
{
    public decimal Amount { get; }

    public Money(decimal amount) => Amount = amount;

    public static Money operator *(Money money, int count) =>
        new Money(money.Amount * count);

    public static implicit operator decimal(Money money) => money.Amount;
}
