static class Label
{
    public static string Print(string title) => Formatter.Format(title);
}

file static class Formatter
{
    public static string Format(string title) => $"[ {title} ]";
}
