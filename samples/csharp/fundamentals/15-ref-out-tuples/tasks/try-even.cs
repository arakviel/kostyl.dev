int[] first = [3, 5, 8, 11];
int[] second = [1, 3, 5];

Report(first);
Report(second);

static void Report(int[] items)
{
    if (TryFirstEven(items, out int even))
        Console.WriteLine($"перше парне: {even}");
    else
        Console.WriteLine($"парних немає, even = {even}");
}

static bool TryFirstEven(int[] items, out int value)
{
    foreach (int item in items)
    {
        if (item % 2 == 0)
        {
            value = item;
            return true;
        }
    }
    value = 0;
    return false;
}
