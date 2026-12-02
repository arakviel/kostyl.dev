// Операції над множинами
HashSet<string> java = ["Олена", "Тарас", "Ірина", "Марта"];
HashSet<string> sql = ["Тарас", "Марта", "Богдан"];

HashSet<string> union = new(java);
union.UnionWith(sql);
Console.WriteLine($"об'єднання:  {string.Join(", ", union)}");

HashSet<string> both = new(java);
both.IntersectWith(sql);
Console.WriteLine($"перетин:     {string.Join(", ", both)}");

HashSet<string> onlyJava = new(java);
onlyJava.ExceptWith(sql);
Console.WriteLine($"різниця:     {string.Join(", ", onlyJava)}");

HashSet<string> either = new(java);
either.SymmetricExceptWith(sql);
Console.WriteLine($"симетрична:  {string.Join(", ", either)}");

HashSet<string> small = ["Тарас", "Марта"];
Console.WriteLine($"small ⊆ java: {small.IsSubsetOf(java)}, java ⊇ small: {java.IsSupersetOf(small)}");
Console.WriteLine($"java і sql перетинаються: {java.Overlaps(sql)}, однакові: {java.SetEquals(sql)}");
