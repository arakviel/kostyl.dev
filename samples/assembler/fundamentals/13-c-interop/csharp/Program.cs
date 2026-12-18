using System.Runtime.InteropServices;

Console.WriteLine(calc(5, 7, 2));
Console.WriteLine(calc(long.MaxValue, 1, 0));

[DllImport("asmcalc")]
static extern long calc(long a, long b, long c);
