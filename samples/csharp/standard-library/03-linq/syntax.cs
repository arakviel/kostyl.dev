// Дві форми того самого запиту
string[] words = ["яблуко", "груша", "ананас", "слива", "айва"];

IEnumerable<string> byMethods = words
    .Where(word => word.Length >= 5)
    .OrderBy(word => word.Length)
    .Select(word => word.ToUpper());

IEnumerable<string> byQuery =
    from word in words
    where word.Length >= 5
    orderby word.Length
    select word.ToUpper();

Console.WriteLine(string.Join(", ", byMethods));
Console.WriteLine(string.Join(", ", byQuery));

IEnumerable<string> withLet =
    from word in words
    let vowels = word.Count(symbol => "аеєиіїоуюя".Contains(symbol))
    where vowels >= 3
    orderby vowels descending, word
    select $"{word}: {vowels}";

Console.WriteLine(string.Join(", ", withLet));
