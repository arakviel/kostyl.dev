// Коли створюється об'єкт атрибута
#:property PublishAot=false
using System.Reflection;

Console.WriteLine("1. об'єкт класу");
Report report = new();

Console.WriteLine($"2. чи є атрибут: {typeof(Report).IsDefined(typeof(MarkAttribute))}");

Console.WriteLine("3. перше читання");
MarkAttribute first = typeof(Report).GetCustomAttribute<MarkAttribute>()!;

Console.WriteLine("4. друге читання");
MarkAttribute second = typeof(Report).GetCustomAttribute<MarkAttribute>()!;

Console.WriteLine($"той самий об'єкт: {ReferenceEquals(first, second)}");

class MarkAttribute : Attribute
{
    public MarkAttribute() => Console.WriteLine("   конструктор атрибута");
}

[Mark]
class Report;
