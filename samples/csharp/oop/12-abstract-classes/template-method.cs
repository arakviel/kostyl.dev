// Шаблонний метод: порядок кроків один, а самі кроки задають похідні класи
Report[] reports = [new GradeReport(), new AttendanceReport()];

foreach (Report report in reports)
{
    report.Print();
}

abstract class Report
{
    public void Print()
    {
        Console.WriteLine($"== {Title} ==");

        foreach (string line in Lines())
        {
            Console.WriteLine(line);
        }

        Console.WriteLine(Footer());
    }

    protected abstract string Title { get; }

    protected abstract string[] Lines();

    protected virtual string Footer() => "--";
}

class GradeReport : Report
{
    protected override string Title => "Оцінки";

    protected override string[] Lines() => ["Ірина: 11", "Павло: 9"];

    protected override string Footer() => "середній бал: 10";
}

class AttendanceReport : Report
{
    protected override string Title => "Відвідування";

    protected override string[] Lines() => ["Ірина: 14 із 15", "Павло: 12 із 15"];
}
