// Stack не є ICollection<T>: методу Add немає
Stack<int> numbers = new();

ICollection<int> items = numbers;
