// Перетворення масиву двома кроками
double[] celsius = [-10, 0, 36.6];
double[] fahrenheit = Map(celsius, Temperature.ToFahrenheit);
string[] labels = Map(fahrenheit, Temperature.Label);

Console.WriteLine(string.Join("; ", labels));

static TResult[] Map<T, TResult>(T[] items, Func<T, TResult> transform)
{
    TResult[] result = new TResult[items.Length];

    for (int i = 0; i < items.Length; i++)
    {
        result[i] = transform(items[i]);
    }

    return result;
}

static class Temperature
{
    public static double ToFahrenheit(double celsius) => celsius * 9 / 5 + 32;

    public static string Label(double fahrenheit) => $"{Math.Round(fahrenheit)} °F";
}
