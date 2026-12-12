// Конфлікт двох реалізацій розв'язує клас
IShape[] shapes = [new Frame(), new Spot(), new Badge()];

foreach (IShape shape in shapes)
{
    Console.WriteLine(shape.Describe());
}

interface IShape
{
    string Describe() => "фігура";
}

interface IOutlined : IShape
{
    string IShape.Describe() => "контур";
}

interface IFilled : IShape
{
    string IShape.Describe() => "заливка";
}

class Frame : IOutlined;

class Spot : IFilled;

class Badge : IOutlined, IFilled
{
    public string Describe() => "контур і заливка";
}
