// Collection expressions (C# 12) і spread
int[] a = [1, 2, 3];
List<int> b = [4, 5];
List<int> all = [0, ..a, ..b, 99];
Console.WriteLine($"all = {string.Join(", ", all)}");

HashSet<string> tags = ["c#", "dotnet", "c#"];
Console.WriteLine($"tags: Count = {tags.Count}");

Dictionary<string, int> map = new() { ["x"] = 1, ["y"] = 2 };
List<string> keys = [.. map.Keys];
Console.WriteLine($"keys = {string.Join(", ", keys)}");

List<int> empty = [];
Console.WriteLine($"empty: Count = {empty.Count}");
