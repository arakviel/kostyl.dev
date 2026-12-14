// Рівень 1. Вкладені секції звіту
using (new Section("звіт"))
{
    using (new Section("оцінки"))
    {
        Section.Line("C#: 95");
        Section.Line("Бази даних: 88");
    }

    using Section summary = new("підсумок");
    Section.Line("середній бал: 91.5");
}

sealed class Section : IDisposable
{
    private static int _depth;
    private readonly string _title;

    public Section(string title)
    {
        _title = title;
        Line($"[{title}]");
        _depth++;
    }

    public static void Line(string text) => Console.WriteLine(new string(' ', _depth * 2) + text);

    public void Dispose()
    {
        _depth--;
        Line($"[/{_title}]");
    }
}
