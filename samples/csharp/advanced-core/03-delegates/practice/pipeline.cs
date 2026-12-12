// Кроки обробки тексту: результат кожного стає входом наступного
Func<string, string>[] steps = [TextSteps.Trim, TextSteps.Upper, TextSteps.Dashes];

string text = "  нова лекція про делегати  ";

foreach (Func<string, string> step in steps)
{
    text = step(text);
    Console.WriteLine($"{step.Method.Name,-6} [{text}]");
}

static class TextSteps
{
    public static string Trim(string text) => text.Trim();

    public static string Upper(string text) => text.ToUpperInvariant();

    public static string Dashes(string text) => text.Replace(' ', '-');
}
