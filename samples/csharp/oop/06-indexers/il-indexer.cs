// На які члени типу компілятор розкладає індексатор
Numbers numbers = new Numbers();
numbers[0] = 7;
Console.WriteLine(numbers[^3]);

class Numbers
{
    private readonly int[] _values = new int[3];

    public int Length => _values.Length;

    public int this[int index]
    {
        get => _values[index];
        set => _values[index] = value;
    }
}
