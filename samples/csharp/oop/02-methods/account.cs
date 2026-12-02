// Інкапсуляція: стан приховано в private, зміни — лише через методи з перевірками
Account account = new Account();
account.owner = "Олена";

account.Deposit(100);
account.Withdraw(30);
Console.WriteLine($"{account.owner}: баланс {account.GetBalance()}");

try
{
    account.Withdraw(500);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"відмова: {ex.Message}");
}

try
{
    account.Deposit(-5);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"відмова: {ex.Message.ReplaceLineEndings(" ")}");
}

account.PrintHistory();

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
            throw new InvalidOperationException($"недостатньо коштів: на рахунку {_balance}, потрібно {amount}");
        }
        _balance -= amount;
        Log($"-{amount}");
    }

    public decimal GetBalance() => _balance;

    public void PrintHistory()
    {
        Console.WriteLine($"операції: {string.Join(", ", _history)}");
    }

    private void Log(string entry)
    {
        _history.Add(entry);
    }
}
