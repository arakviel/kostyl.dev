int[] marks = [7, 10, 4, 12, 9];

var stats = Analyze(marks);
Console.WriteLine($"Min = {stats.Min}, Max = {stats.Max}, Sum = {stats.Sum}");

var (min, max, sum) = Analyze(marks);
Console.WriteLine($"деконструкція: {min}, {max}, {sum}");

(int lowest, _, _) = Analyze([5, 1, 9]);
Console.WriteLine($"лише мінімум: {lowest}");

static (int Min, int Max, int Sum) Analyze(int[] items)
{
    int min = items[0], max = items[0], sum = 0;
    foreach (int item in items)
    {
        min = Math.Min(min, item);
        max = Math.Max(max, item);
        sum += item;
    }
    return (min, max, sum);
}
