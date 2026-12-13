// Вираз запиту компілятор переписує у виклики методів
int[] numbers = [5, 2, 8, 1];

IEnumerable<string> query =
    from n in numbers
    where n > 1
    orderby n descending
    select $"[{n}]";

Console.WriteLine(string.Join("", query));
