// Одна функція друкування, чотири операції
Print(12, 4, Calc.Add, "+");
Print(12, 4, Calc.Subtract, "-");
Print(12, 4, Calc.Multiply, "*");
Print(12, 4, Calc.Divide, "/");

static void Print(int left, int right, Operation operation, string sign)
{
    Console.WriteLine($"{left} {sign} {right} = {operation(left, right)}");
}

delegate int Operation(int left, int right);

static class Calc
{
    public static int Add(int left, int right) => left + right;

    public static int Subtract(int left, int right) => left - right;

    public static int Multiply(int left, int right) => left * right;

    public static int Divide(int left, int right) => left / right;
}
