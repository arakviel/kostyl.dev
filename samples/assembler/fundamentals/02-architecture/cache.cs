using System.Diagnostics;

const int Count = 16 * 1024 * 1024;          // 16 М чисел по 4 байти = 64 МБ

var data = new int[Count];
var order = new int[Count];
for (var i = 0; i < Count; i++)
{
    data[i] = 1;
    order[i] = i;
}

Measure("по порядку", data, order);
new Random(1).Shuffle(order);                // ті самі індекси в випадковому порядку
Measure("навмання  ", data, order);

static void Measure(string name, int[] data, int[] order)
{
    var best = double.MaxValue;
    long sum = 0;
    for (var run = 0; run < 5; run++)
    {
        sum = 0;
        var watch = Stopwatch.StartNew();
        foreach (var index in order)
        {
            sum += data[index];
        }
        best = Math.Min(best, watch.Elapsed.TotalMilliseconds);
    }
    Console.WriteLine($"{name}: сума {sum}, найкращий час {best:F0} мс");
}
