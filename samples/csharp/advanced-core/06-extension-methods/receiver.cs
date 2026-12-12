// Структура передається копією, this ref — самою змінною
Counter counter = new Counter();

counter.Bump();
Console.WriteLine(counter.Value);

counter.BumpInPlace();
Console.WriteLine(counter.Value);

struct Counter
{
    public int Value { get; set; }
}

static class CounterExtensions
{
    public static void Bump(this Counter counter) => counter.Value++;

    public static void BumpInPlace(this ref Counter counter) => counter.Value++;
}
