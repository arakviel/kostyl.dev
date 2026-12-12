string[] names = ["Ірина", "Павло"];
Exporter[] exporters = [new CsvExporter(), new MarkdownExporter()];

foreach (Exporter exporter in exporters)
{
    exporter.Export(names);
}

abstract class Exporter
{
    public void Export(string[] names)
    {
        Console.WriteLine(Header());

        for (int i = 0; i < names.Length; i++)
        {
            Console.WriteLine(Row(i + 1, names[i]));
        }
    }

    protected abstract string Header();

    protected abstract string Row(int number, string name);
}

class CsvExporter : Exporter
{
    protected override string Header() => "number;name";

    protected override string Row(int number, string name) => $"{number};{name}";
}

class MarkdownExporter : Exporter
{
    protected override string Header() => "# Список";

    protected override string Row(int number, string name) => $"{number}. {name}";
}
