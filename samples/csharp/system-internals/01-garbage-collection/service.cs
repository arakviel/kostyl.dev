// Програма з витоком, яка чекає: її досліджують dotnet-gcdump
List<Order> history = new();

for (int i = 0; i < 100_000; i++)
{
    history.Add(new Order(i, $"клієнт {i}"));
}

Console.WriteLine($"PID {Environment.ProcessId}, замовлень: {history.Count}. Enter — вихід");
Console.ReadLine();
GC.KeepAlive(history);

record Order(int Id, string Customer);
