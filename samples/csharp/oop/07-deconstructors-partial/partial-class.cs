// Один клас, оголошений двома частинами
Account account = new Account("Олена");
account.Deposit(500m);
account.Print();

partial class Account
{
    private decimal _balance;

    public string Owner { get; }

    public Account(string owner)
    {
        Owner = owner;
    }

    public void Deposit(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        _balance += amount;
    }
}

partial class Account
{
    public void Print()
    {
        Console.WriteLine($"{Owner}: {_balance:F2}");
    }
}
