// Матеріалізація: запит виконується й результат зберігається
string[] words = ["кава", "чай", "кава", "сік"];

List<string> list = words.Where(w => w.Length > 2).ToList();
string[] array = words.Order().ToArray();
HashSet<string> unique = words.ToHashSet();
Dictionary<string, int> lengths = words.Distinct().ToDictionary(w => w, w => w.Length);

Console.WriteLine(list.Count);
Console.WriteLine(string.Join(" ", array));
Console.WriteLine(unique.Count);
Console.WriteLine(string.Join(", ", lengths.Select(p => $"{p.Key}={p.Value}")));

try
{
    words.ToDictionary(w => w);
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}
