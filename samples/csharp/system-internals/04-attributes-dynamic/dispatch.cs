// Перевантаження з dynamic вибирається за фактичним типом
#:property PublishAot=false

Shape[] shapes = [new Circle(), new Square()];

foreach (Shape shape in shapes)
{
    Console.WriteLine($"{Printer.Describe(shape)} | {Printer.Describe((dynamic)shape)}");
}

static class Printer
{
    public static string Describe(Shape shape) => "фігура";

    public static string Describe(Circle circle) => "коло";

    public static string Describe(Square square) => "квадрат";
}

class Shape;

class Circle : Shape;

class Square : Shape;
