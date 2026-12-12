// Унарні оператори мають один операнд
Vector step = new Vector(3, -2);
Vector back = -step;
Vector copy = +step;

Console.WriteLine($"step {step.Describe()}");
Console.WriteLine($"back {back.Describe()}");
Console.WriteLine($"copy {copy.Describe()}, той самий об'єкт: {ReferenceEquals(step, copy)}");

class Vector
{
    public int X { get; }
    public int Y { get; }

    public Vector(int x, int y) => (X, Y) = (x, y);

    public string Describe() => $"({X}; {Y})";

    public static Vector operator -(Vector vector) => new Vector(-vector.X, -vector.Y);

    public static Vector operator +(Vector vector) => vector;
}
