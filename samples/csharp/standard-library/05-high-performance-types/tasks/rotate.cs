// Циклічний зсув масиву на місці трьома реверсами
int[] numbers = [1, 2, 3, 4, 5, 6, 7];

Rotate(numbers, 3);
Console.WriteLine(string.Join(" ", numbers));

Rotate(numbers.AsSpan(0, 3), 1);
Console.WriteLine(string.Join(" ", numbers));

static void Rotate(Span<int> items, int shift)
{
    items[..shift].Reverse();
    items[shift..].Reverse();
    items.Reverse();
}
