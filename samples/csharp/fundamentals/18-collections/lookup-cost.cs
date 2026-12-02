using System.Diagnostics;

// Пошук у List і HashSet: 100 000 елементів, 2 000 запитів, які не знаходять елемента (Release)
const int N = 100_000;
const int Queries = 2_000;
List<int> list = [];
Dictionary<int, int> dict = [];
for (int i = 0; i < N; i++)
{
    list.Add(i);
    dict[i] = i;
}
HashSet<int> set = new(list);

// прогрів
for (int i = 0; i < 20; i++) { list.Contains(-1); set.Contains(-1); dict.ContainsKey(-1); }

Stopwatch sw = Stopwatch.StartNew();
int found = 0;
for (int i = 0; i < Queries; i++) { if (list.Contains(-1 - i)) found++; }
double listMs = sw.Elapsed.TotalMilliseconds;

sw.Restart();
for (int i = 0; i < Queries; i++) { if (set.Contains(-1 - i)) found++; }
double setMs = sw.Elapsed.TotalMilliseconds;

sw.Restart();
for (int i = 0; i < Queries; i++) { if (dict.ContainsKey(-1 - i)) found++; }
double dictMs = sw.Elapsed.TotalMilliseconds;

Console.WriteLine($"List.Contains:       {listMs,9:F3} мс на {Queries:N0} запитів");
Console.WriteLine($"HashSet.Contains:    {setMs,9:F3} мс");
Console.WriteLine($"Dictionary.Contains: {dictMs,9:F3} мс");
Console.WriteLine($"List повільніший за HashSet у {listMs / setMs:N0} разів (знайдено: {found})");
