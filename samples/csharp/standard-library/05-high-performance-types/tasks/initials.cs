// Ініціали з повного імені без Split і Substring
Console.WriteLine(Initials("Шевченко Тарас Григорович"));
Console.WriteLine(Initials("Франко Іван"));

static string Initials(ReadOnlySpan<char> full)
{
    int space = full.IndexOf(' ');
    ReadOnlySpan<char> surname = full[..space];
    ReadOnlySpan<char> rest = full[(space + 1)..];

    string result = surname.ToString();

    while (!rest.IsEmpty)
    {
        result += $" {rest[0]}.";
        space = rest.IndexOf(' ');
        rest = space < 0 ? [] : rest[(space + 1)..];
    }

    return result;
}
