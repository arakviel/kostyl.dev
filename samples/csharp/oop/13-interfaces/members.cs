// Інтерфейс описує властивості й методи; як зберігати дані, вирішує клас
IAccount[] accounts = [new Wallet("Ірина", 500), new GiftCard(200)];

foreach (IAccount account in accounts)
{
    bool paid = account.TryPay(300);
    Console.WriteLine($"{account.Title}: {(paid ? "оплачено" : "не вистачає")}, залишок {account.Balance}");
}

interface IAccount
{
    string Title { get; }

    decimal Balance { get; }

    bool TryPay(decimal amount);
}

class Wallet : IAccount
{
    private readonly string _owner;

    public Wallet(string owner, decimal balance)
    {
        _owner = owner;
        Balance = balance;
    }

    public string Title => $"гаманець ({_owner})";

    public decimal Balance { get; private set; }

    public bool TryPay(decimal amount)
    {
        if (amount > Balance)
        {
            return false;
        }

        Balance -= amount;
        return true;
    }
}

class GiftCard : IAccount
{
    public GiftCard(decimal value) => Balance = value;

    public string Title => "подарункова картка";

    public decimal Balance { get; private set; }

    // картка одноразова: після оплати залишок згорає
    public bool TryPay(decimal amount)
    {
        if (amount > Balance)
        {
            return false;
        }

        Balance = 0;
        return true;
    }
}
