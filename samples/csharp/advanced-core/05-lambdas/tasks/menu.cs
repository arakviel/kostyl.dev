// Команди меню в словнику
List<string> items = [];

Dictionary<string, Action> commands = new()
{
    ["хліб"] = () => items.Add("хліб"),
    ["сир"] = () => items.Add("сир"),
    ["показати"] = () => Console.WriteLine($"у кошику: {string.Join(", ", items)}"),
    ["очистити"] = () => items.Clear()
};

foreach (string input in new[] { "хліб", "сир", "показати", "очистити", "показати", "вихід" })
{
    if (commands.TryGetValue(input, out Action? command))
    {
        command();
    }
    else
    {
        Console.WriteLine($"невідома команда: {input}");
    }
}
