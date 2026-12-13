// Рівень 4. Лексичний аналізатор арифметичного виразу
using System.Text.RegularExpressions;

Tokenize("price * (1 + 0.2) - 15");
Tokenize("a + 3 $ b");

static void Tokenize(string input)
{
    var token = new Regex(
        @"\G\s*(?:(?<number>\d+(?:\.\d+)?)|(?<name>[A-Za-z_]\w*)|(?<operator>[+\-*/])|(?<bracket>[()]))");

    List<string> tokens = new();
    int position = 0;

    foreach (Match match in token.Matches(input))
    {
        Group found = match.Groups.Values.Skip(1).First(g => g.Success);
        tokens.Add($"{found.Name}:{found.Value}");
        position = match.Index + match.Length;
    }

    Console.WriteLine(string.Join(" ", tokens));

    string rest = input[position..].TrimStart();

    if (rest.Length > 0)
    {
        Console.WriteLine($"невідомий символ '{rest[0]}' на позиції {input.Length - rest.Length}");
    }
}
