// Перевірка дужок: кожна закрита повинна відповідати останній відкритій
string[] samples = ["(a[0] + b) * {c}", "([)]", "((x)", "x)"];

foreach (string text in samples)
{
    Console.WriteLine($"{text,-20}{(IsBalanced(text) ? "правильно" : "помилка")}");
}

static bool IsBalanced(string text)
{
    Stack<char> expected = new Stack<char>();

    foreach (char symbol in text)
    {
        switch (symbol)
        {
            case '(':
                expected.Push(')');
                break;
            case '[':
                expected.Push(']');
                break;
            case '{':
                expected.Push('}');
                break;
            case ')' or ']' or '}':
                if (!expected.TryPop(out char closing) || closing != symbol)
                {
                    return false;
                }

                break;
        }
    }

    return expected.Count == 0;
}
