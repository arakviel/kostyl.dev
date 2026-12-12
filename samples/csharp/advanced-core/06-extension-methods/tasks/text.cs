// Два методи розширення для рядка
Console.WriteLine("Олена Петрівна Коваль".Initials());
Console.WriteLine("Ротор".IsPalindrome());
Console.WriteLine("кіт".IsPalindrome());

static class TextExtensions
{
    public static string Initials(this string text)
    {
        string result = "";

        foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            result += char.ToUpper(word[0]);
        }

        return result;
    }

    public static bool IsPalindrome(this string text)
    {
        string lower = text.ToLower();

        for (int i = 0; i < lower.Length / 2; i++)
        {
            if (lower[i] != lower[lower.Length - 1 - i])
            {
                return false;
            }
        }

        return true;
    }
}
