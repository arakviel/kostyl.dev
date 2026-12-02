// Змінна класу зберігає посилання: присвоєння копіює посилання, а не об'єкт
Point a = new Point();
a.x = 1;
a.y = 2;

Point b = a;            // обидві змінні вказують на один об'єкт
b.x = 100;
Console.WriteLine($"a = ({a.x}, {a.y}), b = ({b.x}, {b.y})");
Console.WriteLine($"ReferenceEquals(a, b) = {ReferenceEquals(a, b)}");

Point c = new Point();
c.x = 100;
c.y = 2;
Console.WriteLine($"c = ({c.x}, {c.y}): дані ті самі, що в a");
Console.WriteLine($"a == c: {a == c}, a.Equals(c): {a.Equals(c)}, ReferenceEquals(a, c): {ReferenceEquals(a, c)}");

b = new Point();        // b тепер вказує на новий об'єкт, a не змінився
b.x = -5;
Console.WriteLine($"після b = new Point(): a.x = {a.x}, b.x = {b.x}");

class Point
{
    public int x;
    public int y;
}
