// Розв'язок «Спробуйте: лічильник життів»
Lives lives = new Lives(3);

Lives before = lives--;
Console.WriteLine($"було {before.Count}, стало {lives.Count}");

Lives after = ++lives;
Console.WriteLine($"повернули: {after.Count}");

class Lives
{
    public int Count { get; }

    public Lives(int count) => Count = count;

    public static Lives operator ++(Lives lives) => new Lives(lives.Count + 1);

    public static Lives operator --(Lives lives)
    {
        ArgumentOutOfRangeException.ThrowIfZero(lives.Count);
        return new Lives(lives.Count - 1);
    }
}
