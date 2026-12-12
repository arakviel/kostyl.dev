// Абстрактний клас тримає спільний стан і код, а правило комісії лишає похідним
Account[] accounts = [new CardAccount("Ірина"), new SavingsAccount("Павло")];

foreach (Account account in accounts)
{
    account.Deposit(1000);
    bool done = account.Withdraw(200);
    Console.WriteLine($"{account.Owner}: зняття {(done ? "виконано" : "відхилено")}, залишок {account.Balance:F2}");
}

abstract class Account
{
    public string Owner { get; }

    public decimal Balance { get; private set; }

    protected Account(string owner) => Owner = owner;

    public void Deposit(decimal amount) => Balance += amount;

    public bool Withdraw(decimal amount)
    {
        decimal total = amount + Fee(amount);
        if (total > Balance)
        {
            return false;
        }

        Balance -= total;
        return true;
    }

    protected abstract decimal Fee(decimal amount);
}

class CardAccount : Account
{
    public CardAccount(string owner) : base(owner) { }

    protected override decimal Fee(decimal amount) => 0;
}

class SavingsAccount : Account
{
    public SavingsAccount(string owner) : base(owner) { }

    protected override decimal Fee(decimal amount) => amount * 0.02m;
}
