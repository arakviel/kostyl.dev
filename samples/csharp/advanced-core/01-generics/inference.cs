// Звідки компілятор бере тип для T
Show(5, 10);
Show(5, 10L);              // int перетворюється в long, тому T = long
Show('a', 98);             // char перетворюється в int
Show<object>("п'ять", 5);  // спільного типу немає, тому його задано явно
Show<long>(1, 2);

static void Show<T>(T first, T second) =>
    Console.WriteLine($"T = {typeof(T).Name,-6} {first}, {second}");
