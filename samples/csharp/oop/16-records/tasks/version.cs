AppVersion first = new AppVersion(1, 4, 9);
AppVersion patch = first.NextPatch();
AppVersion minor = patch.NextMinor();

Console.WriteLine(first);
Console.WriteLine(patch);
Console.WriteLine(minor);
Console.WriteLine(first == new AppVersion(1, 4, 9));

record AppVersion(int Major, int Minor, int Patch)
{
    public AppVersion NextPatch() => this with { Patch = Patch + 1 };

    public AppVersion NextMinor() => this with { Minor = Minor + 1, Patch = 0 };

    public override string ToString() => $"{Major}.{Minor}.{Patch}";
}
