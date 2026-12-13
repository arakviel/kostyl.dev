// Обхід дерева папок за рівнями: під час обробки черга поповнюється
Folder root = new("проєкт",
[
    new("src", [new("core", []), new("ui", [])]),
    new("tests", [new("unit", [])])
]);

Queue<(Folder Folder, int Level)> pending = new();
pending.Enqueue((root, 0));

while (pending.Count > 0)
{
    var (folder, level) = pending.Dequeue();
    Console.WriteLine($"рівень {level}: {folder.Name}");

    foreach (Folder child in folder.Children)
    {
        pending.Enqueue((child, level + 1));
    }
}

record Folder(string Name, List<Folder> Children);
