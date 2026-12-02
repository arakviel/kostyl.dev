// Усі поля public: будь-який код може зламати стан об'єкта
Account account = new Account();
account.owner = "Олена";
account.balance = 100;

account.balance -= 500;       // ніхто не перевіряє, чи вистачає грошей
Console.WriteLine($"{account.owner}: баланс {account.balance}");

class Account
{
    public string owner = "";
    public decimal balance;
}
