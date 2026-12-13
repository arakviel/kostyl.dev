// Stack: останнім прийшов, першим вийшов
Stack<string> history = new Stack<string>();

history.Push("головна");
history.Push("каталог");
history.Push("товар");

Console.WriteLine($"кількість: {history.Count}, зверху: {history.Peek()}");
Console.WriteLine($"обхід: {string.Join(", ", history)}");

Console.WriteLine($"назад із: {history.Pop()}");
Console.WriteLine($"тепер: {history.Peek()}");

while (history.TryPop(out string? page))
{
    Console.WriteLine($"знято: {page}");
}

try
{
    history.Pop();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}
