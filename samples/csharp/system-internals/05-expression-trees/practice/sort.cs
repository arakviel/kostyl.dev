// Рівень 2. Сортування за назвою властивості, ключі кешуються
#:property PublishAot=false
using System.Linq.Expressions;

Student[] students = [new("Олена", 19, 92), new("Андрій", 21, 78), new("Марко", 18, 85)];

foreach (string field in new[] { "Name", "Age", "Score", "Age" })
{
    Func<Student, object> key = Keys<Student>.Get(field);
    Console.WriteLine($"{field}: {string.Join(", ", students.OrderBy(key).Select(s => s.Name))}");
}

Console.WriteLine($"скомпільовано: {Keys<Student>.Compiled}");

record Student(string Name, int Age, int Score);

static class Keys<T>
{
    private static readonly Dictionary<string, Func<T, object>> Cache = new();

    public static int Compiled => Cache.Count;

    public static Func<T, object> Get(string property)
    {
        if (!Cache.TryGetValue(property, out Func<T, object>? key))
        {
            ParameterExpression item = Expression.Parameter(typeof(T), "item");
            Expression read = Expression.Convert(Expression.Property(item, property), typeof(object));
            key = Expression.Lambda<Func<T, object>>(read, item).Compile();
            Cache[property] = key;
        }

        return key;
    }
}
