// Умова пошуку, складена під час виконання
#:property PublishAot=false
using System.Linq.Expressions;

List<Product> products =
[
    new("Ноутбук", 25_000, 4),
    new("Миша", 450, 120),
    new("Монітор", 8_000, 0)
];

(string Field, string Operator, int Value)[] rules = [("Price", ">", 400), ("Price", "<", 10_000), ("Count", ">", 0)];

Expression<Func<Product, bool>> filter = Filter.Build<Product>(rules);
Console.WriteLine(filter);

foreach (Product product in products.Where(filter.Compile()))
{
    Console.WriteLine(product.Title);
}

record Product(string Title, int Price, int Count);

static class Filter
{
    public static Expression<Func<T, bool>> Build<T>(IEnumerable<(string Field, string Operator, int Value)> rules)
    {
        ParameterExpression item = Expression.Parameter(typeof(T), "p");
        Expression body = Expression.Constant(true);

        foreach (var (field, op, value) in rules)
        {
            Expression left = Expression.Property(item, field);
            Expression right = Expression.Constant(value);

            Expression condition = op switch
            {
                ">" => Expression.GreaterThan(left, right),
                "<" => Expression.LessThan(left, right),
                "=" => Expression.Equal(left, right),
                _ => throw new ArgumentException($"невідомий оператор {op}")
            };

            body = Expression.AndAlso(body, condition);
        }

        return Expression.Lambda<Func<T, bool>>(body, item);
    }
}
