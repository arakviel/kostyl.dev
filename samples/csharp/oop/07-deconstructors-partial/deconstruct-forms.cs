// Усі форми запису деконструкції
Student student = new Student("Тарас", 9);

var (name, grade) = student;                     // 1. нові змінні, типи виводяться
(string fullName, int mark) = student;           // 2. нові змінні з явними типами
Console.WriteLine($"{name} {grade} | {fullName} {mark}");

string current = "";
int score = 0;
(current, score) = student;                      // 3. наявні змінні
Console.WriteLine($"{current} {score}");

var (_, onlyGrade) = student;                    // 4. частину значень пропущено
Console.WriteLine(onlyGrade);

(var onlyName, score) = student;                 // 5. нова змінна і наявна разом
Console.WriteLine($"{onlyName} {score}");

student.Deconstruct(out string a, out int b);    // 6. звичайний виклик методу
Console.WriteLine($"{a} {b}");

class Student
{
    public string Name { get; }
    public int Grade { get; }

    public Student(string name, int grade)
    {
        Name = name;
        Grade = grade;
    }

    public void Deconstruct(out string name, out int grade)
    {
        name = Name;
        grade = Grade;
    }
}
