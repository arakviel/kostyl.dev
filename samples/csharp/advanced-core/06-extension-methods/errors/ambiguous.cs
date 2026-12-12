// Два однакові розширення в різних класах
Console.WriteLine("аб".Twice());

static class First
{
    public static string Twice(this string text) => text + text;
}

static class Second
{
    public static string Twice(this string text) => $"{text}-{text}";
}
