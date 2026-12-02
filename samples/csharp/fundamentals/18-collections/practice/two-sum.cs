// Практичне завдання 3: пара чисел із заданою сумою за один прохід; Dictionary і HashSet
int[] numbers = [8, 3, 11, 5, 2, 9, 4];
int target = 13;

HashSet<int> seen = [];
foreach (int n in numbers)
{
    if (seen.Contains(target - n))
    {
        Console.WriteLine($"{target - n} + {n} = {target}");
        break;
    }
    seen.Add(n);
}

int[] withDuplicate = [4, 8, 1, 8, 3];
HashSet<int> met = [];
foreach (int n in withDuplicate)
{
    if (!met.Add(n))
    {
        Console.WriteLine($"перший дублікат: {n}");
        break;
    }
}
