// Рівень 3. Експорт у CSV з перейменуванням і пропуском властивостей
#:property PublishAot=false
using System.Reflection;

Product[] products =
[
    new("Ноутбук", 25_000m, 4, "постачальник А"),
    new("Миша", 450m, 120, "постачальник Б")
];

Export(products);

static void Export<T>(T[] rows)
{
    PropertyInfo[] properties = typeof(T).GetProperties()
        .Where(p => !p.IsDefined(typeof(SkipAttribute)))
        .ToArray();

    Console.WriteLine(string.Join(";", properties.Select(p => p.GetCustomAttribute<NameAttribute>()?.Value ?? p.Name)));

    foreach (T row in rows)
    {
        Console.WriteLine(string.Join(";", properties.Select(p => p.GetValue(row))));
    }
}

[AttributeUsage(AttributeTargets.Property)]
class NameAttribute(string value) : Attribute
{
    public string Value => value;
}

[AttributeUsage(AttributeTargets.Property)]
class SkipAttribute : Attribute;

class Product(string title, decimal price, int count, string supplier)
{
    [Name("Назва")]
    public string Title => title;

    [Name("Ціна")]
    public decimal Price => price;

    public int Count => count;

    [Skip]
    public string Supplier => supplier;
}
