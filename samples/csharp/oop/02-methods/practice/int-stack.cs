// Практичне завдання 3: стек цілих з прихованим масивом
IntStack stack = new IntStack();
for (int i = 1; i <= 6; i++)
{
    stack.Push(i * 10);
}
Console.WriteLine($"count = {stack.Count()}, capacity = {stack.Capacity()}, peek = {stack.Peek()}");

while (stack.Count() > 3)
{
    Console.WriteLine($"Pop = {stack.Pop()}");
}
Console.WriteLine($"count = {stack.Count()}, peek = {stack.Peek()}");

IntStack empty = new IntStack();
try
{
    empty.Pop();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
}

class IntStack
{
    private int[] _items = new int[4];
    private int _count;

    public void Push(int value)
    {
        if (_count == _items.Length)
        {
            Grow();
        }
        _items[_count] = value;
        _count++;
    }

    public int Pop()
    {
        int value = Peek();
        _count--;
        return value;
    }

    public int Peek()
    {
        if (_count == 0)
        {
            throw new InvalidOperationException("стек порожній");
        }
        return _items[_count - 1];
    }

    public int Count() => _count;

    public int Capacity() => _items.Length;

    private void Grow()
    {
        Array.Resize(ref _items, _items.Length * 2);
    }
}
