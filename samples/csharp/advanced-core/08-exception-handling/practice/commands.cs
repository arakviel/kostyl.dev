// Рівень 4. Журнал, пропуск і зупинка
string[] commands = ["add", "lock", "add", "drop", "add"];
int done = 0;

try
{
    try
    {
        foreach (string command in commands)
        {
            try
            {
                Execute(command);
                done++;
            }
            catch (CommandException ex) when (!ex.Fatal)
            {
                Console.WriteLine($"пропущено: {ex.Message}");
            }
        }
    }
    catch (Exception ex) when (Journal(ex))
    {
    }
}
catch (CommandException ex)
{
    Console.WriteLine($"зупинено: {ex.Message}");
}
finally
{
    Console.WriteLine($"виконано команд: {done}");
}

static void Execute(string command)
{
    if (command == "lock")
    {
        throw new CommandException("lock: ресурс зайнятий", fatal: false);
    }

    if (command == "drop")
    {
        throw new CommandException("drop: команду заборонено", fatal: true);
    }

    Console.WriteLine($"{command}: виконано");
}

static bool Journal(Exception error)
{
    Console.WriteLine($"журнал: {error.Message}");
    return false;
}

class CommandException : Exception
{
    public CommandException(string message, bool fatal) : base(message) => Fatal = fatal;

    public bool Fatal { get; }
}
