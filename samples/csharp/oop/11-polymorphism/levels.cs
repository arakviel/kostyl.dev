// Діє найближче перевизначення в ланцюжку наслідування
Person[] people = [new Student(), new GraduateStudent(), new Listener()];

foreach (Person person in people)
{
    Console.WriteLine($"{person.GetType().Name,-15} {person.Role()}");
}

class Person
{
    public virtual string Role() => "людина";
}

class Student : Person
{
    public override string Role() => "студент";
}

class GraduateStudent : Student
{
    public override string Role() => "аспірант";
}

class Listener : Student
{
}
