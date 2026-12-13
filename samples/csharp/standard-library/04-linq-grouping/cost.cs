// З'єднання через хеш-таблицю проти вкладеного перебору (запускати з -c Release)
using System.Diagnostics;

const int Count = 20_000;
int[] ids = Enumerable.Range(0, Count).ToArray();
int[] others = Enumerable.Range(0, Count).ToArray();

var watch = Stopwatch.StartNew();
int nested = ids.SelectMany(id => others.Where(other => other == id)).Count();
Console.WriteLine($"SelectMany + Where: {nested} пар, {watch.Elapsed.TotalMilliseconds:F0} мс");

watch.Restart();
int joined = ids.Join(others, id => id, other => other, (id, other) => id).Count();
Console.WriteLine($"Join:               {joined} пар, {watch.Elapsed.TotalMilliseconds:F0} мс");
