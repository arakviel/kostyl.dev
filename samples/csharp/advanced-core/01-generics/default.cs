// default(T): значення за замовчуванням для будь-якого типу
Show<int>();
Show<bool>();
Show<string>();
Show<Point>();
Show<int?>();

static void Show<T>()
{
    T? value = default;
    string text = value is null ? "null" : $"{value}";
    Console.WriteLine($"{typeof(T).Name,-10} {text}");
}

record struct Point(int X, int Y);
