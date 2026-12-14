// Рівень 3. Диспетчер команд: метод Cmd<Назва> викликається за назвою
#:property PublishAot=false
using System.Reflection;

Dictionary<string, MethodInfo> commands = typeof(Commands)
    .GetMethods(BindingFlags.Public | BindingFlags.Static)
    .Where(m => m.Name.StartsWith("Cmd"))
    .ToDictionary(m => m.Name[3..].ToLower());

foreach (string line in new[] { "hello Оля", "repeat ха", "dance", "fail x" })
{
    string[] parts = line.Split(' ');

    if (!commands.TryGetValue(parts[0], out MethodInfo? method))
    {
        Console.WriteLine($"немає команди {parts[0]}");
        continue;
    }

    try
    {
        Console.WriteLine(method.Invoke(null, [parts[1]]));
    }
    catch (TargetInvocationException ex)
    {
        Console.WriteLine($"помилка: {ex.InnerException!.Message}");
    }
}

static class Commands
{
    public static string CmdHello(string name) => $"Привіт, {name}!";

    public static string CmdRepeat(string word) => word + word + word;

    public static string CmdFail(string argument) => throw new InvalidOperationException("команда зламана");
}
