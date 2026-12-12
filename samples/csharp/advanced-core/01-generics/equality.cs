// EqualityComparer<T>.Default порівнює значення будь-якого типу
int[] numbers = [5, 8, 13];
string[] words = ["кіт", "пес"];

Console.WriteLine(IndexOf(numbers, 13));
Console.WriteLine(IndexOf(words, "пес"));
Console.WriteLine(IndexOf(words, "кит"));

static int IndexOf<T>(T[] items, T wanted)
{
    for (int i = 0; i < items.Length; i++)
    {
        if (EqualityComparer<T>.Default.Equals(items[i], wanted))
        {
            return i;
        }
    }

    return -1;
}
