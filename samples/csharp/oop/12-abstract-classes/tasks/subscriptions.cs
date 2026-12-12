Subscription[] plans = [new Monthly(), new Yearly()];

foreach (Subscription plan in plans)
{
    Console.WriteLine(plan.Summary());
}

abstract class Subscription
{
    public abstract string Name { get; }

    public abstract decimal Price { get; }

    public abstract int Months { get; }

    public string Summary() => $"{Name}: {Price} грн, {Price / Months:F2} грн за місяць";
}

class Monthly : Subscription
{
    public override string Name => "місячна";

    public override decimal Price => 200;

    public override int Months => 1;
}

class Yearly : Subscription
{
    public override string Name => "річна";

    public override decimal Price => 1800;

    public override int Months => 12;
}
