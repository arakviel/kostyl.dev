// Рівень 1. Картка типу: вид і ланцюжок базових типів
#:property PublishAot=false

Print(typeof(string));
Print(typeof(DayOfWeek));
Print(typeof(int));
Print(typeof(IDisposable));

static void Print(Type type)
{
    string kind = type switch
    {
        { IsEnum: true } => "перелічення",
        { IsValueType: true } => "структура",
        { IsInterface: true } => "інтерфейс",
        _ => "клас"
    };

    List<string> chain = new();

    for (Type? current = type; current is not null; current = current.BaseType)
    {
        chain.Add(current.Name);
    }

    Console.WriteLine($"{type.Name} ({kind}): {string.Join(" -> ", chain)}");
}
