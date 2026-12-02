Console.WriteLine($"Area(3)       → {Shape.Area(3)}");
Console.WriteLine($"Area(3, 4)    → {Shape.Area(3, 4)}");
Console.WriteLine($"Area(2.5)     → {Shape.Area(2.5)}");
Console.WriteLine($"Area(3L)      → {Shape.Area(3L)}");
Console.WriteLine($"Area(2.5f, 2) → {Shape.Area(2.5f, 2)}");

static class Shape
{
    public static string Area(int side) => "квадрат int";
    public static string Area(double radius) => "круг double";
    public static string Area(int w, int h) => "прямокутник int, int";
    public static string Area(double w, double h) => "прямокутник double, double";
}
