// Лічильник слів: регістр і пробіли по краях не враховуються
string[] words = ["Кава", " кава", "чай", "КАВА ", "Чай", "сік"];
Dictionary<string, int> counts = new Dictionary<string, int>(new Relaxed());

foreach (string word in words)
{
    counts[word] = counts.GetValueOrDefault(word) + 1;
}

Console.WriteLine(counts.Count);

foreach (KeyValuePair<string, int> pair in counts)
{
    Console.WriteLine($"{pair.Key}: {pair.Value}");
}

class Relaxed : IEqualityComparer<string>
{
    public bool Equals(string? left, string? right) =>
        string.Equals(left?.Trim(), right?.Trim(), StringComparison.OrdinalIgnoreCase);

    public int GetHashCode(string text) => StringComparer.OrdinalIgnoreCase.GetHashCode(text.Trim());
}
