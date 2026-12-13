// Час зростає вдвічі з кожним новим символом (запускати з -c Release)
using System.Diagnostics;
using System.Text.RegularExpressions;

var risky = new Regex("^(a+)+$");

foreach (int length in new[] { 18, 20, 22, 24 })
{
    string input = new string('a', length) + "!";
    var watch = Stopwatch.StartNew();

    risky.IsMatch(input);

    Console.WriteLine($"{length} літер: {watch.Elapsed.TotalMilliseconds:F0} мс");
}
