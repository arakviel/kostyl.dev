// static забороняє лямбді захоплювати змінні
const int Factor = 3;

Func<int, int> scaled = static x => x * Factor;
Console.WriteLine(scaled(5));
Console.WriteLine($"об'єкт захоплення: {scaled.Target?.GetType().Name}");

int offset = 3;
Func<int, int> shifted = x => x + offset;
Console.WriteLine($"об'єкт захоплення: {shifted.Target?.GetType().Name}");
