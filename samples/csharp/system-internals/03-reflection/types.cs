// Три способи отримати об'єкт Type
#:property PublishAot=false

object value = new List<int>();

Type byOperator = typeof(List<int>);
Type byObject = value.GetType();
Type? byName = Type.GetType("System.Collections.Generic.List`1[System.Int32]");

Console.WriteLine(byOperator == byObject);
Console.WriteLine(byName == byOperator);
Console.WriteLine($"Name:      {byOperator.Name}");
Console.WriteLine($"Namespace: {byOperator.Namespace}");
Console.WriteLine($"ToString:  {byOperator}");
Console.WriteLine($"BaseType:  {byOperator.BaseType}");
Console.WriteLine(Type.GetType("NoSuchType") is null);
