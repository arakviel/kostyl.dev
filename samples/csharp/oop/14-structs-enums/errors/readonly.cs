Money price = new Money(100);
Console.WriteLine(price.Amount);

readonly struct Money
{
    private int _changes;

    public decimal Amount { get; }

    public Money(decimal amount) => Amount = amount;
}
