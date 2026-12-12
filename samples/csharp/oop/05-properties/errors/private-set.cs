// CS0272: set закритий, тому записати властивість ззовні не можна
Account account = new Account();
account.Balance = 1_000_000m;

class Account
{
    public decimal Balance { get; private set; }
}
