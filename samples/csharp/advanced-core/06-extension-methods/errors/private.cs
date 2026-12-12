// Розширення бачить тільки те, що й будь-який сторонній код
Account account = new Account();
Console.WriteLine(account.Peek());

class Account
{
    private int _balance = 500;

    public int Id => _balance > 0 ? 1 : 0;
}

static class AccountExtensions
{
    public static int Peek(this Account account) => account._balance;
}
