// \d у звичайному рядку — помилка компіляції
using System.Text.RegularExpressions;

Console.WriteLine(Regex.IsMatch("1", "\d"));
