List<Note> history = [new Note("Список", 1)];

Edit("Список покупок");
Edit("Список покупок: хліб");
Print();

history.RemoveAt(history.Count - 1);
Console.WriteLine("-- скасовано");
Print();

Edit("Список покупок: молоко");
Print();

void Edit(string text)
{
    Note last = history[^1];
    history.Add(last with { Text = text, Version = last.Version + 1 });
}

void Print()
{
    foreach (var (text, version) in history)
    {
        Console.WriteLine($"v{version}: {text}");
    }
}

record Note(string Text, int Version);
