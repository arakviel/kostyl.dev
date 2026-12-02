// 1. іменовані елементи в типі
(string Name, int Age) person = ("Олена", 19);

// 2. імена в літералі, тип виводить var
var point = (X: 3, Y: 4);

// 3. без імен: Item1, Item2, Item3
var plain = (1, "один", true);

// 4. імена виводяться зі змінних
string name = "Тарас";
int age = 21;
var inferred = (name, age);

Console.WriteLine($"1: {person.Name}, {person.Age}; person.Item1 = {person.Item1}");
Console.WriteLine($"2: point.X = {point.X}, point.Item2 = {point.Item2}");
Console.WriteLine($"3: {plain.Item1}, {plain.Item2}, {plain.Item3}");
Console.WriteLine($"4: {inferred.name}, {inferred.age}");

// 5. ToString і порівняння ==
Console.WriteLine($"5: {person}, дорівнює (\"Олена\", 19): {person == ("Олена", 19)}");

// 6. деконструкція
var (n, a) = person;
(string n2, int a2) = person;
(var first, _) = person;
Console.WriteLine($"6: n = {n}, a = {a}, n2 = {n2}, a2 = {a2}, first = {first}");

// 7. вкладені кортежі
var nested = (Id: 1, Pos: (X: 5, Y: 6));
Console.WriteLine($"7: nested.Pos.Y = {nested.Pos.Y}");

// 8. кортежі в foreach
(string City, int People)[] cities = [("Київ", 3), ("Львів", 1)];
foreach (var (city, people) in cities)
    Console.WriteLine($"8: {city} — {people} млн");
