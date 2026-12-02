// Практичне завдання 3, виправлена версія: неправильні слова пропускаються й рахуються
Console.WriteLine(Average("9 11 x 12"));

static string Average(string text)
{
    int sum = 0, count = 0, skipped = 0;
    foreach (string word in text.Split(' '))
    {
        if (int.TryParse(word, out int mark))
        {
            sum += mark;
            count++;
        }
        else
        {
            skipped++;
        }
    }
    return count == 0 ? "немає оцінок" : $"середня {(double)sum / count:F1} (пропущено {skipped})";
}
