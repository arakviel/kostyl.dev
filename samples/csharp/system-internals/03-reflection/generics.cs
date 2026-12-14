// Узагальнені типи й методи з типами, відомими під час виконання
#:property PublishAot=false
using System.Reflection;

Type open = typeof(Dictionary<,>);
Type closed = open.MakeGenericType(typeof(string), typeof(int));

Console.WriteLine($"{open.Name}: відкритий {open.IsGenericTypeDefinition}");
Console.WriteLine($"{closed.Name}: {string.Join(", ", closed.GetGenericArguments().Select(a => a.Name))}");

object dictionary = Activator.CreateInstance(closed)!;
Console.WriteLine(dictionary is Dictionary<string, int>);

MethodInfo method = typeof(Printer).GetMethod("Describe")!;

foreach (Type argument in new[] { typeof(int), typeof(string) })
{
    Console.WriteLine(method.MakeGenericMethod(argument).Invoke(null, null));
}

static class Printer
{
    public static string Describe<T>() => $"T = {typeof(T).Name}, значення за замовчуванням: {default(T)?.ToString() ?? "null"}";
}
