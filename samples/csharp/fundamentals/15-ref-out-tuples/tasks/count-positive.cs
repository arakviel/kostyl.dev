Console.WriteLine($"CountPositive()              = {CountPositive()}");
Console.WriteLine($"CountPositive(5, -1, 0, 8)   = {CountPositive(5, -1, 0, 8)}");

int[] values = [-3, 4, 4];
Console.WriteLine($"CountPositive(values)        = {CountPositive(values)}");

static int CountPositive(params int[] numbers)
{
    int count = 0;
    foreach (int number in numbers)
    {
        if (number > 0)
            count++;
    }
    return count;
}
