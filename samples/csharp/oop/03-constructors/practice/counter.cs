// Практичне завдання 3: первинний конструктор і перевірка параметрів
Counter odd = new Counter(1, 2);
Counter countdown = new Counter(5, -1);

Console.WriteLine($"odd:       {odd.Next()}, {odd.Next()}, {odd.Next()}");
Console.WriteLine($"countdown: {countdown.Next()}, {countdown.Next()}, {countdown.Next()}");

try
{
    new Counter(0, 0);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"відмова: {ex.Message}");
}

class Counter(int start, int step)
{
    public int step = CheckStep(step);
    private int _current = start;

    public int Next()
    {
        int value = _current;
        _current += step;
        return value;
    }

    private static int CheckStep(int step)
    {
        if (step == 0)
        {
            throw new ArgumentException("крок не може бути нулем");
        }
        return step;
    }
}
