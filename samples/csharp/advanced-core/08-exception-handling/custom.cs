// Власний тип винятку несе дані, потрібні обробнику
Account account = new Account(500);

try
{
    account.Withdraw(200);
    account.Withdraw(450);
}
catch (InsufficientFundsException ex)
{
    Console.WriteLine(ex.Message);
    Console.WriteLine($"не вистачає: {ex.Shortage} грн");
}

class InsufficientFundsException : Exception
{
    public InsufficientFundsException(int balance, int amount)
        : base($"на рахунку {balance} грн, потрібно {amount} грн")
    {
        Shortage = amount - balance;
    }

    public int Shortage { get; }
}

class Account
{
    private int _balance;

    public Account(int balance) => _balance = balance;

    public void Withdraw(int amount)
    {
        if (amount > _balance)
        {
            throw new InsufficientFundsException(_balance, amount);
        }

        _balance -= amount;
        Console.WriteLine($"знято {amount} грн, лишилось {_balance} грн");
    }
}
