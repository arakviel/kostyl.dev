// Той самий код без атрибутів: компілятор не знає того, що знає автор

Catalog catalog = new Catalog();

if (catalog.TryFind("cs", out string? title))
{
    Console.WriteLine(title.Length);
}

Console.WriteLine(catalog.Report());

class Catalog
{
    private string? _report;

    public bool TryFind(string key, out string? title)
    {
        title = key == "cs" ? "C# у прикладах" : null;
        return title is not null;
    }

    public string Report()
    {
        EnsureReport();
        return _report;
    }

    private void EnsureReport() => _report ??= "звіт готовий";
}
