// Публічне поле-делегат: сторонній код стирає підписників і викликає їх сам
Thermometer thermometer = new Thermometer();

thermometer.changed += Screen.Show;
thermometer.changed = Journal.Write; // описка: = замість +=

thermometer.Set(21);
thermometer.changed?.Invoke(100);    // сповіщення, якого не було

class Thermometer
{
    public Action<int>? changed;

    public void Set(int degrees) => changed?.Invoke(degrees);
}

static class Screen
{
    public static void Show(int degrees) => Console.WriteLine($"екран: {degrees}");
}

static class Journal
{
    public static void Write(int degrees) => Console.WriteLine($"журнал: {degrees}");
}
