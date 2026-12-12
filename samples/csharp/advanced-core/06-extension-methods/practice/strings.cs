// Набір інструментів для рядків
string input = "  звіт за квартал: продажі зросли  ";

Console.WriteLine(input.Trim().Capitalized.Truncate(20));
Console.WriteLine(input.CountOf('а'));
Console.WriteLine(input.Trim().Capitalized.Truncate(100));

static class TextTools
{
    extension(string text)
    {
        public string Capitalized => text.Length == 0 ? text : char.ToUpper(text[0]) + text.Substring(1);

        public string Truncate(int length) => text.Length <= length ? text : text.Substring(0, length) + "…";

        public int CountOf(char symbol)
        {
            int count = 0;

            foreach (char current in text)
            {
                if (current == symbol)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
