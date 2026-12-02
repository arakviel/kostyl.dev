// 1. ref: параметр — псевдонім змінної викликача
int a = 1, b = 2;
Swap(ref a, ref b);
Console.WriteLine($"після Swap: a = {a}, b = {b}");

// 2. ref для зміни числа
int counter = 10;
AddTo(ref counter, 5);
Console.WriteLine($"counter = {counter}");

// 3. ref на елемент масиву
int[] data = [10, 20, 30];
Double(ref data[1]);
Console.WriteLine($"data = {string.Join(", ", data)}");

// 4. ref на масив: метод може замінити сам масив (так працює Array.Resize)
Grow(ref data);
Console.WriteLine($"після Grow: Length = {data.Length}, {string.Join(", ", data)}");

static void Swap(ref int x, ref int y)
{
    int temp = x;
    x = y;
    y = temp;
}

static void AddTo(ref int target, int amount) => target += amount;

static void Double(ref int value) => value *= 2;

static void Grow(ref int[] items)
{
    Array.Resize(ref items, items.Length + 2);
    items[^1] = 99;
}
