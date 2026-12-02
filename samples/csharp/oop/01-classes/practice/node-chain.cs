// Практичне завдання 3: ланцюжок об'єктів (однозв'язний список) з класу, який посилається на себе
Node? head = null;
foreach (int value in new[] { 3, 5, 7 })
{
    head = Push(head, value);                   // вставка на початок
}

Console.WriteLine("ланцюжок: " + Print(head));
Console.WriteLine($"сума = {Sum(head)}, довжина = {Count(head)}");
Console.WriteLine($"головний елемент {head!.value}, далі {head.next!.value}, ще далі {head.next.next!.value}, кінець: {head.next.next.next is null}");

static Node Push(Node? head, int value)
{
    Node node = new Node();
    node.value = value;
    node.next = head;
    return node;
}

static int Sum(Node? head)
{
    int sum = 0;
    for (Node? n = head; n is not null; n = n.next)
    {
        sum += n.value;
    }
    return sum;
}

static int Count(Node? head)
{
    int count = 0;
    for (Node? n = head; n is not null; n = n.next)
    {
        count++;
    }
    return count;
}

static string Print(Node? head)
{
    List<string> parts = [];
    for (Node? n = head; n is not null; n = n.next)
    {
        parts.Add(n.value.ToString());
    }
    return string.Join(" -> ", parts) + " -> null";
}

class Node
{
    public int value;
    public Node? next;
}
