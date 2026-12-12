// Власний тип реалізує IParsable<T> і працює з тим самим узагальненим кодом
using System.Globalization;

Console.WriteLine(ReadOr("3:4", new Point(0, 0)));
Console.WriteLine(ReadOr("три:4", new Point(0, 0)));
Console.WriteLine(ReadOr("12", 0));
Console.WriteLine(ReadOr("дванадцять", -1));

static T ReadOr<T>(string text, T fallback) where T : IParsable<T> =>
    T.TryParse(text, CultureInfo.InvariantCulture, out T? value) ? value : fallback;

readonly record struct Point(int X, int Y) : IParsable<Point>
{
    public static Point Parse(string text, IFormatProvider? provider)
    {
        if (TryParse(text, provider, out Point point))
        {
            return point;
        }

        throw new FormatException($"Не точка: {text}");
    }

    public static bool TryParse(string? text, IFormatProvider? provider, out Point point)
    {
        point = default;
        string[] parts = (text ?? "").Split(':');

        if (parts.Length != 2
            || !int.TryParse(parts[0], provider, out int x)
            || !int.TryParse(parts[1], provider, out int y))
        {
            return false;
        }

        point = new Point(x, y);
        return true;
    }
}
