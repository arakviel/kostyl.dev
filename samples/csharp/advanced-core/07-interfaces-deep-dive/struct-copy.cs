// Реалізація за замовчуванням працює з копією структури
Plain plain = new Plain();
Own own = new Own();

Grow(ref plain);
Grow(ref own);

Console.WriteLine($"без власного Add: {plain.Count}");
Console.WriteLine($"з власним Add: {own.Count}");

static void Grow<T>(ref T counter) where T : ICounter
{
    counter.Add();
    counter.Add();
}

interface ICounter
{
    void Increment();

    void Add() => Increment();
}

struct Plain : ICounter
{
    public int Count { get; private set; }

    public void Increment() => Count++;
}

struct Own : ICounter
{
    public int Count { get; private set; }

    public void Increment() => Count++;

    public void Add() => Increment();
}
