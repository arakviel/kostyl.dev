// Скасування дій двома стеками
Stack<string> done = new();
Stack<string> undone = new();

foreach (string command in new[] { "напис", "жирний", "колір", "undo", "undo", "redo", "курсив", "redo" })
{
    switch (command)
    {
        case "undo" when done.TryPop(out string? last):
            undone.Push(last);
            break;
        case "redo" when undone.TryPop(out string? back):
            done.Push(back);
            break;
        case "undo" or "redo":
            Console.WriteLine($"нема що робити: {command}");
            break;
        default:
            done.Push(command);
            undone.Clear();
            break;
    }
}

string[] result = done.ToArray();
Array.Reverse(result);
Console.WriteLine(string.Join(", ", result));
