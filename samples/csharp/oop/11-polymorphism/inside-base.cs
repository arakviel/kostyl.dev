// Метод базового класу викликає перевизначену версію, якщо об'єкт її має
Student student = new Student();
student.Greet();

Person person = new Person();
person.Greet();

class Person
{
    public virtual string Role() => "людина";

    public void Greet() => Console.WriteLine($"Вітаю, я {Role()}.");
}

class Student : Person
{
    public override string Role() => "студент";
}
