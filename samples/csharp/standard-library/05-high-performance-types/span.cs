// Span — вікно в наявну пам'ять: масив, його частину, стек чи рядок
int[] numbers = [10, 20, 30, 40, 50];

Span<int> all = numbers;
Span<int> middle = all.Slice(1, 3);
Span<int> tail = all[^2..];

middle[0] = 99;

Console.WriteLine($"масив:  {string.Join(" ", numbers)}");
Console.WriteLine($"middle: {middle.Length} елементи, перший {middle[0]}");
Console.WriteLine($"tail:   {tail[0]} {tail[1]}");

Span<int> onStack = stackalloc int[3];
onStack[1] = 7;
Console.WriteLine($"стек:   {onStack[0]} {onStack[1]} {onStack[2]}");

ReadOnlySpan<char> date = "2026-12-13";
ReadOnlySpan<char> month = date[5..7];
Console.WriteLine($"місяць: {month}");
