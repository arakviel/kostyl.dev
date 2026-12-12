int[] dice = [6, 2, 6, 6, 1];
char[] letters = "абракадабра".ToCharArray();

Console.WriteLine(CountOf(dice, 6));
Console.WriteLine(CountOf(letters, 'а'));
Console.WriteLine(CountOf(letters, 'я'));

static int CountOf<T>(T[] items, T wanted)
{
    int count = 0;

    foreach (T item in items)
    {
        if (EqualityComparer<T>.Default.Equals(item, wanted))
        {
            count++;
        }
    }

    return count;
}
