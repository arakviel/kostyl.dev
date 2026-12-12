// Стек чисел не приймає рядок і не віддає його
Stack<int> numbers = new Stack<int>();
numbers.Push("двадцять");
string word = numbers.Pop();

class Stack<T>
{
    private readonly T[] _items = new T[10];
    private int _count;

    public void Push(T item) => _items[_count++] = item;

    public T Pop() => _items[--_count];
}
