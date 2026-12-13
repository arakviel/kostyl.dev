// Різні слова тексту за абеткою, без огляду на регістр
string text = "Кава чай кава сік ЧАЙ вода Сік";

SortedSet<string> words = new(StringComparer.OrdinalIgnoreCase);

foreach (string word in text.Split(' '))
{
    words.Add(word);
}

Console.WriteLine($"{words.Count}: {string.Join(", ", words)}");
