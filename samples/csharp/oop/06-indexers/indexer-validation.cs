// Індексатор перевіряє і номер, і значення
Gradebook gradebook = new Gradebook(3);
gradebook[0] = 11;
gradebook[1] = 9;
gradebook[2] = 12;

for (int i = 0; i < gradebook.Count; i++)
{
    Console.WriteLine($"студент {i}: {gradebook[i]}");
}

try
{
    gradebook[3] = 10;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"{ex.ParamName} = {ex.ActualValue} відхилено");
}

try
{
    gradebook[0] = 15;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"{ex.ParamName} = {ex.ActualValue} відхилено");
}

Console.WriteLine($"студент 0: {gradebook[0]}");

class Gradebook
{
    private readonly int[] _grades;

    public Gradebook(int count)
    {
        _grades = new int[count];
    }

    public int Count => _grades.Length;

    public int this[int student]
    {
        get
        {
            CheckStudent(student);
            return _grades[student];
        }
        set
        {
            CheckStudent(student);
            if (value < 1 || value > 12)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "оцінка має бути від 1 до 12");
            }
            _grades[student] = value;
        }
    }

    private void CheckStudent(int student)
    {
        if (student < 0 || student >= _grades.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(student), student, "студента з таким номером немає");
        }
    }
}
