// C# 15: узагальнений union — або значення, або помилка
Result<int> parsed = Parse("42");
Result<int> failed = Parse("сорок два");

Console.WriteLine(Describe(parsed));
Console.WriteLine(Describe(failed));

static Result<int> Parse(string text) =>
    int.TryParse(text, out int number) ? number : new Error($"не число: {text}");

static string Describe<T>(Result<T> result) where T : notnull => result switch
{
    T value => $"значення {value}",
    Error error => error.Message,
};

record Error(string Message);

union Result<T>(T, Error) where T : notnull;
