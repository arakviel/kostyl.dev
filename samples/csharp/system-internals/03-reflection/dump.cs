// Друк властивостей будь-якого об'єкта
#:property PublishAot=false
using System.Reflection;

Dump(new Student("Олена", 2, [95, 88]));
Dump(new Course("C#", 120));
Dump(DateOnly.FromDateTime(new DateTime(2026, 12, 14)));

static void Dump(object value)
{
    Type type = value.GetType();
    Console.WriteLine(type.Name);

    foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
    {
        object? current = property.GetValue(value);
        string text = current is int[] numbers ? string.Join(" ", numbers) : $"{current}";
        Console.WriteLine($"  {property.Name} = {text}");
    }
}

record Student(string Name, int Year, int[] Marks);

record Course(string Title, int Hours);
