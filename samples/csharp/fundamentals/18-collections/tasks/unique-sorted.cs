string line = "7 3 9 3 1 7 7 5";
string[] parts = line.Split(' ');
HashSet<int> set = [];
foreach (string part in parts)
{
    set.Add(int.Parse(part));
}
List<int> unique = new List<int>(set);
unique.Sort();
Console.WriteLine($"вхід:       {line}");
Console.WriteLine($"унікальні:  {string.Join(" ", unique)}");
Console.WriteLine($"видалено дублікатів: {parts.Length - unique.Count}");
