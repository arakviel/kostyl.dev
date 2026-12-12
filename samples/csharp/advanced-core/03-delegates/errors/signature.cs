// Делегат приймає лише методи з відповідною сигнатурою
Rule rule = Checks.Answer;
Rule even = Checks.IsEven;
even("чотири");
var writer = Console.WriteLine;

delegate bool Rule(int number);

static class Checks
{
    public static bool IsEven(int number) => number % 2 == 0;

    public static int Answer() => 42;
}
