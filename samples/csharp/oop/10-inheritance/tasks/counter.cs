// Розв'язок «Спробуйте: лічильник зі скиданням»
ResettableCounter counter = new ResettableCounter();
counter.Increment();
counter.Increment();
Console.WriteLine($"до скидання: {counter.Value}");

counter.Reset();
Console.WriteLine($"після скидання: {counter.Value}");

class Counter
{
    public int Value { get; protected set; }

    public void Increment() => Value++;
}

class ResettableCounter : Counter
{
    public void Reset() => Value = 0;
}
