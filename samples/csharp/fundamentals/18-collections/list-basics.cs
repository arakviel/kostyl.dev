// List<T>: створення, додавання, вставка, видалення, пошук
List<string> names = ["Олена", "Тарас"];
Console.WriteLine($"початок: {string.Join(", ", names)} (Count = {names.Count})");

names.Add("Ірина");
names.AddRange(["Богдан", "Марта"]);
names.Insert(0, "Андрій");
Console.WriteLine($"після Add/AddRange/Insert: {string.Join(", ", names)}");

Console.WriteLine($"names[2] = {names[2]}, останній = {names[^1]}");
names[2] = "Тарас-2";

Console.WriteLine($"Contains(\"Марта\") = {names.Contains("Марта")}");
Console.WriteLine($"IndexOf(\"Ірина\") = {names.IndexOf("Ірина")}, IndexOf(\"Немає\") = {names.IndexOf("Немає")}");

bool removed = names.Remove("Богдан");
Console.WriteLine($"Remove(\"Богдан\") = {removed}, Remove(\"Немає\") = {names.Remove("Немає")}");
names.RemoveAt(0);
Console.WriteLine($"після RemoveAt(0): {string.Join(", ", names)}");

names.Sort();
Console.WriteLine($"після Sort: {string.Join(", ", names)}");
names.Reverse();
Console.WriteLine($"після Reverse: {string.Join(", ", names)}");
Console.WriteLine($"GetRange(1, 2) = {string.Join(", ", names.GetRange(1, 2))}");

names.Clear();
Console.WriteLine($"після Clear: Count = {names.Count}");
