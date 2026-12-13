// У послідовності немає доступу за номером
int[] numbers = [1, 2, 3];

var even = numbers.Where(n => n % 2 == 0);

Console.WriteLine(even[0]);
