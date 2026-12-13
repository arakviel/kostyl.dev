// Короткі імена великими літерами
string[] names = ["Олександр", "Яна", "Марко", "Іван", "Вероніка", "Лев"];

IEnumerable<string> result = names
    .Where(name => name.Length <= 4)
    .Order()
    .Select(name => name.ToUpper());

Console.WriteLine(string.Join(", ", result));
