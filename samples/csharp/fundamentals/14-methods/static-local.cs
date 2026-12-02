// Поглиблений розділ: static локальна функція не може захоплювати змінні
int factor = 10;
Console.WriteLine(Scale(4));
Console.WriteLine(Twice(4));

int Scale(int x) => x * factor;        // бачить factor: звичайна локальна функція
static int Twice(int x) => x * 2;      // static: лише параметри й свої змінні
