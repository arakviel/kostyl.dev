// Швидкий доступ до властивості за її іменем
#:property PublishAot=false
using System.Linq.Expressions;

var getTitle = Accessor<Book>.Getter("Title");
var getYear = Accessor<Book>.Getter("Year");
var setYear = Accessor<Book>.Setter<int>("Year");

Book book = new() { Title = "Кобзар", Year = 1840 };
setYear(book, 1841);

Console.WriteLine($"{getTitle(book)}, {getYear(book)}");

static class Accessor<T>
{
    public static Func<T, object?> Getter(string name)
    {
        ParameterExpression target = Expression.Parameter(typeof(T), "target");
        Expression read = Expression.Property(target, name);
        Expression boxed = Expression.Convert(read, typeof(object));

        return Expression.Lambda<Func<T, object?>>(boxed, target).Compile();
    }

    public static Action<T, TValue> Setter<TValue>(string name)
    {
        ParameterExpression target = Expression.Parameter(typeof(T), "target");
        ParameterExpression value = Expression.Parameter(typeof(TValue), "value");
        Expression assign = Expression.Assign(Expression.Property(target, name), value);

        return Expression.Lambda<Action<T, TValue>>(assign, target, value).Compile();
    }
}

class Book
{
    public string Title { get; set; } = "";

    public int Year { get; set; }
}
