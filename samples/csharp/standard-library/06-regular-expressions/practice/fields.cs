// Рівень 1. Перевірка полів анкети
using System.Text.RegularExpressions;

(string Name, string Group, string Phone)[] forms =
[
    ("Олена Іваненко", "КН-21", "+380671234567"),
    ("Богдан", "КН-21", "+380671234567"),
    ("Ірина Мар'яненко-Коваль", "кн-22", "0671234567"),
    ("Марко Їжакевич", "ПМ-9", "+380931112233")
];

var name = new Regex(@"^\p{Lu}[\p{L}'-]* \p{Lu}[\p{L}'-]*\z");
var group = new Regex(@"^\p{Lu}{2}-\d{2}\z");
var phone = new Regex(@"^\+380\d{9}\z");

foreach (var form in forms)
{
    List<string> errors = new();

    if (!name.IsMatch(form.Name)) errors.Add("ім'я");
    if (!group.IsMatch(form.Group)) errors.Add("група");
    if (!phone.IsMatch(form.Phone)) errors.Add("телефон");

    Console.WriteLine($"{form.Name}: {(errors.Count == 0 ? "добре" : "помилки: " + string.Join(", ", errors))}");
}
