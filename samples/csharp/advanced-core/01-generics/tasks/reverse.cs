int[] numbers = [1, 2, 3, 4, 5];
char[] letters = "абвг".ToCharArray();

Reverse(numbers);
Reverse(letters);

Console.WriteLine(string.Join(" ", numbers));
Console.WriteLine(new string(letters));

static void Reverse<T>(T[] items)
{
    for (int left = 0, right = items.Length - 1; left < right; left++, right--)
    {
        T temporary = items[left];
        items[left] = items[right];
        items[right] = temporary;
    }
}
