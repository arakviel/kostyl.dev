// += викликає оператор + і присвоює змінній новий об'єкт
Money wallet = new Money(100m);
Money saved = wallet;

wallet += new Money(50m);

Console.WriteLine($"wallet = {wallet.Amount:F2}, saved = {saved.Amount:F2}");
Console.WriteLine($"той самий об'єкт: {ReferenceEquals(wallet, saved)}");

class Money
{
    public decimal Amount { get; }

    public Money(decimal amount) => Amount = amount;

    public static Money operator +(Money left, Money right) =>
        new Money(left.Amount + right.Amount);
}
