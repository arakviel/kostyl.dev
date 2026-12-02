// Розв'язок «Спробуйте: лічильник»
Counter clicks = new Counter();
Counter visits = new Counter();

clicks.Increment();
clicks.Increment();
clicks.Add(10);
visits.Add(3);

Console.WriteLine($"clicks: {clicks.count}");
Console.WriteLine($"visits: {visits.count}");

clicks.Reset();
Console.WriteLine($"clicks після Reset: {clicks.count}");
Console.WriteLine($"visits не змінився: {visits.count}");

class Counter
{
    public int count;

    public void Increment()
    {
        count++;
    }

    public void Add(int amount)
    {
        count += amount;
    }

    public void Reset()
    {
        count = 0;
    }
}
