// Звичайна ієрархія відкрита: потрібна гілка _
Shape shape = new Circle();

Console.WriteLine(shape switch
{
    Circle => "коло",
    Square => "квадрат"
});

abstract class Shape;

sealed class Circle : Shape;

sealed class Square : Shape;
