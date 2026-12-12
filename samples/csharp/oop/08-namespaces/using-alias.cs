// Псевдоніми: для типу, namespace, узагальненого типу і кортежу
using Builder = System.Text.StringBuilder;
using Txt = System.Text;
using Grades = System.Collections.Generic.Dictionary<string, int>;
using Point = (int X, int Y);

Builder first = new Builder("перший");
Txt.StringBuilder second = new Txt.StringBuilder("другий");
Console.WriteLine($"{first}, {second}");

Grades grades = new Grades { ["Олена"] = 11 };
Console.WriteLine($"Олена: {grades["Олена"]}");

Point corner = (3, 4);
Console.WriteLine($"X = {corner.X}, Y = {corner.Y}");
