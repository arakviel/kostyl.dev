// Рівень 2. Перевірка довжини рядків атрибутом
#:property PublishAot=false
using System.Reflection;

Console.WriteLine(Validate(new Login { User = "marko", Password = "12345678" }));
Console.WriteLine(Validate(new Login { User = "a", Password = "123" }));

static string Validate(object target)
{
    var errors = target.GetType().GetProperties()
        .Select(p => (p.Name, Value: p.GetValue(target) as string, Rule: p.GetCustomAttribute<LengthAttribute>()))
        .Where(x => x.Rule is not null && x.Value is not null)
        .Where(x => x.Value!.Length < x.Rule!.Min || x.Value.Length > x.Rule.Max)
        .Select(x => $"{x.Name}: довжина {x.Value!.Length}, треба {x.Rule!.Min}-{x.Rule.Max}")
        .ToList();

    return errors.Count == 0 ? "добре" : string.Join("; ", errors);
}

[AttributeUsage(AttributeTargets.Property)]
class LengthAttribute(int min, int max) : Attribute
{
    public int Min => min;

    public int Max => max;
}

class Login
{
    [Length(3, 20)]
    public string User { get; set; } = "";

    [Length(8, 64)]
    public string Password { get; set; } = "";
}
