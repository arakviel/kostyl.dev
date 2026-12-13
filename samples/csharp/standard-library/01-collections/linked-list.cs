// LinkedList: вузли з посиланнями на сусідів
LinkedList<string> route = new LinkedList<string>();

LinkedListNode<string> station = route.AddFirst("Львів");
route.AddLast("Київ");
route.AddBefore(station, "Ужгород");
route.AddAfter(station, "Тернопіль");

Console.WriteLine(string.Join(" - ", route));
Console.WriteLine($"сусіди Львова: {station.Previous?.Value} і {station.Next?.Value}");

LinkedListNode<string>? kyiv = route.Find("Київ");

if (kyiv is not null)
{
    route.AddBefore(kyiv, "Вінниця");
}

route.Remove(station);
Console.WriteLine(string.Join(" - ", route));
Console.WriteLine($"вузол вилучено: {station.List is null}, кількість: {route.Count}");

for (LinkedListNode<string>? node = route.Last; node is not null; node = node.Previous)
{
    Console.Write($"{node.Value} ");
}

Console.WriteLine();
