// get обчислює значення під час першого читання і зберігає його у field
Report report = new Report();
Console.WriteLine("об'єкт створено");
Console.WriteLine(report.Summary);
Console.WriteLine(report.Summary);

class Report
{
    public string Summary => field ??= Build();

    private string Build()
    {
        Console.WriteLine("  формування звіту");
        return "звіт: 3 записи, помилок немає";
    }
}
