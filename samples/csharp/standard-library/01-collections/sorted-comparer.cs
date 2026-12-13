// У SortedSet порівнювач визначає й рівність: Compare == 0 означає дублікат
string[] words = ["кіт", "пес", "їжак", "ос"];

SortedSet<string> byLength = new(Comparer<string>.Create((a, b) => a.Length.CompareTo(b.Length)));

SortedSet<string> fixedOrder = new(Comparer<string>.Create((a, b) =>
{
    int result = a.Length.CompareTo(b.Length);
    return result != 0 ? result : string.CompareOrdinal(a, b);
}));

foreach (string word in words)
{
    byLength.Add(word);
    fixedOrder.Add(word);
}

Console.WriteLine($"за довжиною:            {string.Join(", ", byLength)}");
Console.WriteLine($"за довжиною й абеткою:  {string.Join(", ", fixedOrder)}");
Console.WriteLine($"byLength.Contains(\"оса\"): {byLength.Contains("оса")}");
