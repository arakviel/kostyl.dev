// Реалізація з базового класу наслідується, але віртуальною сама по собі не стає
Student student = new Student();
Person person = student;
IGreeter greeter = student;

student.Greet();
person.Greet();
greeter.Greet();
greeter.Leave();

IGreeter teacher = new Teacher();
teacher.Greet();

interface IGreeter
{
    void Greet();

    void Leave();
}

class Person : IGreeter
{
    public void Greet() => Console.WriteLine("людина: добрий день");

    public virtual void Leave() => Console.WriteLine("людина: до побачення");
}

class Student : Person
{
    public new void Greet() => Console.WriteLine("студент: привіт");

    public override void Leave() => Console.WriteLine("студент: бувайте");
}

class Teacher : Person, IGreeter
{
    public new void Greet() => Console.WriteLine("викладач: вітаю");
}
