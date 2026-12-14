// Що це за тип
#:property PublishAot=false

Type[] types =
[
    typeof(int), typeof(string), typeof(DayOfWeek),
    typeof(IDisposable), typeof(Stream), typeof(List<int>)
];

Console.WriteLine($"{"тип",-12} {"значення",-9} {"інтерфейс",-10} {"abstract",-9} sealed");

foreach (Type type in types)
{
    Console.WriteLine($"{type.Name,-12} {type.IsValueType,-9} {type.IsInterface,-10} {type.IsAbstract,-9} {type.IsSealed}");
}
