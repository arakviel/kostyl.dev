int x = 5;
Increment(x);
Console.WriteLine($"x після Increment: {x}");

int[] data = [1, 2, 3];
FillWithZeros(data);
Console.WriteLine($"після FillWithZeros: {string.Join(", ", data)}");

Replace(data);
Console.WriteLine($"після Replace: {string.Join(", ", data)}");

string title = "звіт";
Shout(title);
Console.WriteLine($"title після Shout: {title}");

// параметр n — копія значення x: зміна копії не чіпає x
static void Increment(int n)
{
    n++;
    Console.WriteLine($"  всередині Increment: n = {n}");
}

// параметр items — копія посилання: елементи спільні з викликачем
static void FillWithZeros(int[] items)
{
    for (int i = 0; i < items.Length; i++)
        items[i] = 0;
}

// присвоєння параметру змінює лише копію посилання
static void Replace(int[] items)
{
    items = [9, 9, 9];
    Console.WriteLine($"  всередині Replace: {string.Join(", ", items)}");
}

static void Shout(string text)
{
    text = text.ToUpper();
    Console.WriteLine($"  всередині Shout: {text}");
}
