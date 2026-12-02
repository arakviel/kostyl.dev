int[] data = [4, -2, 9, 0, 7];

// повернення двох значень кортежем
(int Min, int Max) range = MinMax(data);
Console.WriteLine($"MinMax: {range.Min}..{range.Max}");

// деконструкція результату: імена змінних вільні
var (low, high) = MinMax(data);
Console.WriteLine($"low = {low}, high = {high}");

// обмін без допоміжної змінної
int x = 1, y = 2;
(x, y) = (y, x);
Console.WriteLine($"після обміну: x = {x}, y = {y}");

// кілька присвоєнь одночасно: числа Фібоначчі
(int prev, int next) = (0, 1);
Console.Write("Фібоначчі:");
for (int i = 0; i < 10; i++)
{
    Console.Write($" {prev}");
    (prev, next) = (next, prev + next);
}
Console.WriteLine();

// результат-успіх і значення в одному кортежі
(bool ok, int value) = ParsePositive("17");
Console.WriteLine($"ParsePositive(\"17\") = ({ok}, {value})");
Console.WriteLine($"ParsePositive(\"-3\") = {ParsePositive("-3")}");

static (int Min, int Max) MinMax(int[] items)
{
    int min = items[0], max = items[0];
    foreach (int item in items)
    {
        if (item < min) min = item;
        if (item > max) max = item;
    }
    return (min, max);
}

static (bool Ok, int Value) ParsePositive(string text) =>
    int.TryParse(text, out int n) && n > 0 ? (true, n) : (false, 0);
