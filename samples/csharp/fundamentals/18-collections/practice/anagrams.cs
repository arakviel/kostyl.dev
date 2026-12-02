// Практичне завдання 2: групування анаграм; ключ — відсортовані літери слова
string[] words = ["сокіл", "лікос", "кіл", "лік", "кола", "лока", "око"];
Dictionary<string, List<string>> groups = [];

foreach (string word in words)
{
    char[] letters = word.ToCharArray();
    Array.Sort(letters);
    string key = new string(letters);
    if (!groups.TryGetValue(key, out List<string>? list))
    {
        groups[key] = list = [];
    }
    list.Add(word);
}

int withAnagrams = 0;
foreach (List<string> group in groups.Values)
{
    if (group.Count > 1)
    {
        withAnagrams++;
        Console.WriteLine(string.Join(" = ", group));
    }
}
Console.WriteLine($"груп усього: {groups.Count}, з анаграмами: {withAnagrams}");
