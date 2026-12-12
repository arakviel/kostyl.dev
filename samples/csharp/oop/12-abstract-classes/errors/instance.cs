// Об'єкт абстрактного класу створити не можна
Shape shape = new Shape();
Console.WriteLine(shape.Name);

abstract class Shape
{
    public abstract string Name { get; }
}
