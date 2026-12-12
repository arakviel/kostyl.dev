// IParsable<T>: один метод розбирає рядок у значення різних типів
using System.Globalization;

int[] ages = ReadAll<int>("18;21;19");
double[] prices = ReadAll<double>("19.5;7");
DateOnly[] dates = ReadAll<DateOnly>("2026-03-01;2026-12-31");

Console.WriteLine(string.Join(" | ", ages));
Console.WriteLine((prices[0] + prices[1]).ToString(CultureInfo.InvariantCulture));
Console.WriteLine($"{dates[0].DayOfWeek}, {dates[1].DayOfWeek}");
Console.WriteLine(ReadAll<double>("1,5")[0]);

static T[] ReadAll<T>(string line) where T : IParsable<T>
{
    string[] parts = line.Split(';');
    T[] values = new T[parts.Length];

    for (int i = 0; i < parts.Length; i++)
    {
        values[i] = T.Parse(parts[i], CultureInfo.InvariantCulture);
    }

    return values;
}
