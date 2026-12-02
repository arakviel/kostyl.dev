// Первинний конструктор: параметри записують у заголовку класу
Circle circle = new Circle(3);
Console.WriteLine($"радіус 3: довжина {circle.Circumference():F2}, площа {circle.Area():F2}");

Rectangle rectangle = new Rectangle(3, 4);
Console.WriteLine($"{rectangle.width} x {rectangle.height}, площа {rectangle.Area()}");
rectangle.width = 10;
Console.WriteLine($"після зміни поля: {rectangle.width} x {rectangle.height}, площа {rectangle.Area()}");

try
{
    new Rectangle(0, 4);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"{ex.GetType().Name}: {ex.ActualValue}");
}

// параметр radius доступний у всіх методах класу, окремого поля немає
class Circle(double radius)
{
    public double Circumference() => 2 * Math.PI * radius;
    public double Area() => Math.PI * radius * radius;
}

// параметри записують у поля, якщо їх потрібно змінювати чи показувати ззовні
class Rectangle(int width, int height)
{
    public int width = Positive(width);
    public int height = Positive(height);

    public int Area() => width * height;

    private static int Positive(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
        return value;
    }
}
