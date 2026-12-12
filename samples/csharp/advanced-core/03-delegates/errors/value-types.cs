// Для значущих типів варіантність не діє
Func<object> boxed = Checks.Answer;
Func<int> number = Checks.Answer;
Func<object> asObject = number;

static class Checks
{
    public static int Answer() => 42;
}
