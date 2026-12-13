// Власний виняток зберігає значення, яке його спричинило
int[] readings = [21, 250, 19];

foreach (int reading in readings)
{
    try
    {
        Console.WriteLine($"температура {Check(reading)}");
    }
    catch (SensorException ex)
    {
        Console.WriteLine($"{ex.Message}: {ex.Value}");
    }
}

static int Check(int value)
{
    if (value < -50 || value > 60)
    {
        throw new SensorException("покази поза діапазоном", value);
    }

    return value;
}

class SensorException : Exception
{
    public SensorException(string message, int value) : base(message) => Value = value;

    public int Value { get; }
}
