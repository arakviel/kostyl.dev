// allows ref struct: T може бути структурою, що живе лише в стеку
ReadOnlySpan<char> code = "UA-2026".AsSpan();
Console.WriteLine(Describe(code));
Console.WriteLine(Describe(42));

static string Describe<T>(scoped T value) where T : allows ref struct => typeof(T).Name;
