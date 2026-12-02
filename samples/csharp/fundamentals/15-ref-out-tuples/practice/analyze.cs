int[] withNegative = [4, 9, -2, 7, -5];
int[] allPositive = [3, 8, 1];

PrintReport("withNegative", withNegative);
PrintReport("allPositive", allPositive);

static void PrintReport(string name, int[] items)
{
    var (min, max, sum) = Analyze(items);
    Console.Write($"{name}: Min = {min}, Max = {max}, Sum = {sum}; ");
    if (TryFindFirstNegative(items, out int index))
        Console.WriteLine($"перше від'ємне — items[{index}] = {items[index]}");
    else
        Console.WriteLine($"від'ємних немає, index = {index}");
}

static (int Min, int Max, int Sum) Analyze(int[] items)
{
    int min = items[0], max = items[0], sum = 0;
    foreach (int item in items)
    {
        if (item < min) min = item;
        if (item > max) max = item;
        sum += item;
    }
    return (min, max, sum);
}

static bool TryFindFirstNegative(int[] items, out int index)
{
    for (int i = 0; i < items.Length; i++)
    {
        if (items[i] < 0)
        {
            index = i;
            return true;
        }
    }
    index = -1;
    return false;
}
