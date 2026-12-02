// Практичне завдання 3: програма з необробленим винятком; студент читає стек і виправляє
Console.WriteLine($"середня оцінка: {Average("9 11 x 12"):F1}");

static double Average(string text)
{
    string[] words = text.Split(' ');
    int sum = 0;
    foreach (string word in words)
    {
        sum += ParseMark(word);
    }
    return (double)sum / words.Length;
}

static int ParseMark(string word) => int.Parse(word);
