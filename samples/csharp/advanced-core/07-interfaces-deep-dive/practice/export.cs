// Рівень 2. Друга версія інтерфейсу без зламаних класів
IExporter[] exporters = [new TextExporter(), new CsvExporter()];
string[] rows = ["Київ;3", "Львів;1"];

foreach (IExporter exporter in exporters)
{
    Console.WriteLine($"--- {exporter.FileName}");
    Console.WriteLine(exporter.Export(rows));
}

interface IExporter
{
    string Export(string[] rows) => Join(rows, "\n");

    // Додано у другій версії
    string FileName => "report.txt";

    protected static string Join(string[] rows, string separator) =>
        string.Join(separator, rows);
}

class TextExporter : IExporter;

class CsvExporter : IExporter
{
    public string FileName => "report.csv";

    public string Export(string[] rows) => "місто;кількість\n" + string.Join("\n", rows);
}
