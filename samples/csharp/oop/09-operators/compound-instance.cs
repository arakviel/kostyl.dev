// C# 14: власні +=, -= і ++ змінюють сам об'єкт
Wallet wallet = new Wallet(100m);
Wallet saved = wallet;

wallet += 50m;
wallet -= 20m;
wallet++;

Console.WriteLine($"wallet = {wallet.Balance:F2}, saved = {saved.Balance:F2}");
Console.WriteLine($"той самий об'єкт: {ReferenceEquals(wallet, saved)}");

Wallet next = wallet + 10m;
Console.WriteLine($"next = {next.Balance:F2}, wallet = {wallet.Balance:F2}");

class Wallet
{
    public decimal Balance { get; private set; }

    public Wallet(decimal balance) => Balance = balance;

    public static Wallet operator +(Wallet wallet, decimal amount) =>
        new Wallet(wallet.Balance + amount);

    public void operator +=(decimal amount) => Balance += amount;

    public void operator -=(decimal amount) => Balance -= amount;

    public void operator ++() => Balance++;
}
