// Видалення під час проходу: наступний вузол запам'ятовують заздалегідь
LinkedList<int> numbers = new LinkedList<int>([1, 2, 3, 4, 5, 6]);

LinkedListNode<int>? current = numbers.First;

while (current is not null)
{
    LinkedListNode<int>? next = current.Next;

    if (current.Value % 2 == 0)
    {
        numbers.Remove(current);
    }

    current = next;
}

Console.WriteLine(string.Join(", ", numbers));

try
{
    LinkedList<int> other = new LinkedList<int>();
    other.AddFirst(numbers.First!);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}
