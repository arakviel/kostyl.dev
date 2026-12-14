// AllowMultiple та Inherited
#:property PublishAot=false
using System.Reflection;

Print(typeof(Document));
Print(typeof(Contract));

static void Print(Type type)
{
    var tags = type.GetCustomAttributes<TagAttribute>(inherit: true).Select(t => t.Name).Order();
    Console.WriteLine($"{type.Name}: {string.Join(", ", tags)} | службовий: {type.IsDefined(typeof(InternalAttribute), inherit: true)}");
}

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
class TagAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
class InternalAttribute : Attribute;

[Tag("архів")]
[Tag("друк")]
[Internal]
class Document;

[Tag("підпис")]
class Contract : Document;
