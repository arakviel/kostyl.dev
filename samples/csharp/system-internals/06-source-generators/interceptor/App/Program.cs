// У коді лише виклики Add, журнал додає генератор
Console.WriteLine(Calculator.Add(2, 3));
Console.WriteLine(Calculator.Add(10, 5));

static class Calculator
{
    public static int Add(int a, int b) => a + b;
}
