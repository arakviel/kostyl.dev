// Без override метод не перевизначає, а приховує: компілятор попереджає
Person person = new Student();
Console.WriteLine(person.Role());

class Person
{
    public virtual string Role() => "людина";
}

class Student : Person
{
    public string Role() => "студент";
}
