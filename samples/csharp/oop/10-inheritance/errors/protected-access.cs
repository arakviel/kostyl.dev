// CS0272 і CS1540: межі доступу до protected
Account account = new Account();
account.Balance = 100m;

class Account
{
    public decimal Balance { get; protected set; }

    protected void Reset() => Balance = 0;
}

class SavingsAccount : Account
{
    public void Clear(Account other)
    {
        Reset();
        other.Reset();
    }
}
