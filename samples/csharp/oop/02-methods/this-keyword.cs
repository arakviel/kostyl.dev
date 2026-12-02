// this: посилання на об'єкт, на якому викликано метод
Rectangle r = new Rectangle();
r.SetSize(4, 3);
Console.WriteLine($"після SetSize: {r.width} x {r.height}");

// метод, що повертає this, дозволяє будувати ланцюжок викликів
r.Scale(2).Scale(3);
Console.WriteLine($"після Scale(2).Scale(3): {r.width} x {r.height}");

Rectangle same = r.Scale(1);
Console.WriteLine($"Scale повернув той самий об'єкт: {ReferenceEquals(r, same)}");

Console.WriteLine($"r.IsSameObject(r): {r.IsSameObject(r)}");
Console.WriteLine($"r.IsSameObject(новий): {r.IsSameObject(new Rectangle())}");

Console.WriteLine(r.Describe());

class Rectangle
{
    public int width;
    public int height;

    public void SetSize(int width, int height)
    {
        this.width = width;        // ліворуч поле, праворуч параметр
        this.height = height;
    }

    public Rectangle Scale(int factor)
    {
        width *= factor;
        height *= factor;
        return this;
    }

    public int Area()
    {
        return width * height;
    }

    // this передають як аргумент: «чи це той самий об'єкт, що other»
    public bool IsSameObject(Rectangle other)
    {
        return ReferenceEquals(this, other);
    }

    public string Describe()
    {
        return $"{width} x {height}, площа {this.Area()}";
    }
}
