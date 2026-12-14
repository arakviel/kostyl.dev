// BindingFlags вирішують, які члени потраплять у результат
#:property PublishAot=false
using System.Reflection;

Type type = typeof(Child);

Print("за замовчуванням", type.GetMethods());
Print("DeclaredOnly", type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly));
Print("NonPublic", type.GetMethods(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly));
Print("без Instance", type.GetMethods(BindingFlags.Public));

static void Print(string title, MethodInfo[] methods)
{
    Console.WriteLine($"{title,-17} {string.Join(" ", methods.Select(m => m.Name))}");
}

class Base
{
    public void FromBase()
    {
    }
}

class Child : Base
{
    public void Own()
    {
    }

    private void Hidden()
    {
    }
}
