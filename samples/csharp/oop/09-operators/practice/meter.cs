// Практичне завдання 4: лічильник показів з журналом змін
Meter water = new Meter();
Meter copy = water;

water += 12;
water += 5;
water -= 2;

Console.WriteLine($"water: {water.Value}, змін: {water.Changes}");
Console.WriteLine($"copy: {copy.Value}, змін: {copy.Changes}");

Meter forecast = water + 30;
Console.WriteLine($"forecast: {forecast.Value}, змін: {forecast.Changes}");
Console.WriteLine($"water: {water.Value}");

class Meter
{
    public int Value { get; private set; }
    public int Changes { get; private set; }

    public void operator +=(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        Value += amount;
        Changes++;
    }

    public void operator -=(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(amount, Value);
        Value -= amount;
        Changes++;
    }

    public static Meter operator +(Meter meter, int amount)
    {
        Meter result = new Meter();
        result += meter.Value + amount;
        return result;
    }
}
