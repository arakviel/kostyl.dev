Console.WriteLine($"Sum()         = {Sum()}");
Console.WriteLine($"Sum(5)        = {Sum(5)}");
Console.WriteLine($"Sum(1, 2, 3)  = {Sum(1, 2, 3)}");
Console.WriteLine($"Sum([4, 5, 6]) = {Sum([4, 5, 6])}");

int[] ready = [7, 8];
Console.WriteLine($"Sum(ready)    = {Sum(ready)}");

Console.WriteLine(Join("-", "a", "b", "c"));
Console.WriteLine(Format("{0} + {1} = {2}", 1, 2, 3));

// готовий масив передається без копіювання: метод бачить ті самі елементи
int[] values = [1, 2, 3];
Zero(values);
Console.WriteLine($"після Zero(values): {string.Join(", ", values)}");
// окремі аргументи: метод працює з новим масивом
int p = 1, q = 2;
Zero(p, q);
Console.WriteLine($"після Zero(p, q): p = {p}, q = {q}");

static int Sum(params int[] numbers)
{
    int sum = 0;
    foreach (int number in numbers)
        sum += number;
    return sum;
}

static string Join(string separator, params string[] parts) => string.Join(separator, parts);

static string Format(string template, params object[] args) => string.Format(template, args);

static void Zero(params int[] items)
{
    for (int i = 0; i < items.Length; i++)
        items[i] = 0;
}
