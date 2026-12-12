// Швидкість generic math проти звичайного коду (запускайте з -c Release)
using System.Diagnostics;
using System.Numerics;

int[] data = new int[10_000_000];

for (int i = 0; i < data.Length; i++)
{
    data[i] = i % 10;
}

for (int round = 1; round <= 5; round++)
{
    Stopwatch watch = Stopwatch.StartNew();
    long first = 0;

    for (int k = 0; k < 10; k++)
    {
        first += SumInt(data);
    }

    long direct = watch.ElapsedMilliseconds;
    watch.Restart();
    long second = 0;

    for (int k = 0; k < 10; k++)
    {
        second += Sum(data);
    }

    Console.WriteLine($"прохід {round}: int {direct} мс, generic {watch.ElapsedMilliseconds} мс, суми {first} і {second}");
}

static int SumInt(int[] values)
{
    int total = 0;

    foreach (int value in values)
    {
        total += value;
    }

    return total;
}

static T Sum<T>(T[] values) where T : INumber<T>
{
    T total = T.Zero;

    foreach (T value in values)
    {
        total += value;
    }

    return total;
}
