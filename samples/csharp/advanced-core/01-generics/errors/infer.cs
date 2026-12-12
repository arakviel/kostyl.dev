// Коли T вивести нема звідки
Show("п'ять", 5);
int number = Create();

static void Show<T>(T first, T second) => Console.WriteLine($"{first} {second}");

static T? Create<T>() => default;
