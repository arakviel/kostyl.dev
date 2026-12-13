// Рівень 1. Вид трикутника за сторонами
(int, int, int)[] triangles = [(3, 3, 3), (5, 5, 8), (3, 4, 5), (1, 2, 9), (0, 4, 4)];

foreach (var (a, b, c) in triangles)
{
    string kind = (a, b, c) switch
    {
        ( <= 0, _, _) or (_, <= 0, _) or (_, _, <= 0) => "недодатна сторона",
        _ when a + b <= c || a + c <= b || b + c <= a => "не існує",
        _ when a == b && b == c => "рівносторонній",
        _ when a == b || b == c || a == c => "рівнобедрений",
        _ => "різносторонній"
    };

    Console.WriteLine($"{a} {b} {c}: {kind}");
}
