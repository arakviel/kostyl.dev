// Скільки викликів витримує стек: запустіть dotnet run -- 0, 1, 2 (і з -c Release).
int variant = args.Length > 0 && int.TryParse(args[0], out int v) ? v : 0;
Console.WriteLine($"варіант {variant}");
Console.Out.Flush();
long result = variant switch
{
    1 => Dive1(1),
    2 => Dive2(1),
    _ => Dive0(1),
};
Console.WriteLine(result);

static long Dive0(long n) => Dive0(n + 1) + 1;

static long Dive1(long n)
{
    long a = n * 2, b = n * 3, c = n * 4, d = n * 5;
    return Dive1(n + 1) + a + b + c + d;
}

static long Dive2(long n)
{
    long a = n * 2, b = n * 3, c = n * 4, d = n * 5, e = n * 6, f = n * 7, g = n * 8, h = n * 9;
    long i = n * 10, j = n * 11, k = n * 12, l = n * 13, m = n * 14, o = n * 15, p = n * 16, q = n * 17;
    return Dive2(n + 1) + a + b + c + d + e + f + g + h + i + j + k + l + m + o + p + q;
}
