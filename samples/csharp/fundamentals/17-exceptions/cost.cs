using System.Diagnostics;

// Замір: розбір неправильних рядків через виняток і через TryParse (запускайте в Release)
const int Count = 20_000;
string[] bad = new string[Count];
Array.Fill(bad, "12x");

// прогрів
for (int i = 0; i < 200; i++) { ParseWithCatch("x"); int.TryParse("x", out _); }

Stopwatch sw = Stopwatch.StartNew();
int failed = 0;
foreach (string s in bad) { if (!ParseWithCatch(s)) failed++; }
double catchMs = sw.Elapsed.TotalMilliseconds;

sw.Restart();
int failed2 = 0;
foreach (string s in bad) { if (!int.TryParse(s, out _)) failed2++; }
double tryMs = sw.Elapsed.TotalMilliseconds;

Console.WriteLine($"Parse + catch: {catchMs,9:F2} мс на {Count:N0} помилок ({catchMs * 1000 / Count:F2} мкс на помилку)");
Console.WriteLine($"TryParse:      {tryMs,9:F2} мс на {Count:N0} помилок ({tryMs * 1000 / Count:F4} мкс на помилку)");
Console.WriteLine($"різниця: у {catchMs / tryMs:N0} разів (failed = {failed}, {failed2})");

static bool ParseWithCatch(string s)
{
    try
    {
        _ = int.Parse(s);
        return true;
    }
    catch (FormatException)
    {
        return false;
    }
}
