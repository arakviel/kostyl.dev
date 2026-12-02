Console.WriteLine($"IsAdult(17) = {IsAdult(17)}, IsAdult(18) = {IsAdult(18)}");
Console.WriteLine($"Abs(-4) = {Abs(-4)}, Abs(9) = {Abs(9)}");
Console.WriteLine($"Fee(30) = {Fee(30)}, Fee(70) = {Fee(70)}");
Log("готово");

bool IsAdult(int age) => age >= 18;

int Abs(int x) => x < 0 ? -x : x;

int Fee(int age) => age switch { < 18 => 0, < 65 => 100, _ => 50 };

void Log(string text) => Console.WriteLine($"[log] {text}");
