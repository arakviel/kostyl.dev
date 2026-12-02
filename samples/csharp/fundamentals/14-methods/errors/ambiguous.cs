Console.WriteLine(Show.Mix(1, 1));

static class Show
{
    public static string Mix(int a, double b) => "int, double";
    public static string Mix(double a, int b) => "double, int";
}
