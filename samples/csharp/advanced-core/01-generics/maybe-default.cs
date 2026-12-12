// T? без обмежень не перетворює int на int?
int[] noNumbers = [];
string[] noWords = [];

int number = Finder.FirstOrDefault(noNumbers);
string? word = Finder.FirstOrDefault(noWords);
int? missing = Finder.FirstOrNull(noNumbers);

Console.WriteLine($"FirstOrDefault, int:    {number}");
Console.WriteLine($"FirstOrDefault, string: {word ?? "null"}");
Console.WriteLine($"FirstOrNull, int:       {(missing is null ? "null" : $"{missing}")}");

static class Finder
{
    public static T? FirstOrDefault<T>(T[] items) =>
        items.Length > 0 ? items[0] : default;

    public static T? FirstOrNull<T>(T[] items) where T : struct =>
        items.Length > 0 ? items[0] : null;
}
