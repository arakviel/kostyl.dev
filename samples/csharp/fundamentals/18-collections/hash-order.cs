// Порядок у Dictionary і HashSet не гарантується: після Remove нові елементи займають вільні місця
Dictionary<int, string> d = new() { [1] = "a", [2] = "b", [3] = "c", [4] = "d" };
Console.WriteLine($"початок:     {string.Join(" ", d.Keys)}");
d.Remove(2);
d[10] = "x";
Console.WriteLine($"Remove(2), +10: {string.Join(" ", d.Keys)}");

HashSet<string> s = ["один", "два", "три"];
s.Remove("два");
s.Add("чотири");
Console.WriteLine($"HashSet:     {string.Join(" ", s)}");
