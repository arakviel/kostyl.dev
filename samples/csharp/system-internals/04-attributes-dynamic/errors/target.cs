// AttributeUsage обмежує, до чого можна застосувати атрибут
Console.WriteLine(new User().Name);

[AttributeUsage(AttributeTargets.Property)]
class RequiredAttribute : Attribute;

[Required]
class User
{
    public string Name { get; set; } = "";
}
