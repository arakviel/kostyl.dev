// Поглиблений розділ: рекурсія — метод викликає сам себе
Console.WriteLine($"Factorial(5) = {Factorial(5)}");
Console.WriteLine($"SumDigits(90210) = {SumDigits(90210)}");
Console.WriteLine($"Power(2, 10) = {Power(2, 10)}");
Console.WriteLine();
Trace(3, 0);

static long Factorial(int n)
{
    if (n <= 1)
        return 1;                  // базовий випадок: рекурсія зупиняється
    return n * Factorial(n - 1);   // рекурсивний випадок: задача менша
}

static int SumDigits(int n) => n < 10 ? n : n % 10 + SumDigits(n / 10);

static long Power(long b, int e) => e == 0 ? 1 : b * Power(b, e - 1);

// кожен виклик друкує вхід і вихід, відступ показує глибину
static void Trace(int n, int depth)
{
    string pad = new string(' ', depth * 2);
    Console.WriteLine($"{pad}→ Trace({n})");
    if (n > 1)
        Trace(n - 1, depth + 1);
    Console.WriteLine($"{pad}← Trace({n})");
}
