// Імена та типи властивостей будь-якого класу
#:property PublishAot=false
using System.Reflection;

Print(typeof(Product));

static void Print(Type type)
{
    var lines = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
        .OrderBy(p => p.Name)
        .Select(p => $"{p.Name}: {p.PropertyType.Name}{(p.CanWrite ? "" : " (лише читання)")}");

    Console.WriteLine(string.Join(Environment.NewLine, lines));
}

class Product
{
    public string Title { get; set; } = "";

    public decimal Price { get; set; }

    public int Count { get; set; }

    public decimal Total => Price * Count;
}
