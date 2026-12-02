// Підрахунок слів: Dictionary як лічильник
string text = "один два три два один два чотири два";
Dictionary<string, int> counts = [];

foreach (string word in text.Split(' '))
{
    counts[word] = counts.GetValueOrDefault(word) + 1;
}

// порядок обходу словника не гарантований, тому ключі сортуємо окремо
List<string> words = new List<string>(counts.Keys);
words.Sort();
foreach (string word in words)
{
    Console.WriteLine($"{word,-8} {counts[word]}");
}
