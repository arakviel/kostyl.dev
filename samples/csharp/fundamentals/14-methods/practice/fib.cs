// Кількість викликів наївної рекурсії проти запам'ятовування і циклу
using System.Diagnostics;

long calls = 0;
long Fib(int n)
{
    calls++;
    return n < 2 ? n : Fib(n - 1) + Fib(n - 2);
}

long[] memo = new long[91];
long FibMemo(int n)
{
    calls++;
    if (n < 2)
        return n;
    if (memo[n] != 0)
        return memo[n];
    return memo[n] = FibMemo(n - 1) + FibMemo(n - 2);
}

Console.WriteLine($"{"n",3}{"Fib(n)",12}{"викликів",14}{"мс",8}   {"з пам'яттю",12}{"викликів",10}");
foreach (int n in new[] { 10, 20, 30, 35, 40 })
{
    calls = 0;
    var sw = Stopwatch.StartNew();
    long plain = Fib(n);
    sw.Stop();
    long plainCalls = calls;

    calls = 0;
    Array.Clear(memo);
    long memoized = FibMemo(n);
    Console.WriteLine($"{n,3}{plain,12}{plainCalls,14}{sw.Elapsed.TotalMilliseconds,8:F0}   {memoized,12}{calls,10}");
}
