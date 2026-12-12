// Розв'язок «Спробуйте: версії»
Release first = new Release(2, 10);
Release second = new Release(2, 9);

Console.WriteLine($"2.10 > 2.9: {first > second}");
Console.WriteLine($"2.10 < 2.9: {first < second}");
Console.WriteLine($"2.9 <= 2.9: {second <= new Release(2, 9)}");

class Release
{
    public int Major { get; }
    public int Minor { get; }

    public Release(int major, int minor) => (Major, Minor) = (major, minor);

    public static bool operator >(Release left, Release right) =>
        left.Major != right.Major ? left.Major > right.Major : left.Minor > right.Minor;

    public static bool operator <(Release left, Release right) => right > left;

    public static bool operator >=(Release left, Release right) => !(left < right);

    public static bool operator <=(Release left, Release right) => !(left > right);
}
