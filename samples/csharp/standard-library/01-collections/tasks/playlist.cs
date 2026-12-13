// Переміщення треку в списку відтворення
LinkedList<string> tracks = new(["Ранок", "Дорога", "Море", "Вечір"]);

MoveAfter(tracks, "Ранок", "Море");
MoveAfter(tracks, "Вечір", "Дорога");

Console.WriteLine(string.Join(", ", tracks));

static void MoveAfter(LinkedList<string> list, string what, string where)
{
    LinkedListNode<string>? moved = list.Find(what);
    LinkedListNode<string>? target = list.Find(where);

    if (moved is null || target is null || moved == target)
    {
        return;
    }

    list.Remove(moved);
    list.AddAfter(target, moved);
}
