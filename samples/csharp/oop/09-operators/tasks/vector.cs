// Розв'язок «Спробуйте: вектор»
Vector a = new Vector(1, 2);
Vector b = new Vector(3, 4);

Console.WriteLine((a + b).Describe());
Console.WriteLine((b - a).Describe());
Console.WriteLine((-a).Describe());
Console.WriteLine((a * 3).Describe());
Console.WriteLine((3 * a).Describe());

class Vector
{
    public int X { get; }
    public int Y { get; }

    public Vector(int x, int y) => (X, Y) = (x, y);

    public string Describe() => $"({X}; {Y})";

    public static Vector operator +(Vector left, Vector right) =>
        new Vector(left.X + right.X, left.Y + right.Y);

    public static Vector operator -(Vector left, Vector right) =>
        new Vector(left.X - right.X, left.Y - right.Y);

    public static Vector operator -(Vector vector) => new Vector(-vector.X, -vector.Y);

    public static Vector operator *(Vector vector, int factor) =>
        new Vector(vector.X * factor, vector.Y * factor);

    public static Vector operator *(int factor, Vector vector) => vector * factor;
}
