// Практичне завдання 2: переказ між рахунками, інваріант «баланс не від'ємний»
Account alice = new Account();
alice.owner = "Олена";
alice.Deposit(500);

Account bob = new Account();
bob.owner = "Тарас";
bob.Deposit(100);

Account.Transfer(alice, bob, 200);
Console.WriteLine($"{alice.owner}: {alice.GetBalance()}, {bob.owner}: {bob.GetBalance()}");

try
{
    Account.Transfer(alice, bob, 1000);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"відмова: {ex.Message}");
}
Console.WriteLine($"{alice.owner}: {alice.GetBalance()}, {bob.owner}: {bob.GetBalance()}");

try
{
    Account.Transfer(alice, alice, 10);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"відмова: {ex.Message}");
}
alice.PrintHistory();
bob.PrintHistory();

class Account
{
    public string owner = "";
    private decimal _balance;
    private List<string> _history = [];

    public void Deposit(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        _balance += amount;
        Log($"+{amount}");
    }

    public void Withdraw(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        if (amount > _balance)
        {
            throw new InvalidOperationException($"на рахунку {owner} лише {_balance}, потрібно {amount}");
        }
        _balance -= amount;
        Log($"-{amount}");
    }

    public static void Transfer(Account from, Account to, decimal amount)
    {
        if (ReferenceEquals(from, to))
        {
            throw new ArgumentException("рахунок відправника збігається з рахунком отримувача");
        }
        from.Withdraw(amount);       // якщо не вистачає коштів, виняток зупинить переказ до Deposit
        to.Deposit(amount);
    }

    public decimal GetBalance() => _balance;

    public void PrintHistory()
    {
        Console.WriteLine($"{owner}: {string.Join(", ", _history)}");
    }

    private void Log(string entry)
    {
        _history.Add(entry);
    }
}
