// Виклик методу за іменем
#:property PublishAot=false
using System.Reflection;

Calculator calculator = new();
Type type = typeof(Calculator);

MethodInfo add = type.GetMethod("Add", [typeof(int), typeof(int)])!;
object? sum = add.Invoke(calculator, [2, 3]);
Console.WriteLine($"{sum} ({sum!.GetType().Name})");

MethodInfo square = type.GetMethod("Square")!;
Console.WriteLine(square.Invoke(null, [7]));

try
{
    type.GetMethod("Add");
}
catch (AmbiguousMatchException)
{
    Console.WriteLine("Add перевантажений: вкажіть типи параметрів");
}

try
{
    type.GetMethod("Divide")!.Invoke(calculator, [1, 0]);
}
catch (TargetInvocationException ex)
{
    Console.WriteLine($"{ex.GetType().Name} -> {ex.InnerException!.GetType().Name}");
}

class Calculator
{
    public int Add(int a, int b) => a + b;

    public double Add(double a, double b) => a + b;

    public static int Square(int value) => value * value;

    public int Divide(int a, int b) => a / b;
}
