// Статичний член реалізують саме статичним
class Program
{
    static void Main()
    {
    }
}

interface IUnit
{
    static abstract string Symbol { get; }
}

class Meter : IUnit
{
    public string Symbol => "м";
}

class Foot : IUnit
{
}
