int a = 1;
int b = 2;
Swap(ref a, ref b);
Console.WriteLine($"a = {a}, b = {b}");

static void Swap(ref int x, ref int y)
{
    int temp = x;
    x = y;
    y = temp;
}
