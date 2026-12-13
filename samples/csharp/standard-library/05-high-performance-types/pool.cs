// ArrayPool: взяти масив у пулі, попрацювати, повернути
using System.Buffers;

int[] rented = ArrayPool<int>.Shared.Rent(100);

try
{
    Console.WriteLine($"просили 100, отримали {rented.Length}");

    Span<int> numbers = rented.AsSpan(0, 100);

    for (int i = 0; i < numbers.Length; i++)
    {
        numbers[i] = i + 1;
    }

    int sum = 0;

    foreach (int number in numbers)
    {
        sum += number;
    }

    Console.WriteLine($"сума: {sum}");
}
finally
{
    ArrayPool<int>.Shared.Return(rented);
}
