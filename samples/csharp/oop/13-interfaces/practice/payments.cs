// Каса пробує способи оплати по черзі й не знає їхніх класів
IPayment[] methods = [new Bonus(150), new Card(1000), new Cash(500)];
Checkout checkout = new Checkout(methods);

checkout.Pay(100);
checkout.Pay(700);
checkout.Pay(400);
checkout.Pay(600);

interface IPayment
{
    string Name { get; }

    decimal Balance { get; }

    bool TryPay(decimal amount);
}

class Bonus : IPayment
{
    public Bonus(decimal balance) => Balance = balance;

    public string Name => "бонуси";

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

class Card : IPayment
{
    public Card(decimal balance) => Balance = balance;

    public string Name => "картка";

    public decimal Balance { get; private set; }

    public bool TryPay(decimal amount)
    {
        decimal total = amount * 1.01m;
        if (total > Balance)
        {
            return false;
        }

        Balance -= total;
        return true;
    }
}

class Cash : IPayment
{
    public Cash(decimal balance) => Balance = balance;

    public string Name => "готівка";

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

class Checkout
{
    private readonly IPayment[] _methods;

    public Checkout(IPayment[] methods) => _methods = methods;

    public void Pay(decimal amount)
    {
        foreach (IPayment method in _methods)
        {
            if (method.TryPay(amount))
            {
                Console.WriteLine($"{amount} грн: {method.Name}, залишок {method.Balance:F2}");
                return;
            }
        }

        Console.WriteLine($"{amount} грн: відмова");
    }
}
