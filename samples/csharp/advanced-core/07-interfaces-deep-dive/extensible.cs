// Явну реалізацію не перевизначити, тому вона викликає віртуальний метод
IReport[] reports = [new Report(), new SalesReport()];

foreach (IReport report in reports)
{
    report.Print();
}

interface IReport
{
    void Print();
}

class Report : IReport
{
    void IReport.Print()
    {
        Console.WriteLine("=== звіт ===");
        PrintBody();
    }

    protected virtual void PrintBody() => Console.WriteLine("даних немає");
}

class SalesReport : Report
{
    protected override void PrintBody() => Console.WriteLine("продажі: 120");
}
