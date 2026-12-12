// Метод базового класу викликає свою версію навіть для об'єкта похідного класу
Student student = new Student();
Console.WriteLine($"student.Role(): {student.Role()}");
student.Greet();

class Person
{
    public string Role() => "людина";

    public void Greet() => Console.WriteLine($"Вітаю, я {Role()}.");
}

class Student : Person
{
    public new string Role() => "студент";
}
