// Правила абстрактних членів, які перевіряє компілятор
abstract class Shape
{
    public abstract string Name { get; }

    public abstract double Area { get; }
}

class Triangle : Shape
{
    public override string Name => "трикутник";
}

class Square : Shape
{
    public override string Name => "квадрат";

    public override double Area => 1;

    public abstract void Draw();
}

abstract class Line
{
    public abstract void Draw() { }
}

abstract sealed class Point { }
