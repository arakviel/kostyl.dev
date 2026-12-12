// Найбільший елемент серед об'єктів, що вміють порівнювати себе з такими самими
Box[] boxes = [new Box(2), new Box(9), new Box(4)];
Tree[] trees = [new Tree(12), new Tree(7)];

Console.WriteLine(Biggest(boxes));
Console.WriteLine(Biggest(trees));

static T Biggest<T>(T[] items) where T : IBiggerThan<T>
{
    T best = items[0];

    foreach (T item in items)
    {
        if (item.IsBiggerThan(best))
        {
            best = item;
        }
    }

    return best;
}

interface IBiggerThan<TSelf> where TSelf : IBiggerThan<TSelf>
{
    bool IsBiggerThan(TSelf other);
}

record Box(int Size) : IBiggerThan<Box>
{
    public bool IsBiggerThan(Box other) => Size > other.Size;
}

record Tree(int Height) : IBiggerThan<Tree>
{
    public bool IsBiggerThan(Tree other) => Height > other.Height;
}
