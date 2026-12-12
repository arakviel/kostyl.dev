// CS0206: елемент масиву можна передати як ref, результат індексатора — ні
int[] array = [1, 2, 3];
Numbers numbers = new Numbers();

Increase(ref array[0]);
Increase(ref numbers[0]);

static void Increase(ref int number)
{
    number++;
}

class Numbers
{
    private readonly int[] _values = [1, 2, 3];

    public int this[int index]
    {
        get => _values[index];
        set => _values[index] = value;
    }
}
