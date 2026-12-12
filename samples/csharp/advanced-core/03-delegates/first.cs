// Делегат — тип, значенням якого є метод
Rule rule = Checks.IsEven;
Console.WriteLine(rule(4));
Console.WriteLine(rule(5));

rule = Checks.IsPositive;
Console.WriteLine(rule(5));

int[] numbers = [4, -2, 7, 0, 10];
Console.WriteLine(Count(numbers, Checks.IsEven));
Console.WriteLine(Count(numbers, Checks.IsPositive));

static int Count(int[] numbers, Rule rule)
{
    int count = 0;

    foreach (int number in numbers)
    {
        if (rule(number))
        {
            count++;
        }
    }

    return count;
}

delegate bool Rule(int number);

static class Checks
{
    public static bool IsEven(int number) => number % 2 == 0;

    public static bool IsPositive(int number) => number > 0;
}
