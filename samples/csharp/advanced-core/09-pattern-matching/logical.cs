// and, or, not і дужки
int[] codes = [200, 301, 404, 503];

foreach (int code in codes)
{
    bool ok = code is >= 200 and < 300;
    bool failed = code is >= 400 and < 500 or >= 500 and < 600;
    bool other = code is not (200 or 404);

    Console.WriteLine($"{code}: успіх {ok,-5} помилка {failed,-5} інший {other}");
}

char c = 'k';
string? title = "C#";

Console.WriteLine(c is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z'));
Console.WriteLine(title is not null and not "");
