// Явно реалізований метод не віртуальний
new SalesReport();

interface IReport
{
    void Print();
}

class Report : IReport
{
    void IReport.Print() { }
}

class SalesReport : Report
{
    public override void Print() { }
}
