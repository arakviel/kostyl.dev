// Span не пакується в object
Span<int> numbers = stackalloc int[2];

object boxed = numbers;
