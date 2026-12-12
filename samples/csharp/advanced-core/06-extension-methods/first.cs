// Те саме з this: метод викликають через крапку
string title = "  методи розширення  ";

Console.WriteLine(title.Trim().Capitalize().Shorten(12));
Console.WriteLine(TextExtensions.Shorten(title.Trim(), 6));

static class TextExtensions
{
    public static string Capitalize(this string text) =>
        text.Length == 0 ? text : char.ToUpper(text[0]) + text.Substring(1);

    public static string Shorten(this string text, int length) =>
        text.Length <= length ? text : text.Substring(0, length) + "…";
}
