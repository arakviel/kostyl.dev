// Рівень 3. Підстановка значень у шаблон листа
using System.Globalization;
using System.Text.RegularExpressions;

Dictionary<string, object> values = new()
{
    ["name"] = "Олено",
    ["course"] = "C#",
    ["score"] = 91.456
};

string template = "Привіт, {name}! Курс {course}: бал {score:F1}. {unknown} та {{дужки}}.";

List<string> missing = new();

string result = Regex.Replace(template, @"\{\{|\}\}|\{(?<key>\w+)(?::(?<format>[^}]+))?\}", match =>
{
    if (match.Value == "{{") return "{";
    if (match.Value == "}}") return "}";

    string key = match.Groups["key"].Value;

    if (!values.TryGetValue(key, out object? value))
    {
        missing.Add(key);
        return match.Value;
    }

    return value is IFormattable formattable && match.Groups["format"].Success
        ? formattable.ToString(match.Groups["format"].Value, CultureInfo.InvariantCulture)
        : value.ToString()!;
});

Console.WriteLine(result);
Console.WriteLine($"немає значень для: {string.Join(", ", missing)}");
