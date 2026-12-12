// Однакова сигнатура не робить два типи делегатів сумісними
Rule rule = Checks.IsEven;
Check check = rule;

delegate bool Rule(int number);

delegate bool Check(int number);

static class Checks
{
    public static bool IsEven(int number) => number % 2 == 0;
}
