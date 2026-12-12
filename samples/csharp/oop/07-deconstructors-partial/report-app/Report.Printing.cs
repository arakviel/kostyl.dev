// Виведення звіту
partial class Report
{
    public void Print()
    {
        Console.WriteLine(Title);
        foreach (string line in _days)
        {
            Console.WriteLine($"  {line}");
        }
        Console.WriteLine($"разом: {_total}");
    }
}
