// Оператори верхнього рівня, функції і типи: порядок у файлі
using System.Text;

int total = 0;                     // локальна змінна методу <Main>$, а не поле

foreach (string arg in args)
{
    total += Weight(arg);
}
Console.WriteLine($"total = {total}");
Console.WriteLine(new Greeter().Hello("світ"));

// локальна функція бачить локальні змінні top-level коду
int Weight(string text)
{
    return text.Length + total;
}

// типи оголошують після операторів
class Greeter
{
    public string Hello(string name)
    {
        return $"Привіт, {name}!";
    }
}
