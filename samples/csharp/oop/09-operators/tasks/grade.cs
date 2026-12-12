// Розв'язок «Спробуйте: оцінка»
Grade math = (Grade)11;
Grade code = (Grade)9;

int sum = math + code;
Console.WriteLine($"сума: {sum}, середня: {sum / 2.0}");

try
{
    Grade wrong = (Grade)13;
    Console.WriteLine(wrong.Value);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"відхилено: {ex.ActualValue}");
}

class Grade
{
    public int Value { get; }

    private Grade(int value) => Value = value;

    public static implicit operator int(Grade grade) => grade.Value;

    public static explicit operator Grade(int value)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(value, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 12);
        return new Grade(value);
    }
}
