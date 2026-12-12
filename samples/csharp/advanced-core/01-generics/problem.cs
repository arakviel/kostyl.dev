// Два класи відрізняються лише типом елементів
IntStack numbers = new IntStack();
numbers.Push(10);
numbers.Push(20);

StringStack words = new StringStack();
words.Push("перший крок");
words.Push("другий крок");

Console.WriteLine(numbers.Pop());
Console.WriteLine(words.Pop());

class IntStack
{
    private readonly int[] _items = new int[10];
    private int _count;

    public void Push(int item)
    {
        _items[_count] = item;
        _count++;
    }

    public int Pop()
    {
        _count--;
        return _items[_count];
    }
}

class StringStack
{
    private readonly string[] _items = new string[10];
    private int _count;

    public void Push(string item)
    {
        _items[_count] = item;
        _count++;
    }

    public string Pop()
    {
        _count--;
        return _items[_count];
    }
}
