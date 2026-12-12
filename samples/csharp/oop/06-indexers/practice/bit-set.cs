// Практичне завдання 4: набір прапорців в одному числі
Flags flags = new Flags();
flags[0] = true;
flags[3] = true;
flags[5] = true;
flags[3] = false;

Console.WriteLine($"0: {flags[0]}, 3: {flags[3]}, 5: {flags[5]}");
Console.WriteLine($"число: {flags.Value}");

class Flags
{
    public int Value { get; private set; }

    public bool this[int bit]
    {
        get => (Value & Mask(bit)) != 0;
        set
        {
            if (value)
            {
                Value |= Mask(bit);
            }
            else
            {
                Value &= ~Mask(bit);
            }
        }
    }

    private static int Mask(int bit)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(bit);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(bit, 30);
        return 1 << bit;
    }
}
