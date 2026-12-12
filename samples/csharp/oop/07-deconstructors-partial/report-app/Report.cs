// Дані й операції над ними
partial class Report
{
    private readonly List<string> _days = [];
    private int _total;

    public string Title { get; }

    public Report(string title)
    {
        Title = title;
    }

    public void Add(string day, int amount)
    {
        _days.Add($"{day}: {amount}");
        _total += amount;
    }
}
