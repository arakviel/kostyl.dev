// Практичне завдання 2: статистика оцінок
Statistics statistics = new Statistics();
statistics.Add(9);
statistics.Add(12);
statistics.Add(7);

var (min, max, average) = statistics;
Console.WriteLine($"мінімум {min}, максимум {max}, середнє {average:F2}");

var (_, best, _) = statistics;
Console.WriteLine($"найкраща: {best}");

class Statistics
{
    private readonly List<int> _grades = [];
    private int _sum;

    public void Add(int grade)
    {
        _grades.Add(grade);
        _sum += grade;
    }

    public void Deconstruct(out int min, out int max, out double average)
    {
        if (_grades.Count == 0)
        {
            throw new InvalidOperationException("оцінок ще немає");
        }

        min = _grades[0];
        max = _grades[0];
        foreach (int grade in _grades)
        {
            min = Math.Min(min, grade);
            max = Math.Max(max, grade);
        }
        average = (double)_sum / _grades.Count;
    }
}
