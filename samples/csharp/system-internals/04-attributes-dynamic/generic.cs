// Узагальнений атрибут (C# 11)
#:property PublishAot=false
using System.Reflection;

foreach (PropertyInfo property in typeof(Invoice).GetProperties())
{
    object? attribute = property.GetCustomAttributes().FirstOrDefault(a => a is IFormat);
    object? value = property.GetValue(new Invoice());

    Console.WriteLine(attribute is IFormat format ? format.Apply(value) : value);
}

interface IFormat
{
    string Apply(object? value);
}

interface IFormatter
{
    string Format(object? value);
}

class FormatAttribute<T> : Attribute, IFormat where T : IFormatter, new()
{
    public string Apply(object? value) => new T().Format(value);
}

class Money : IFormatter
{
    public string Format(object? value) => $"{value:F2} грн";
}

class Upper : IFormatter
{
    public string Format(object? value) => $"{value}".ToUpper();
}

class Invoice
{
    [Format<Upper>]
    public string Customer { get; } = "марко";

    [Format<Money>]
    public decimal Total { get; } = 1250.5m;
}
