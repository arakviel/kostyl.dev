// Читати можна всім, записувати — лише коду самого класу
Account account = new Account();
account.Deposit(500m);
account.Withdraw(120m);
Console.WriteLine($"баланс: {account.Balance:F2}");

class Account
{
    public decimal Balance { get; private set; }

    public void Deposit(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        if (amount > Balance)
        {
            throw new InvalidOperationException("недостатньо коштів");
        }
        Balance -= amount;
    }
}
