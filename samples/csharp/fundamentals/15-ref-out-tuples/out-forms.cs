// 1. TryParse з бібліотеки: out int n оголошує змінну і записує в неї результат
if (int.TryParse("42", out int n))
    Console.WriteLine($"1: розібрано {n}");

// 2. out var: тип виводить компілятор; при невдачі в змінній значення за замовчуванням
if (!int.TryParse("abc", out var bad))
    Console.WriteLine($"2: не число, bad = {bad}");

// 3. out _: результат не потрібен, цікавить лише успіх
bool isNumber = int.TryParse("17", out _);
Console.WriteLine($"3: 17 — число: {isNumber}");

// 4. власний Try-метод: bool-результат і значення через out
if (TryDivide(17, 5, out int quotient))
    Console.WriteLine($"4: 17 / 5 = {quotient}");
if (!TryDivide(1, 0, out quotient))
    Console.WriteLine($"4: ділення на нуль, quotient = {quotient}");

// 5. кілька out-параметрів
Divide(17, 5, out int q, out int r);
Console.WriteLine($"5: 17 = 5 * {q} + {r}");

// змінна з out int n видима після if
Console.WriteLine($"n після if: {n}");

static bool TryDivide(int a, int b, out int result)
{
    if (b == 0)
    {
        result = 0;
        return false;
    }
    result = a / b;
    return true;
}

static void Divide(int a, int b, out int quotient, out int remainder)
{
    quotient = a / b;
    remainder = a % b;
}
