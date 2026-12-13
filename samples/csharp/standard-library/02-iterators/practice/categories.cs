// Рівень 3. Листки дерева категорій: рекурсія і власний стек
Category root = new("Товари",
[
    new("Техніка", [new("Телефони", []), new("Ноутбуки", [])]),
    new("Книги", [new("Словники", [])]),
    new("Інше", [])
]);

Console.WriteLine(string.Join(", ", LeavesRecursive(root)));
Console.WriteLine(string.Join(", ", LeavesWithStack(root)));

static IEnumerable<string> LeavesRecursive(Category category)
{
    if (category.Children.Count == 0)
    {
        yield return category.Name;
        yield break;
    }

    foreach (Category child in category.Children)
    {
        foreach (string leaf in LeavesRecursive(child))
        {
            yield return leaf;
        }
    }
}

static IEnumerable<string> LeavesWithStack(Category root)
{
    Stack<Category> pending = new();
    pending.Push(root);

    while (pending.TryPop(out Category? category))
    {
        if (category.Children.Count == 0)
        {
            yield return category.Name;
            continue;
        }

        for (int i = category.Children.Count - 1; i >= 0; i--)
        {
            pending.Push(category.Children[i]);
        }
    }
}

record Category(string Name, List<Category> Children);
