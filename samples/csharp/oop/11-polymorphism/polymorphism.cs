// Поведінка живе в самих класах: цикл не знає, скільки їх є
Shape[] shapes = [new Circle(), new Rectangle(), new Triangle()];

foreach (Shape shape in shapes)
{
    Console.WriteLine($"{shape.Name}: кутів {shape.Corners}");
}

class Shape
{
    public virtual string Name => "фігура";

    public virtual int Corners => 0;
}

class Circle : Shape
{
    public override string Name => "круг";
}

class Rectangle : Shape
{
    public override string Name => "прямокутник";

    public override int Corners => 4;
}

class Triangle : Shape
{
    public override string Name => "трикутник";

    public override int Corners => 3;
}
