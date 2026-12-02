namespace Bank.Core;

public class Account
{
    public string owner = "";
    internal int auditNumber = 42;          // видно лише всередині Bank.Core
    private decimal _balance;

    public void Deposit(decimal amount)
    {
        _balance += amount;
        AuditLog.Write($"{owner}: +{amount}, номер аудиту {auditNumber}");
    }

    public decimal GetBalance() => _balance;
}

// без модифікатора: тип верхнього рівня за замовчуванням internal
class AuditLog
{
    public static void Write(string text)
    {
        Console.WriteLine($"[audit] {text}");
    }
}
