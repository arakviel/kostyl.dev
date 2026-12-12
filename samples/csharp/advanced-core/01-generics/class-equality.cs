// == для T з обмеженням class порівнює посилання, навіть для рядків
string first = "generics";
string second = new string(first.ToCharArray()); // той самий текст, інший об'єкт

Console.WriteLine($"string ==: {first == second}");
Console.WriteLine($"Same<T>:   {Same(first, second)}");
Console.WriteLine($"Equal<T>:  {Equal(first, second)}");

static bool Same<T>(T a, T b) where T : class => a == b;

static bool Equal<T>(T a, T b) => EqualityComparer<T>.Default.Equals(a, b);
