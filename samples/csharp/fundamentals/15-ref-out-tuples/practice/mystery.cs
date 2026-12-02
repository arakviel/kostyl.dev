int a = 1;
int b = 2;
int[] arr = [1, 2, 3];
int[] alias = arr;

Mystery(ref a, b, ref arr);

Console.WriteLine($"a = {a}, b = {b}");
Console.WriteLine($"arr   = {string.Join(", ", arr)}");
Console.WriteLine($"alias = {string.Join(", ", alias)}");

static void Mystery(ref int x, int y, ref int[] items)
{
    x += y;
    y += 10;
    items[0] = 100;
    items = [7, 7];
    items[1] = 8;
}
