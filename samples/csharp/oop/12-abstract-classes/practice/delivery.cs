// Доставка: кожен спосіб рахує вартість по-своєму, а вибір найдешевшого спільний
Delivery[] options = [new Courier(), new PostOffice(), new ParcelLocker()];
double[] weights = [1.5, 8];

foreach (double weight in weights)
{
    Console.WriteLine($"посилка {weight} кг:");
    Delivery? cheapest = null;

    foreach (Delivery option in options)
    {
        if (!option.CanCarry(weight))
        {
            Console.WriteLine($"  {option.Name}: не приймає");
            continue;
        }

        Console.WriteLine($"  {option.Name}: {option.Cost(weight):F0} грн");

        if (cheapest is null || option.Cost(weight) < cheapest.Cost(weight))
        {
            cheapest = option;
        }
    }

    Console.WriteLine($"  найдешевше: {cheapest?.Name}");
}

abstract class Delivery
{
    public abstract string Name { get; }

    public virtual bool CanCarry(double weight) => true;

    public abstract decimal Cost(double weight);
}

class Courier : Delivery
{
    public override string Name => "кур'єр";

    public override decimal Cost(double weight) => 90 + 12 * (decimal)weight;
}

class PostOffice : Delivery
{
    public override string Name => "відділення";

    public override decimal Cost(double weight) => 50 + 10 * (decimal)weight;
}

class ParcelLocker : Delivery
{
    public override string Name => "поштомат";

    public override bool CanCarry(double weight) => weight <= 5;

    public override decimal Cost(double weight) => 55;
}
