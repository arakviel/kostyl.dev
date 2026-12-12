// Операнди різних типів: для кожного порядку потрібен свій оператор
Money ticket = new Money(80m);

Money group = ticket * 3;
Money family = 4 * ticket;
Console.WriteLine($"{group.Amount:F2} і {family.Amount:F2}");

class Money
{
    public decimal Amount { get; }

    public Money(decimal amount) => Amount = amount;

    public static Money operator *(Money money, int count) =>
        new Money(money.Amount * count);

    public static Money operator *(int count, Money money) => money * count;
}
