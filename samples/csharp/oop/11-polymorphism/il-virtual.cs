// Як компілятор позначає віртуальні методи й виклики
Person person = new Student();
person.Introduce();
person.Walk();

class Person
{
    public virtual void Introduce() { }

    public void Walk() { }
}

class Student : Person
{
    public override void Introduce() => base.Introduce();
}

class Teacher : Person
{
    public new virtual void Introduce() { }
}
