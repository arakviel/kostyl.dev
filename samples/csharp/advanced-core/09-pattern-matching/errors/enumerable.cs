// Шаблон списку потребує довжини та індексатора
IEnumerable<int> items = [1, 2];

Console.WriteLine(items is [1, ..]);
