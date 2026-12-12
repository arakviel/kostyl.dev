// Справжній генератор коду .NET: реалізацію методу Pattern пише компілятор
using System.Text.RegularExpressions;

Console.WriteLine(Codes.Pattern().IsMatch("AB-123"));
Console.WriteLine(Codes.Pattern().IsMatch("123"));

static partial class Codes
{
    [GeneratedRegex("^[A-Z]{2}-[0-9]{3}$")]
    public static partial Regex Pattern();
}
