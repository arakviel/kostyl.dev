// Один клас на всі типи: елементи зберігаються як object
ObjectStack numbers = new ObjectStack();
numbers.Push(10);
numbers.Push("двадцять"); // компілятор не заперечує

try
{
    int last = (int)numbers.Pop();
    Console.WriteLine(last);
}
catch (InvalidCastException error)
{
    Console.WriteLine(error.Message);
}

class ObjectStack
{
    private readonly object[] _items = new object[10];
    private int _count;

    public void Push(object item)
    {
        _items[_count] = item;
        _count++;
    }

    public object Pop()
    {
        _count--;
        return _items[_count];
    }
}
