// Практичне завдання 3: рахунки з protected set
SavingsAccount savings = new SavingsAccount(1000m);
savings.Deposit(500m);
savings.AddInterest(0.1m);

CreditAccount credit = new CreditAccount(200m, 1000m);
credit.Borrow(700m);

Account[] accounts = [savings, credit];
foreach (Account account in accounts)
{
    Console.WriteLine($"{account.GetType().Name}: {account.Balance:F2}");
}

try
{
    credit.Borrow(600m);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}

class Account
{
    public decimal Balance { get; protected set; }

    public Account(decimal balance) => Balance = balance;

    public void Deposit(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        Balance += amount;
    }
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

class CreditAccount : Account
{
    public decimal Limit { get; }

    public CreditAccount(decimal balance, decimal limit) : base(balance) => Limit = limit;

    public void Borrow(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        if (Balance - amount < -Limit)
        {
            throw new InvalidOperationException("перевищено кредитний ліміт");
        }
        Balance -= amount;
    }
}
