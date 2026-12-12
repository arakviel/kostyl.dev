// C# 15: від closed-класу наслідують лише в тій самій збірці
Shape shape = new Circle();

string kind = shape switch
{
    Circle => "коло",
    Square => "квадрат",
};
Console.WriteLine(kind);

closed class Shape { }

class Circle : Shape { }

class Square : Shape { }
