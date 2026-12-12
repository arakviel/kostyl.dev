// Оператори true і false дозволяють писати об'єкт у if, && та ||
Sensor door = new Sensor(true);
Sensor window = new Sensor(false);

if (door)
{
    Console.WriteLine("двері: спрацював");
}

Console.WriteLine("--- door && window");
Sensor both = door && window;
Console.WriteLine(both.IsActive);

Console.WriteLine("--- window && door");
Sensor none = window && door;
Console.WriteLine(none.IsActive);

Console.WriteLine("--- window || door");
Sensor any = window || door;
Console.WriteLine(any.IsActive);

class Sensor
{
    public bool IsActive { get; }

    public Sensor(bool isActive) => IsActive = isActive;

    public static bool operator true(Sensor sensor)
    {
        Console.WriteLine($"  true({sensor.IsActive})");
        return sensor.IsActive;
    }

    public static bool operator false(Sensor sensor)
    {
        Console.WriteLine($"  false({sensor.IsActive})");
        return !sensor.IsActive;
    }

    public static Sensor operator &(Sensor left, Sensor right)
    {
        Console.WriteLine("  operator &");
        return new Sensor(left.IsActive && right.IsActive);
    }

    public static Sensor operator |(Sensor left, Sensor right)
    {
        Console.WriteLine("  operator |");
        return new Sensor(left.IsActive || right.IsActive);
    }
}
