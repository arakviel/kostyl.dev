// Вектори додаються тим самим узагальненим методом
Vector[] steps = [new Vector(1, 2), new Vector(3, -1), new Vector(0, 4)];
Console.WriteLine(Sum(steps));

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

readonly record struct Vector(int X, int Y) : IAddable<Vector>
{
    public static Vector Zero => new Vector(0, 0);

    public static Vector operator +(Vector left, Vector right) =>
        new Vector(left.X + right.X, left.Y + right.Y);
}
