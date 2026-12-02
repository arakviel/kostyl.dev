Box a = new Box();
a.size = 5;
Box b = a;
Box c = new Box();
c.size = 5;

b.size = 7;
Console.WriteLine($"a.size = {a.size}");
Console.WriteLine($"c.size = {c.size}");
Console.WriteLine($"a == b: {a == b}");
Console.WriteLine($"a == c: {a == c}");

c = a;
c.size = 1;
Console.WriteLine($"a.size = {a.size}");

class Box
{
    public int size;
}
