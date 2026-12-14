// Члени типу: властивості, поля, методи, конструктори
#:property PublishAot=false
using System.Reflection;

Type type = typeof(Account);
const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic |
                         BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

foreach (PropertyInfo property in type.GetProperties(all))
{
    Console.WriteLine($"властивість {property.PropertyType.Name} {property.Name}, запис: {property.CanWrite}");
}

foreach (FieldInfo field in type.GetFields(all))
{
    Console.WriteLine($"поле {field.FieldType.Name} {field.Name}, private: {field.IsPrivate}");
}

foreach (MethodInfo method in type.GetMethods(all).Where(m => !m.IsSpecialName))
{
    string parameters = string.Join(", ", method.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"));
    Console.WriteLine($"метод {method.ReturnType.Name} {method.Name}({parameters}), static: {method.IsStatic}");
}

foreach (ConstructorInfo constructor in type.GetConstructors())
{
    Console.WriteLine($"конструктор із параметрами: {constructor.GetParameters().Length}");
}

class Account
{
    private decimal _balance;
    private static int _count;

    public Account(string owner)
    {
        Owner = owner;
        _count++;
    }

    public string Owner { get; }

    public decimal Balance => _balance;

    public void Deposit(decimal amount) => _balance += amount;

    public static int Count() => _count;

    private void Audit()
    {
    }
}
