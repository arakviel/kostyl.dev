// Правила перевірки, задані атрибутами
#:property PublishAot=false
using System.Reflection;

User[] users =
[
    new() { Name = "Олена", Age = 19 },
    new() { Name = "", Age = 150 }
];

foreach (User user in users)
{
    List<string> errors = Validator.Check(user);
    Console.WriteLine(errors.Count == 0 ? $"{user.Name}: добре" : string.Join("; ", errors));
}

[AttributeUsage(AttributeTargets.Property)]
abstract class RuleAttribute : Attribute
{
    public abstract string? Check(object? value);
}

class RequiredAttribute : RuleAttribute
{
    public override string? Check(object? value) =>
        value is null or "" ? "обов'язкове поле" : null;
}

class RangeAttribute(int min, int max) : RuleAttribute
{
    public override string? Check(object? value) =>
        value is int number && (number < min || number > max) ? $"має бути від {min} до {max}" : null;
}

class User
{
    [Required]
    public string Name { get; set; } = "";

    [Range(14, 100)]
    public int Age { get; set; }
}

static class Validator
{
    public static List<string> Check(object target)
    {
        List<string> errors = new();

        foreach (PropertyInfo property in target.GetType().GetProperties())
        {
            foreach (RuleAttribute rule in property.GetCustomAttributes<RuleAttribute>())
            {
                string? error = rule.Check(property.GetValue(target));

                if (error is not null)
                {
                    errors.Add($"{property.Name}: {error}");
                }
            }
        }

        return errors;
    }
}
