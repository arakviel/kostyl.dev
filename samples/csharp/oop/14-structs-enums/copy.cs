// Структура копіюється під час присвоєння й передавання в метод
Counter original = new Counter { Value = 1 };
Counter copy = original;
copy.Value = 2;
Console.WriteLine($"присвоєння: {original.Value} і {copy.Value}");

Increase(original);
Console.WriteLine($"після Increase: {original.Value}");

IncreaseRef(ref original);
Console.WriteLine($"після IncreaseRef: {original.Value}");

Counter[] counters = [original];
counters[0].Value = 10;
Console.WriteLine($"масив: {counters[0].Value}, original: {original.Value}");

void Increase(Counter counter) => counter.Value++;

void IncreaseRef(ref Counter counter) => counter.Value++;

struct Counter
{
    public int Value { get; set; }
}
