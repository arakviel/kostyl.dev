int a = 1;
int b = 2;
Swap(a, b);
Console.WriteLine($"a = {a}, b = {b}");

static void Swap(int x, int y)
{
    int temp = x;
    x = y;
    y = temp;
    Console.WriteLine($"  у Swap: x = {x}, y = {y}");
}
