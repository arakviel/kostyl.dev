// 1. локальна функція top-level коду: повний запис з блоком і return
int Square(int x)
{
    return x * x;
}

// 2. метод-вираз: тіло — один вираз після =>
int Cube(int x) => x * x * x;

// 3. void: нічого не повертає
void Line() => Console.WriteLine(new string('-', 24));

Line();
Console.WriteLine($"Square(5) = {Square(5)}, Cube(3) = {Cube(3)}");

// 4. static-методи класу: ім'я класу + крапка
Console.WriteLine($"Calc.Max(7, 12) = {Calc.Max(7, 12)}");
Console.WriteLine($"Calc.IsEven(10) = {Calc.IsEven(10)}");
Console.WriteLine($"Calc.Clamp(150, 0, 100) = {Calc.Clamp(150, 0, 100)}");
Console.WriteLine($"Calc.SumOfSquares([1, 2, 3]) = {Calc.SumOfSquares([1, 2, 3])}");
Line();

// клас — лише контейнер для методів (класи — модуль ООП)
static class Calc
{
    public static int Max(int a, int b)
    {
        if (a > b)
            return a;
        return b;
    }

    public static bool IsEven(int n) => n % 2 == 0;

    public static int Clamp(int value, int min, int max) =>
        value < min ? min : value > max ? max : value;

    public static int SumOfSquares(int[] items)
    {
        int sum = 0;
        foreach (int item in items)
            sum += Sq(item);
        return sum;

        // 5. локальна функція всередині методу
        static int Sq(int x) => x * x;
    }
}
