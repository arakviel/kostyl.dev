// Атрибути повідомляють аналізу те, чого не видно з типів
using System.Diagnostics.CodeAnalysis;

Catalog catalog = new Catalog();

if (catalog.TryFind("cs", out string? title))
{
    Console.WriteLine(title.Length);
}

Console.WriteLine(catalog.Report());

class Catalog
{
    private string? _report;

    public bool TryFind(string key, [NotNullWhen(true)] out string? title)
    {
        title = key == "cs" ? "C# у прикладах" : null;
        return title is not null;
    }

    public string Report()
    {
        EnsureReport();
        return _report;
    }

    [MemberNotNull(nameof(_report))]
    private void EnsureReport() => _report ??= "звіт готовий";
}
