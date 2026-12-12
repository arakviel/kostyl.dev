// Рахунок повідомляє про зміни балансу і про відмови
Account account = new Account();

account.BalanceChanged += Messages.Balance;
account.Rejected += Messages.Rejected;

account.Deposit(500);
account.Withdraw(120);
account.Withdraw(1000);

class BalanceEventArgs : EventArgs
{
    public BalanceEventArgs(decimal amount, decimal balance)
    {
        Amount = amount;
        Balance = balance;
    }

    public decimal Amount { get; }

    public decimal Balance { get; }
}

class Account
{
    private decimal _balance;

    public event EventHandler<BalanceEventArgs>? BalanceChanged;

    public event EventHandler<BalanceEventArgs>? Rejected;

    public void Deposit(decimal amount) => Change(amount);

    public void Withdraw(decimal amount) => Change(-amount);

    private void Change(decimal amount)
    {
        if (_balance + amount < 0)
        {
            Rejected?.Invoke(this, new BalanceEventArgs(amount, _balance));
            return;
        }

        _balance += amount;
        BalanceChanged?.Invoke(this, new BalanceEventArgs(amount, _balance));
    }
}

static class Messages
{
    public static void Balance(object? sender, BalanceEventArgs e) =>
        Console.WriteLine($"операція {e.Amount}, баланс {e.Balance}");

    public static void Rejected(object? sender, BalanceEventArgs e) =>
        Console.WriteLine($"відмова: {e.Amount}, на рахунку {e.Balance}");
}
