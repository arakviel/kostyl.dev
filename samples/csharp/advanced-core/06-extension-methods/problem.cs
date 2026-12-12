// Допоміжний клас: виклики читаються зсередини назовні
string title = "  методи розширення  ";

Console.WriteLine(TextHelper.Shorten(TextHelper.Capitalize(title.Trim()), 12));

static class TextHelper
{
    public static string Capitalize(string text) =>
        text.Length == 0 ? text : char.ToUpper(text[0]) + text.Substring(1);

    public static string Shorten(string text, int length) =>
        text.Length <= length ? text : text.Substring(0, length) + "…";
}
