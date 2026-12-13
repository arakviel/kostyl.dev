// EnumerateMatches: позиції збігів без об'єктів Match
using System.Text.RegularExpressions;

var digits = new Regex(@"\d+");
string text = "a1 b22 c333";
int total = 0;

long start = GC.GetAllocatedBytesForCurrentThread();

for (int i = 0; i < 1000; i++)
{
    foreach (Match match in digits.Matches(text))
    {
        total += match.Length;
    }
}

long bytes = GC.GetAllocatedBytesForCurrentThread() - start;
Console.WriteLine($"Matches:          {bytes} байтів");

start = GC.GetAllocatedBytesForCurrentThread();

for (int i = 0; i < 1000; i++)
{
    foreach (ValueMatch match in digits.EnumerateMatches(text))
    {
        total += match.Length;
    }
}

bytes = GC.GetAllocatedBytesForCurrentThread() - start;
Console.WriteLine($"EnumerateMatches: {bytes} байтів");
Console.WriteLine(total);
