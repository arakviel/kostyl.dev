// Для параметрів ref і out потрібен власний тип делегата
Parser<int> parseInt = int.TryParse;
Parser<DateOnly> parseDate = DateOnly.TryParse;

Show("42", parseInt);
Show("абв", parseInt);
Show("2026-03-01", parseDate);

static void Show<T>(string text, Parser<T> parser)
{
    bool success = parser(text, out T result);
    Console.WriteLine(success ? $"{text}: {typeof(T).Name}" : $"{text}: не вдалося");
}

delegate bool Parser<T>(string text, out T result);
