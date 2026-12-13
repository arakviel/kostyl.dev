// Рівень 3. Шифр Цезаря з буфером на стеку або з пулу
using System.Buffers;

string secret = Encrypt("Привіт, світе!", 3);
Console.WriteLine(secret);
Console.WriteLine(Encrypt(secret, -3));

string longText = new string('я', 1000);
Console.WriteLine(Encrypt(longText, 1)[..5]);

static string Encrypt(string text, int shift)
{
    const string Alphabet = "абвгґдеєжзиіїйклмнопрстуфхцчшщьюя";
    const int Limit = 256;

    char[]? rented = null;
    Span<char> buffer = text.Length <= Limit
        ? stackalloc char[Limit]
        : (rented = ArrayPool<char>.Shared.Rent(text.Length));

    try
    {
        for (int i = 0; i < text.Length; i++)
        {
            char symbol = text[i];
            int index = Alphabet.IndexOf(char.ToLower(symbol));

            if (index < 0)
            {
                buffer[i] = symbol;
                continue;
            }

            char moved = Alphabet[(index + shift + Alphabet.Length) % Alphabet.Length];
            buffer[i] = char.IsUpper(symbol) ? char.ToUpper(moved) : moved;
        }

        return new string(buffer[..text.Length]);
    }
    finally
    {
        if (rented is not null)
        {
            ArrayPool<char>.Shared.Return(rented);
        }
    }
}
