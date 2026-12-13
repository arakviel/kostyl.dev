// Відвідування двох занять
string[] monday = ["Олена", "Богдан", "Ірина", "Марко"];
string[] friday = ["Ірина", "Софія", "Олена"];

Console.WriteLine($"обидва: {string.Join(", ", monday.Intersect(friday))}");
Console.WriteLine($"лише в понеділок: {string.Join(", ", monday.Except(friday))}");
Console.WriteLine($"хоча б раз: {monday.Union(friday).Count()}");
Console.WriteLine($"рівно раз: {string.Join(", ", monday.Except(friday).Concat(friday.Except(monday)))}");
