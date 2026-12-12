// IEqualityComparer<T> визначає, які елементи колекція вважає однаковими
HashSet<string> exact = ["Київ", "київ", "КИЇВ"];
HashSet<string> relaxed = new HashSet<string>(new IgnoreCase()) { "Київ", "київ", "КИЇВ" };

Console.WriteLine($"звичайна множина: {exact.Count}, без регістру: {relaxed.Count}");

Dictionary<string, int> visits = new Dictionary<string, int>(new IgnoreCase());
visits["Львів"] = 1;
visits["ЛЬВІВ"] += 1;

Console.WriteLine($"ключів: {visits.Count}, відвідин: {visits["львів"]}");

class IgnoreCase : IEqualityComparer<string>
{
    public bool Equals(string? left, string? right) =>
        string.Equals(left, right, StringComparison.OrdinalIgnoreCase);

    public int GetHashCode(string text) => StringComparer.OrdinalIgnoreCase.GetHashCode(text);
}
