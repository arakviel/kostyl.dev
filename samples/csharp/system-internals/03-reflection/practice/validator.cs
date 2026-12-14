// Рівень 4. Перевірка об'єкта за домовленостями
#:property PublishAot=false
using System.Reflection;

Check(new Order("Ноутбук", "", 1, 25_000));
Check(new Order("Миша", "Олена", 0, -5));
Check(new Order("Екран", "Ірина", 2, 8_000));

static void Check(object value)
{
    List<string> errors = new();

    foreach (PropertyInfo property in value.GetType().GetProperties())
    {
        object? current = property.GetValue(value);

        string? error = current switch
        {
            string text when string.IsNullOrWhiteSpace(text) => "порожній рядок",
            int number when number <= 0 => "має бути більше нуля",
            decimal money when money < 0 => "від'ємна сума",
            _ => null
        };

        if (error is not null)
        {
            errors.Add($"{property.Name}: {error}");
        }
    }

    Console.WriteLine(errors.Count == 0 ? "добре" : string.Join("; ", errors));
}

record Order(string Product, string Customer, int Quantity, decimal Price);
