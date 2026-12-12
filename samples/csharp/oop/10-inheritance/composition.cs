// Наслідування віддає назовні все з базового класу, композиція — лише оголошене
InheritedSchedule first = new InheritedSchedule();
first.AddLesson("Алгоритми");
first.Add("");                          // метод List<string> обходить перевірку
Console.WriteLine($"наслідування, занять: {first.Count}");

Schedule second = new Schedule();
second.AddLesson("Алгоритми");
Console.WriteLine($"композиція, занять: {second.Count}");

class InheritedSchedule : List<string>
{
    public void AddLesson(string lesson)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(lesson);
        Add(lesson);
    }
}

class Schedule
{
    private readonly List<string> _lessons = [];

    public int Count => _lessons.Count;

    public void AddLesson(string lesson)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(lesson);
        _lessons.Add(lesson);
    }
}
