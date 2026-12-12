// protected set: баланс читають усі, а змінюють лише Account і похідні класи
SavingsAccount account = new SavingsAccount(1000m);
account.AddInterest(0.1m);
Console.WriteLine($"баланс: {account.Balance:F2}");

class Account
{
    public decimal Balance { get; protected set; }

    public Account(decimal balance) => Balance = balance;
}

class SavingsAccount : Account
{
    public SavingsAccount(decimal balance) : base(balance) { }

    public void AddInterest(decimal rate)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(rate);
        Balance += Balance * rate;
    }
}
