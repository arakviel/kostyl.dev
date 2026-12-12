// Викликати через base абстрактний метод нема чого: реалізації не існує
Console.WriteLine(new Circle().Describe());

abstract class Shape
{
    public abstract string Describe();
}

class Circle : Shape
{
    public override string Describe() => base.Describe() + " круг";
}
