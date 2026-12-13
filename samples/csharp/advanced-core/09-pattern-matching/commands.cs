// Зріз із захопленням: розбір команд
string[] lines = ["add молоко хліб", "remove хліб", "list", "rename дім дача", "???", ""];

foreach (string line in lines)
{
    string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

    string result = words switch
    {
        [] => "порожній рядок",
        ["add", .. var items] when items.Length > 0 => $"додати: {string.Join(", ", items)}",
        ["remove", var item] => $"прибрати: {item}",
        ["list"] => "показати список",
        ["rename", var from, var to] => $"{from} -> {to}",
        [var command, ..] => $"невідома команда: {command}"
    };

    Console.WriteLine(result);
}
