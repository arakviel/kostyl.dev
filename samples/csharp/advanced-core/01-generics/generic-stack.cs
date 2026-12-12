// Тип елемента став параметром класу
Stack<int> numbers = new Stack<int>();
numbers.Push(10);
numbers.Push(20);

Stack<string> words = new Stack<string>();
words.Push("перший крок");

int last = numbers.Pop(); // приведення не потрібне
Console.WriteLine(last + 5);
Console.WriteLine(words.Pop().ToUpper());
Console.WriteLine(numbers.Count);

class Stack<T>
{
    private readonly T[] _items = new T[10];

    public int Count { get; private set; }

    public void Push(T item)
    {
        _items[Count] = item;
        Count++;
    }

    public T Pop()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException("Стек порожній");
        }

        Count--;
        return _items[Count];
    }
}
