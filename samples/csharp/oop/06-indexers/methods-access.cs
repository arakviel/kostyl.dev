// Доступ до елементів закритого масиву через пару методів
Week week = new Week();
week.SetLesson(0, "Алгоритми");
week.SetLesson(1, "Бази даних");
Console.WriteLine($"понеділок: {week.GetLesson(0)}, вівторок: {week.GetLesson(1)}");

class Week
{
    private string[] _lessons = ["", "", "", "", ""];

    public string GetLesson(int day) => _lessons[day];

    public void SetLesson(int day, string lesson)
    {
        _lessons[day] = lesson;
    }
}
