// Перевірки типу: новий клас мовчки потрапляє в останню гілку
Shape[] shapes = [new Circle(), new Rectangle(), new Triangle()];

foreach (Shape shape in shapes)
{
    Console.WriteLine(Describe(shape));
}

string Describe(Shape shape)
{
    if (shape is Circle)
    {
        return "круг: кутів 0";
    }

    if (shape is Rectangle)
    {
        return "прямокутник: кутів 4";
    }

    return "невідома фігура";
}

class Shape { }

class Circle : Shape { }

class Rectangle : Shape { }

class Triangle : Shape { }
