// Унікальні хештеги без урахування регістру
using System.Text.RegularExpressions;

string post = "Вчимо #CSharp і #LINQ! Ще раз: #csharp, #дотнет_10, C# не хештег, ### теж.";

var tags = Regex.Matches(post, @"#(\w+)")
    .Select(m => m.Groups[1].Value.ToLower())
    .Distinct();

Console.WriteLine(string.Join(", ", tags));
