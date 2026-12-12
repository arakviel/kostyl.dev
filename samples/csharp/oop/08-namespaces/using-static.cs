// using static відкриває static-члени одного класу
using static System.Console;
using static System.Math;
using static Money;

double side = Sqrt(Pow(3, 2) + Pow(4, 2));
WriteLine($"гіпотенуза: {side}");
WriteLine($"більше з двох: {Max(10, 7)}");
WriteLine(Format(1250m * (1 + VatRate)));

static class Money
{
    public const decimal VatRate = 0.20m;

    public static string Format(decimal amount) => $"{amount:F2} грн";
}
