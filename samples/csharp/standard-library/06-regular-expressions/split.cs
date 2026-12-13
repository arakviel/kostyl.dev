// Розбиття за шаблоном роздільника
using System.Text.RegularExpressions;

string list = "яблуко, груша;слива ,  вишня";
string[] fruits = Regex.Split(list, @"\s*[,;]\s*");
Console.WriteLine(string.Join("|", fruits));

// група в шаблоні залишає роздільники в результаті
string[] parts = Regex.Split("12+7-3", @"([+\-])");
Console.WriteLine(string.Join(" ", parts));
