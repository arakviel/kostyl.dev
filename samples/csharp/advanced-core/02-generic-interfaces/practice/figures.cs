// Фігура за назвою типу: периметр без жодного наперед створеного об'єкта
Describe<Triangle>(5);
Describe<Square>(5);
Describe<Hexagon>(5);

static void Describe<T>(int side) where T : IFigure<T>
{
    T figure = T.Create(side);
    Console.WriteLine($"{T.Name}: кутів {T.Corners}, периметр {figure.Side * T.Corners}");
}

interface IFigure<TSelf> where TSelf : IFigure<TSelf>
{
    static abstract string Name { get; }

    static abstract int Corners { get; }

    static abstract TSelf Create(int side);

    int Side { get; }
}

record Triangle(int Side) : IFigure<Triangle>
{
    public static string Name => "трикутник";

    public static int Corners => 3;

    public static Triangle Create(int side) => new Triangle(side);
}

record Square(int Side) : IFigure<Square>
{
    public static string Name => "квадрат";

    public static int Corners => 4;

    public static Square Create(int side) => new Square(side);
}

record Hexagon(int Side) : IFigure<Hexagon>
{
    public static string Name => "шестикутник";

    public static int Corners => 6;

    public static Hexagon Create(int side) => new Hexagon(side);
}
