// Індексатор: об'єкт читають і записують за допомогою квадратних дужок
Week week = new Week();
week[0] = "Алгоритми";
week[1] = "Бази даних";
Console.WriteLine($"понеділок: {week[0]}, вівторок: {week[1]}");

class Week
{
    private string[] _lessons = ["", "", "", "", ""];

    public string this[int day]
    {
        get
        {
            return _lessons[day];
        }
        set
        {
            _lessons[day] = value;
        }
    }
}
