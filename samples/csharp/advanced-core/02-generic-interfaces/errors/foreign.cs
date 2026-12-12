// int не реалізує власний інтерфейс IAddable
int[] numbers = [1, 2, 3];
Console.WriteLine(Sum(numbers));

static T Sum<T>(T[] values) where T : IAddable<T>
{
    T total = T.Zero;

    foreach (T value in values)
    {
        total += value;
    }

    return total;
}

interface IAddable<TSelf> where TSelf : IAddable<TSelf>
{
    static abstract TSelf Zero { get; }

    static abstract TSelf operator +(TSelf left, TSelf right);
}
