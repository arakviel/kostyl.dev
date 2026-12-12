// Рівень 4. Команди з необов'язковими можливостями
List<string> document = [];
ICommand[] commands = [new AddCommand(document, "заголовок"), new PrintCommand(document)];

foreach (ICommand command in commands)
{
    Console.WriteLine(command.Help);
    command.Execute();
}

for (int i = commands.Length - 1; i >= 0; i--)
{
    if (commands[i] is IUndoable undoable)
    {
        undoable.Undo();
    }
}

Console.WriteLine($"рядків після скасування: {document.Count}");

interface ICommand
{
    string Name { get; }

    void Execute();

    string Help => $"{Name}: без опису";
}

interface IUndoable : ICommand
{
    void Undo();

    string ICommand.Help => $"{Name}: можна скасувати";
}

interface ILogged : ICommand
{
    string ICommand.Help => $"{Name}: пишеться в журнал";
}

class AddCommand : IUndoable, ILogged
{
    private readonly List<string> _lines;
    private readonly string _line;

    public AddCommand(List<string> lines, string line)
    {
        _lines = lines;
        _line = line;
    }

    public string Name => "додати";

    public string Help => $"{Name}: можна скасувати, пишеться в журнал";

    public void Execute() => _lines.Add(_line);

    public void Undo() => _lines.Remove(_line);
}

class PrintCommand : ICommand
{
    private readonly List<string> _lines;

    public PrintCommand(List<string> lines) => _lines = lines;

    public string Name => "друк";

    public void Execute() => Console.WriteLine($"  {string.Join(", ", _lines)}");
}
