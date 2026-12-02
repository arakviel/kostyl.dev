namespace Academy.Strings;

public static class Initials
{
    // "Іван Петренко" -> "І. П."
    public static string From(string fullName)
    {
        string[] words = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string result = "";
        foreach (string word in words)
        {
            result += char.ToUpper(word[0]) + ". ";
        }
        return result.TrimEnd();
    }
}
