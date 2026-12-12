// Усі форми лямбда-виразу
Func<int> answer = () => 42;
Func<int, int> square = x => x * x;
Func<int, int, int> add = (x, y) => x + y;
Func<int, int, int> typed = (int x, int y) => x * y;
Func<int, int, int> first = (x, _) => x;
Action<string> print = text => Console.WriteLine(text);

Func<int, string> sign = number =>
{
    if (number == 0)
    {
        return "нуль";
    }

    return number > 0 ? "додатне" : "від'ємне";
};

var cube = (int x) => x * x * x;
var pick = object (bool flag) => flag ? 1 : "два";
var greet = (string name = "друже") => $"Привіт, {name}!";
var count = (params int[] values) => values.Length;
Parser<int> parse = (text, out result) => int.TryParse(text, out result);

Console.WriteLine($"{answer()} {square(5)} {add(2, 3)} {typed(2, 3)} {first(7, 9)}");
print(sign(-4));
Console.WriteLine($"{cube(3)} {pick(true)} {pick(false)}");
Console.WriteLine($"{greet()} {greet("Олено")}");
Console.WriteLine(count(1, 2, 3));
Console.WriteLine($"{parse("7", out int seven)} {seven}");
Console.WriteLine(cube.GetType());

delegate bool Parser<T>(string text, out T result);
