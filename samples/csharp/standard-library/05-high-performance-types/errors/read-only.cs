// Через ReadOnlySpan записати не можна
ReadOnlySpan<char> name = "Олена";

name[0] = 'А';
