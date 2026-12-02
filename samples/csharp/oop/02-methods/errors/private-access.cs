// CS0122: private-член видно лише всередині свого класу
Account account = new Account();
account._balance = 1_000_000;

class Account
{
    private decimal _balance;

    public decimal GetBalance() => _balance;
}
