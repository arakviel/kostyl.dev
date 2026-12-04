// CS0191: readonly-поле не можна записати поза конструктором
Account account = new Account(100m);
account.Rename();

class Account
{
    private readonly decimal _balance;

    public Account(decimal start)
    {
        _balance = start;
    }

    public void Rename()
    {
        _balance = 0m;
    }
}
