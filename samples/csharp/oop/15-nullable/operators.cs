// Оператори int працюють і з int?, але null змінює результат
int? five = 5;
int? none = null;
int? other = null;

Console.WriteLine($"five + 2      : {Show(five + 2)}");
Console.WriteLine($"five + none   : {Show(five + none)}");
Console.WriteLine($"-none         : {Show(-none)}");

none++;
Console.WriteLine($"none++        : {Show(none)}");

Console.WriteLine($"five > none   : {five > none}");
Console.WriteLine($"five <= none  : {five <= none}");
Console.WriteLine($"none >= other : {none >= other}");
Console.WriteLine($"none == other : {none == other}");
Console.WriteLine($"five != none  : {five != none}");

string Show(int? value) => value?.ToString() ?? "null";
