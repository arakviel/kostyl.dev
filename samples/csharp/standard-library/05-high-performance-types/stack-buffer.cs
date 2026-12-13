// Малий буфер на стеку, великий — у купі
Console.WriteLine(Reverse("абв"));
Console.WriteLine(Reverse(new string('x', 300) + "!")[..5]);

static string Reverse(string text)
{
    const int Limit = 128;

    Span<char> buffer = text.Length <= Limit
        ? stackalloc char[Limit]
        : new char[text.Length];

    buffer = buffer[..text.Length];
    text.CopyTo(buffer);
    buffer.Reverse();

    return new string(buffer);
}
