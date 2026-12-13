// ToLookup: групування, виконане одразу, з доступом за ключем
List<string> words = ["кит", "кіт", "лис", "рак", "лев"];

ILookup<char, string> byLetter = words.ToLookup(w => w[0]);
IEnumerable<IGrouping<char, string>> deferred = words.GroupBy(w => w[0]);

words.Add("рись");

Console.WriteLine($"к: {string.Join(", ", byLetter['к'])}");
Console.WriteLine($"я: {byLetter['я'].Count()} елементів, є ключ: {byLetter.Contains('я')}");
Console.WriteLine($"ToLookup: {string.Join(" ", byLetter.Select(g => $"{g.Key}={g.Count()}"))}");
Console.WriteLine($"GroupBy:  {string.Join(" ", deferred.Select(g => $"{g.Key}={g.Count()}"))}");
