// Шаблони списку: довжина та елементи на своїх місцях
int[][] samples = [[], [7], [1, 2], [1, 5, 9], [4, 8, 15, 16]];

foreach (int[] numbers in samples)
{
    string text = numbers switch
    {
        [] => "порожньо",
        [var only] => $"один: {only}",
        [1, .., 9] => "від 1 до 9",
        [var first, var second] => $"два: {first} і {second}",
        [_, .., var last] => $"кілька, останній {last}"
    };

    Console.WriteLine($"[{string.Join(", ", numbers)}] {text}");
}
