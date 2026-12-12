// Без allows ref struct такий аргумент типу заборонений
ReadOnlySpan<char> code = "UA-2026".AsSpan();
Console.WriteLine(Describe(code));

static string Describe<T>(T value) => typeof(T).Name;
