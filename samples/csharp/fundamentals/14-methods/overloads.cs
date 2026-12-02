Console.WriteLine($"Print(5)               → {Show.Print(5)}");
Console.WriteLine($"Print((byte)5)         → {Show.Print((byte)5)}");
Console.WriteLine($"Print((short)5)        → {Show.Print((short)5)}");
Console.WriteLine($"Print('a')             → {Show.Print('a')}");
Console.WriteLine($"Print(5L)              → {Show.Print(5L)}");
Console.WriteLine($"Print(5u)              → {Show.Print(5u)}");
Console.WriteLine($"Print(5.0f)            → {Show.Print(5.0f)}");
Console.WriteLine($"Print(5m)              → {Show.Print(5m)}");
Console.WriteLine($"Print(\"x\")             → {Show.Print("x")}");
Console.WriteLine($"Print(null)            → {Show.Print(null)}");
Console.WriteLine($"Print(new int[0])      → {Show.Print(new int[0])}");

static class Show
{
    public static string Print(int x) => "int";
    public static string Print(long x) => "long";
    public static string Print(double x) => "double";
    public static string Print(string x) => "string";
    public static string Print(object x) => "object";
}
