// Що компілятор робить із приведенням, приховуванням і base
Person person = new Student();
Student cast = (Student)person;
Student? probe = person as Student;

cast.Introduce();
person.Introduce();
Console.WriteLine(probe is null);

class Person
{
    public void Introduce() => Console.WriteLine("людина");
}

class Student : Person
{
    private int _course = 1;

    public new void Introduce()
    {
        base.Introduce();
        Console.WriteLine($"курс {_course}");
    }
}
