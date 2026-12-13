// Обхід дерева рекурсивним ітератором
Node root = new("src",
[
    new("core", [new("model.cs", []), new("rules.cs", [])]),
    new("ui", [new("window.cs", [])]),
    new("app.cs", [])
]);

foreach (var (name, depth) in Walk(root, 0))
{
    Console.WriteLine($"{new string(' ', depth * 2)}{name}");
}

static IEnumerable<(string Name, int Depth)> Walk(Node node, int depth)
{
    yield return (node.Name, depth);

    foreach (Node child in node.Children)
    {
        foreach (var item in Walk(child, depth + 1))
        {
            yield return item;
        }
    }
}

record Node(string Name, List<Node> Children);
