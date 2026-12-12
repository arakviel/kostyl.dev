// Узагальнений віртуальний метод у запечатаному класі (запускайте з -c Release)
const int Calls = 100_000_000;
Meter meter = new Meter();
long total = 0;

for (int round = 1; round <= 5; round++)
{
    var watch = System.Diagnostics.Stopwatch.StartNew();

    for (int i = 0; i < Calls; i++)
    {
        total += meter.Measure(i);
    }

    Console.WriteLine($"прохід {round}: {watch.ElapsedMilliseconds} мс");
}

Console.WriteLine(total);

abstract class Source
{
    public abstract int Measure<T>(T value);
}

sealed class Meter : Source
{
    public override int Measure<T>(T value) => value is int number ? number & 1 : 0;
}
