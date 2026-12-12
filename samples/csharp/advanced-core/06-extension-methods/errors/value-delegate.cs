// Делегат з методу розширення значущого типу створити не можна
Func<bool> even = 7.IsEven;

static class Extensions
{
    public static bool IsEven(this int number) => number % 2 == 0;
}
