// private діє на рівні класу: метод бачить private-поля будь-якого об'єкта свого класу
Account rich = new Account();
rich.Deposit(500);
Account poor = new Account();
poor.Deposit(50);

Console.WriteLine($"rich багатший за poor: {rich.IsRicherThan(poor)}");
Console.WriteLine($"poor багатший за rich: {poor.IsRicherThan(rich)}");

class Account
{
    private decimal _balance;

    public void Deposit(decimal amount)
    {
        _balance += amount;
    }

    public bool IsRicherThan(Account other)
    {
        return _balance > other._balance;      // чуже private-поле того самого класу
    }
}
