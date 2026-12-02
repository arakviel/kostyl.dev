[assembly: System.CLSCompliant(true)]

Console.WriteLine(Sizes.Big());

public static class Sizes
{
    public static decimal Big()
    {
        return 18_000_000_000_000_000_000;
    }
}
