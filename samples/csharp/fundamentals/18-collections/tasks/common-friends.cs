HashSet<string> olena = ["Тарас", "Ірина", "Марта", "Богдан"];
HashSet<string> taras = ["Олена", "Марта", "Богдан", "Софія"];

HashSet<string> common = new(olena);
common.IntersectWith(taras);
Console.WriteLine($"спільні друзі: {string.Join(", ", common)}");

HashSet<string> suggest = new(taras);
suggest.ExceptWith(olena);
suggest.Remove("Олена");
Console.WriteLine($"Олені запропонувати: {string.Join(", ", suggest)}");
