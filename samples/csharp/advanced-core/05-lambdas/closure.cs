// Лямбда захоплює змінну, а не її значення
int limit = 10;
Predicate<int> small = number => number < limit;

Console.WriteLine(small(7));
limit = 5;
Console.WriteLine(small(7));

int calls = 0;
Action count = () => calls++;

count();
count();
Console.WriteLine($"викликів: {calls}");
