// Where залишає елементи, для яких умова істинна
int[] numbers = [8, 3, 12, 5, 20, 7];

Console.WriteLine(string.Join(" ", numbers.Where(n => n % 2 == 0)));
Console.WriteLine(string.Join(" ", numbers.Where(n => n > 4).Where(n => n < 10)));

// другий параметр лямбди — номер елемента
Console.WriteLine(string.Join(" ", numbers.Where((n, index) => index % 2 == 0)));

Console.WriteLine(string.Join(" ", numbers));
