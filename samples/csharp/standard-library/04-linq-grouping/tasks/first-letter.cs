// Групування слів за першою літерою
string[] words = ["слива", "айва", "груша", "суниця", "ананас", "малина"];

foreach (var group in words.GroupBy(w => w[0]).OrderBy(g => g.Key))
{
    Console.WriteLine($"{group.Key}: {string.Join(", ", group.Order())}");
}
