string[] words = ["яблуко", "ананас", "банан", "вишня", "апельсин", "виноград", "груша"];
Dictionary<char, List<string>> groups = [];

foreach (string word in words)
{
    char letter = word[0];
    if (!groups.TryGetValue(letter, out List<string>? list))
    {
        list = [];
        groups[letter] = list;
    }
    list.Add(word);
}

List<char> letters = new List<char>(groups.Keys);
letters.Sort();
foreach (char letter in letters)
{
    Console.WriteLine($"{letter}: {string.Join(", ", groups[letter])}");
}
