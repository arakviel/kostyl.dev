// Заголовки таблиці з атрибута Column
#:property PublishAot=false
using System.Reflection;

var columns = typeof(Book).GetProperties()
    .Select(p => (Property: p, Column: p.GetCustomAttribute<ColumnAttribute>()))
    .Where(x => x.Column is not null)
    .ToList();

Console.WriteLine(string.Join(" | ", columns.Select(x => x.Column!.Title)));

Book book = new() { Title = "Кобзар", Year = 1840, Secret = "чернетка" };
Console.WriteLine(string.Join(" | ", columns.Select(x => x.Property.GetValue(book))));

[AttributeUsage(AttributeTargets.Property)]
class ColumnAttribute(string title) : Attribute
{
    public string Title => title;
}

class Book
{
    [Column("Назва")]
    public string Title { get; set; } = "";

    [Column("Рік")]
    public int Year { get; set; }

    public string Secret { get; set; } = "";
}
