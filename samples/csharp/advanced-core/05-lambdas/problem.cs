// Одне й те саме правило: окремим методом і лямбдою
List<int> numbers = [4, -2, 7, 0, 10];

List<int> byName = numbers.FindAll(Checks.IsPositive);
List<int> byLambda = numbers.FindAll(number => number > 0);

Console.WriteLine(string.Join(" ", byName));
Console.WriteLine(string.Join(" ", byLambda));

static class Checks
{
    public static bool IsPositive(int number) => number > 0;
}
